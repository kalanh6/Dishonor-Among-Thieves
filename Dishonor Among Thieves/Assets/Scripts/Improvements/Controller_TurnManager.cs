using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class Controller_TurnManager : MonoBehaviour
{
    [Header("Assign in Inspector")]
    public List<Controller_PlayerController> coOpPlayers; // Player 1, Player 2, etc.
    public BossController roundEndEnemy;     // The AI enemy at the end of the round
    public bool OnActionSelect = false;
    public ControllerGridSetup gridCursor;

    private List<ITurnTaker> turnOrder = new List<ITurnTaker>();
    private int currentTurnIndex = 0;

    // what action is currently happening
    [SerializeField] private GameObject firstSlotButton;
    private InputAction interactAction;
    private bool hasInteracted;
    public bool moving = false;
    public bool basicAttacking = false;
    public bool specialAttacking = false;

    void Start()
    {
        BuildTurnOrder();
        StartCurrentTurn();
        interactAction = InputSystem.actions.FindAction("Attack");
    }

    private void Update()
    {
        hasInteracted = interactAction.WasPressedThisFrame();

        if (hasInteracted)
        {
            
            if (moving)
            {
                Debug.Log("Moving!");
                coOpPlayers[currentTurnIndex].OnMove();
            }
            else if (basicAttacking)
            {
                Debug.Log("Basic Atk!");
                coOpPlayers[currentTurnIndex].OnBasicAttack();
            }
            else if (specialAttacking)
            {
                Debug.Log("Special Atk!");
                coOpPlayers[currentTurnIndex].OnSpecialAttack();
            }
        }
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
        gridCursor.NextPlayer(currentTurnIndex);

        currentTurnIndex = (currentTurnIndex + 1) % turnOrder.Count;
        StartCurrentTurn();
    }

    public void OnActionBar()
    {
        if (OnActionSelect == false)
        {
            OnActionSelect = true;
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(firstSlotButton);
            ActionDeselect();
        }
        else
        {
            OnActionSelect = false;
            EventSystem.current.SetSelectedGameObject(null);
        }

    }

    public void ActionSelect(string actionName)
    {
        switch (actionName)
        {
            case "Move":
                moving = true;
                basicAttacking = false;
                specialAttacking = false;
                break;
            case "Basic":
                basicAttacking = true;
                moving = false;
                specialAttacking = false;
                break;
            case "Special":
                specialAttacking = true;
                moving = false;
                basicAttacking = false;
                break;
        }
        OnActionBar();
    }

    public void ActionDeselect()
    {
        moving = true;
        basicAttacking = true;
        specialAttacking = true;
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
