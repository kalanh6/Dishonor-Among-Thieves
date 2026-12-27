using UnityEngine;
using UnityEngine.InputSystem;

public class Controller_PlayerController : MonoBehaviour, ITurnTaker
{
    public string playerName = "Player 1";
    public string DisplayName => playerName;

    private bool isMyTurn = false;
    private Controller_TurnManager controllerTurnManager;

    void Awake() => controllerTurnManager = FindFirstObjectByType<Controller_TurnManager>();

    public void StartTurn()
    {
        isMyTurn = true;
        // Enable visual indicator / UI controls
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
}


