using UnityEngine;
using UnityEngine.InputSystem;

public class Duelist : Controller_PlayerController
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerName = "Duelist";
        health = 10;
    }

    // Update is called once per frame
    public override void OnSpecialAttack(InputAction.CallbackContext ctx)
    {
        base.OnSpecialAttack(ctx);

        Ray ray = Camera.main.ScreenPointToRay(new Vector2(Mouse.current.position.x.ReadValue(), Mouse.current.position.y.ReadValue()));
        RaycastHit hit;

        //Debug.Log("Attacking");
        if (Physics.Raycast(ray, out hit, 100f))
        {
            // mouse clicked on a square to attack a player
            if (hit.collider.CompareTag("boardSquare"))
            {
                TileScript tile = hit.collider.gameObject.GetComponent<TileScript>();
                bool isVertical;
                int range;

                if (row == tile.row && !(column == tile.column))
                {
                    isVertical = true;
                    range = Mathf.Abs(column - tile.column);
                }
                else if (column == tile.column && !(row == tile.row))
                {
                    isVertical = false;
                    range = Mathf.Abs(row - tile.row);
                }
                else
                {
                    return;
                }
                
                int[] playerDamaged = GameEquations.CheckIfOccupied(controllerTurnManager.coOpPlayers, isVertical, tile.row, tile.column, range);
                // if any player
                if (playerDamaged != null)
                {
                    for (int i = 0; i < playerDamaged.Length; i++)
                    {
                        controllerTurnManager.PlayerHitPlayer(1, i);
                    }
                    
                }
                // if boss
                if (isVertical)
                {
                    for (int i = 0; i < boss.row.Length; i++)
                    {
                        if (controllerTurnManager.roundEndEnemy.row[i] - tile.row >= range && (tile.column == boss.column[0] || tile.row == boss.column[1]))
                        {
                            controllerTurnManager.PlayerHitBoss(1);
                        }
                    }
                }
                else if (!isVertical)
                {
                    for (int i = 0; i < controllerTurnManager.roundEndEnemy.row.Length; i++)
                    {
                        if (boss.column[i] - tile.column >= range && (tile.row == boss.row[0] || tile.row == boss.row[1]))
                        {
                            controllerTurnManager.PlayerHitBoss(1);
                        }
                    }
                }
                // hit nothing
                if (playerDamaged == null)
                {
                    return;
                }

                myAnimator.SetTrigger("Special");
            }
        }
    }
}
