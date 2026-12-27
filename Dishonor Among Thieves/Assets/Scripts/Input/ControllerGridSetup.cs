using UnityEngine;
using UnityEngine.InputSystem;

public class ControllerGridSetup : MonoBehaviour
{
    [Header("Grid References")]
    [SerializeField] private Grid unityGrid;
    [SerializeField] private Vector2Int currentGridPos;

    [Header("Input Settings")]
    [SerializeField] private float moveCooldown = 0.15f;
    [SerializeField] private float stickDeadzone = 0.5f;

    private Vector2 moveInput;
    private float nextMoveTime;
    private Controller_TurnManager controllerTurnManager;

    void Awake()
    {
        controllerTurnManager = FindFirstObjectByType<Controller_TurnManager>();
    }

    private void Start()
    {
        SnapToGrid();
    }

    // Hook this up to your 'Navigate' action in the PlayerInput component
    public void OnNavigate(InputAction.CallbackContext context)
    {
        if (controllerTurnManager.OnActionSelect)
        {
            return;
        }

        moveInput = context.ReadValue<Vector2>();
    }

    // Hook this up to your 'Select' action in the PlayerInput component
    public void OnSelect(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            SelectCurrentTile();
        }
    }

    private void Update()
    {
        if (Time.time < nextMoveTime) return;

        Vector2Int step = Vector2Int.zero;

        // Prioritize the dominant axis to prevent accidental diagonal jumps on analog sticks
        if (Mathf.Abs(moveInput.x) > Mathf.Abs(moveInput.y))
        {
            if (Mathf.Abs(moveInput.x) >= stickDeadzone)
            {
                step.x = (int)Mathf.Sign(moveInput.x);
                //Debug.Log("Step X: " + step.x);
                if (currentGridPos.x <= -4 && step.x < 0)
                {
                    step.x = 0;
                }
                else if (currentGridPos.x >= 4.575 && step.x > 0)
                {
                    step.x = 0;
                }

            }
        }
        else
        {
            if (Mathf.Abs(moveInput.y) >= stickDeadzone)
            {
                step.y = (int)Mathf.Sign(moveInput.y);
                //Debug.Log("Step y: " + step.y);
                if (currentGridPos.y <= -4.575 && step.y < 0)
                {
                    step.y = 0;
                }
                else if (currentGridPos.y >= 4 && step.y > 0)
                {
                    step.y = 0;
                }
            }
                
        }
        //Debug.Log("-------------------------------");
        if (step != Vector2Int.zero)
        {
            
            

            currentGridPos += step;
            SnapToGrid();
            nextMoveTime = Time.time + moveCooldown;
        }
    }

    private void SnapToGrid()
    {
        // 1. Convert current world position to grid cell coordinates
        Vector3Int cellPosition = unityGrid.WorldToCell(new Vector3(currentGridPos.x, currentGridPos.y, transform.position.z));

        // 2. Get the exact center of that cell (accounts for cell size AND cell gap)
        transform.position = unityGrid.GetCellCenterWorld(cellPosition);

        //// GetCellCenterWorld ensures the cursor centers on the tile regardless of cell size
        //Vector3Int cellPos = new Vector3Int(currentGridPos.x, currentGridPos.y, 0);
        //transform.position = unityGrid.GetCellCenterWorld(cellPos);
    }

    private void SelectCurrentTile()
    {
        Debug.Log($"Selected Grid Cell: {currentGridPos}");
        // Trigger unit selection, tile highlighting, or pathfinding here
    }
}

