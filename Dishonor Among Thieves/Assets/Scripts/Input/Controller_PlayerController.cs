using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using static UnityEngine.Rendering.DebugUI.Table;

public class Controller_PlayerController : MonoBehaviour, ITurnTaker
{
    public string playerName = "Player 1";
    public string DisplayName => playerName;
    public int health = 10;
    public int row;
    public int column;

    private bool isMyTurn = false;
    private Controller_TurnManager controllerTurnManager;

    [SerializeField] private GameObject firstSlotButton;
    Animator myAnimator;

    void Awake() => controllerTurnManager = FindFirstObjectByType<Controller_TurnManager>();

    public void StartTurn()
    {
        isMyTurn = true;
        // Enable visual indicator / UI controls
        Debug.Log("MY TURN");
        myAnimator = GetComponent<Animator>();
    }

    public void EndTurn()
    {
        isMyTurn = false;
        // Disable visual indicator / UI controls
    }

    public void OnAction(InputAction.CallbackContext context)
    {
        if (!isMyTurn || !context.performed) return;

        // Perform move/attack logic...
        // TODO :: make a method for pressing the pass button in turn manager
        controllerTurnManager.AdvanceTurn();
    }

    public void OnMove(InputAction.CallbackContext ctx)
    {
        if (!isMyTurn || !ctx.performed)
        {
            return;
        }

        Vector2 move = ctx.ReadValue<Vector2>();
        float moveStraight = Mathf.Max(move.x, move.y);


    }

    // made here cause they all do the same thing
    public void OnBasicAttack(InputAction.CallbackContext ctx)
    {
        if (!isMyTurn || !ctx.performed)
        {
            return;
        }

        Ray ray = Camera.main.ScreenPointToRay(new Vector2(Mouse.current.position.x.ReadValue(), Mouse.current.position.y.ReadValue()));
        RaycastHit hit;

        //Debug.Log("Attacking");
        if (Physics.Raycast(ray, out hit, 100f))
        {
            // mouse clicked on a square to attack a player
            if (hit.collider.CompareTag("boardSquare"))
            {
                TileScript tile = hit.collider.gameObject.GetComponent<TileScript>();
                int playerDamaged = GameEquations.CheckIfOccupied(controllerTurnManager.coOpPlayers, tile.row, tile.column);
                // if any player
                if (playerDamaged >= 0)
                {
                    controllerTurnManager.PlayerHitPlayer(1, playerDamaged);
                    myAnimator.SetTrigger("Basic");
                }
                // if boss
                else if (tile.isBossSquare)
                {
                    controllerTurnManager.PlayerHitBoss(1);
                    myAnimator.SetTrigger("Basic");
                }
                // hit nothing
                else
                {
                    return;
                }
            }

        }
    }

    // make this in the inherited script for each character
    public virtual void OnSpecialAttack(InputAction.CallbackContext ctx)
    {
        if (!isMyTurn || !ctx.performed)
        {
            return;
        }

    }

    public void OnActionBar(InputAction.CallbackContext ctx)
    {
        if (!isMyTurn || !ctx.performed )
        {
            return;
        }

        controllerTurnManager.OnActionSelect = true;
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(firstSlotButton);
    }
}


