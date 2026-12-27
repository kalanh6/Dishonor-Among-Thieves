using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public static class GameEquations
{
    // Example 1: Calculate 2D distance between two points
    //public static float GetDistance2D(Vector2 pointA, Vector2 pointB)
    //{
    //    return Vector2.Distance(pointA, pointB);
    //}

    //// Example 2: Custom damage formula
    //public static float CalculateDamage(float baseDamage, float armor, float critMultiplier = 1f)
    //{
    //    float mitigated = baseDamage * (100f / (100f + armor));
    //    return mitigated * critMultiplier;
    //}

    //// Example 3: Angle in degrees from one 2D position to another
    //public static float GetAngleToTarget(Vector2 origin, Vector2 target)
    //{
    //    Vector2 direction = target - origin;
    //    return Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
    //}

    public static bool CheckAdjacentMath(int aRow, int aCol, int bRow, int bCol)
    {
        if (Mathf.Abs(aRow - bRow) <= 1)
        {
            if (Mathf.Abs(aCol - bCol) <= 1)
            {
                return true;
            }
        }
        return false;
    }

    public static bool CheckCardinalMath(int aRow, int aCol, int bRow, int bCol)
    {
        if (Mathf.Abs(aRow - bRow) == 1)
        {
            if (Mathf.Abs(aCol - bCol) < 1)
            {
                return true;
            }
        }
        if (Mathf.Abs(aCol - bCol) == 1)
        {
            if (Mathf.Abs(aRow - bRow) < 1)
            {
                return true;
            }
        }
        if (aRow == bRow && aCol == bCol)
        {
            return true;
        }
        return false;
    }

    public static int CheckIfOccupied(List<Controller_PlayerController> players, int aRow, int aCol)
    {
        //check player occupying a square
        for (int i = 0; i < 4; i++)
        {
            if (players[i].row == aRow && players[i].column == aCol)
            {
                return i;
            }
        }

        // not occupied by any player (not checking boss for now)
        return -1;
    }
}
