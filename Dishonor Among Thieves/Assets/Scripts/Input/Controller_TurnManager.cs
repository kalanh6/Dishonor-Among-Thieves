using System.Collections.Generic;
using UnityEngine;

public class Controller_TurnManager : MonoBehaviour
{
    [Header("Assign in Inspector")]
    public List<Controller_PlayerController> coOpPlayers; // Player 1, Player 2, etc.
    public BossController roundEndEnemy;     // The AI enemy at the end of the round
    public bool OnActionSelect = false;

    private List<ITurnTaker> turnOrder = new List<ITurnTaker>();
    private int currentTurnIndex = 0;

    void Start()
    {
        BuildTurnOrder();
        StartCurrentTurn();
    }

    void BuildTurnOrder()
    {
        turnOrder.Clear();

        // Add all couch co-op players first
        foreach (var player in coOpPlayers)
        {
            turnOrder.Add(player);
        }

        // Add the AI enemy at the very end of the round
        if (roundEndEnemy != null)
        {
            turnOrder.Add(roundEndEnemy);
        }
    }

    void StartCurrentTurn()
    {
        ITurnTaker activeCombatant = turnOrder[currentTurnIndex];
        Debug.Log($"Turn Started: {activeCombatant.DisplayName}");
        activeCombatant.StartTurn();
    }

    public void AdvanceTurn()
    {
        turnOrder[currentTurnIndex].EndTurn();

        // Check win/loss conditions here (e.g., if enemy HP <= 0 or all players dead)

        // Advance to next combatant; wraps back to Player 1 after the AI enemy finishes
        currentTurnIndex = (currentTurnIndex + 1) % turnOrder.Count;
        StartCurrentTurn();
    }

    public void PlayerHitBoss(int damage)
    {
        roundEndEnemy.health -= damage;
    }
    public void PlayerHitPlayer(int damage, int playerDamaged)
    {
        coOpPlayers[playerDamaged].health -= damage;
    }
}
