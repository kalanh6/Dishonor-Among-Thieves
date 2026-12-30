using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using static UnityEngine.Rendering.DebugUI.Table;

public class Controller_PlayerController : MonoBehaviour, ITurnTaker
{
    public string playerName = "";
    public string DisplayName => playerName;
    public int health;
    public int movementRange;
    public int row;
    public int column;

    protected bool isMyTurn = false;
    protected Controller_TurnManager controllerTurnManager;
    protected BossController boss;
    protected ControllerGridSetup gridCursor;

    protected Animator myAnimator;

    void Awake() => controllerTurnManager = FindFirstObjectByType<Controller_TurnManager>();

    public void StartTurn()
    {
        movementRange = 50;
        isMyTurn = true;
        boss = controllerTurnManager.roundEndEnemy;
        gridCursor = controllerTurnManager.gridCursor;
        // Enable visual indicator / UI controls
        Debug.Log("MY TURN");
        myAnimator = GetComponent<Animator>();
    }

    public void EndTurn()
    {
        isMyTurn = false;
        // TODO: Add the end turn animation call
        // Disable visual indicator / UI controls
    }

    public void OnPassTurn(InputAction.CallbackContext context)
    {
        if (!isMyTurn || !context.performed) return;

        controllerTurnManager.AdvanceTurn();
    }

    public void OnMove()
    {
        int[] tile = gridCursor.SelectCurrentTile();

        if ((tile[0] == 4 || tile[0] == 5) && (tile[1] == 4 || tile[1] == 5))
        {
            return;
        }
        else if (GameEquations.CheckIfOccupied(controllerTurnManager.coOpPlayers, tile[0], tile[1]) != -1)
        {
            return;
        }

        if ((Mathf.Abs(tile[0] - row) + Mathf.Abs(tile[1] - column)) < movementRange)
        {
            Vector3Int cellPosition = gridCursor.unityGrid.WorldToCell(new Vector3(tile[1] - 4, tile[0] - 4, transform.position.z));

            // 2. Get the exact center of that cell (accounts for cell size AND cell gap)
            transform.position = gridCursor.unityGrid.GetCellCenterWorld(cellPosition);
            row = tile[0];
            column = tile[1];
        }
        controllerTurnManager.moving = false;
    }

    // made here cause they all do the same thing
    public void OnBasicAttack()
    {
        Debug.Log("Attacking");
        int[] tile = gridCursor.SelectCurrentTile();
        if (row == tile[0] && column == tile[1])
        {
            Debug.Log("Attacking itself");
            return;
        }

        int playerDamaged = GameEquations.CheckIfOccupied(controllerTurnManager.coOpPlayers, tile[0], tile[1]);
        // if any player
        if (playerDamaged >= 0)
        {
            Debug.Log("Attacking player");
            controllerTurnManager.PlayerHitPlayer(1, playerDamaged);
            myAnimator.SetTrigger("Basic");
        }
        // if boss
        else if ((tile[0] == 4 || tile[0] == 5) && (tile[1] == 4 || tile[1] == 5))
        {
            Debug.Log("Attacking boss");
            controllerTurnManager.PlayerHitBoss(1);
            myAnimator.SetTrigger("Basic");
        }
        // hit nothing
        else
        {
            Debug.Log("Attacking nothing");
            return;
        }
        controllerTurnManager.basicAttacking = false;
    }

    // make this in the inherited script for each character
    public virtual void OnSpecialAttack()
    {


    }

    
}


