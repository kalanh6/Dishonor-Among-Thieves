using System.Collections;
using UnityEngine;

public class BossController : MonoBehaviour, ITurnTaker
{
    public string enemyName = "Goblin Boss";
    public string DisplayName => enemyName;
    public int health = 20;
    public int[] row = new int[2];
    public int[] column = new int[2];

    private Controller_TurnManager turnManager;

    void Awake() => turnManager = FindFirstObjectByType<Controller_TurnManager>();

    public void StartTurn()
    {
        StartCoroutine(ExecuteAITurn());
    }

    public void EndTurn()
    {
        // Clean up any AI turn visuals
    }

    private IEnumerator ExecuteAITurn()
    {
        // 1. Brief pause so human players can register that the AI turn started
        yield return new WaitForSeconds(0.8f);

        // 2. Pick a target (e.g., lowest HP player or random co-op player) & execute attack/move
        Debug.Log($"{enemyName} attacks the party!");

        // 3. Wait for attack animation to finish before passing turn back to Player 1
        yield return new WaitForSeconds(1.0f);

        turnManager.AdvanceTurn();
    }
}

