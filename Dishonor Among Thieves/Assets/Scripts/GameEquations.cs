using NUnit.Framework;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

public static class GameEquations
{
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

    public static int[] CheckIfOccupied(List<Controller_PlayerController> players, bool isVertical, int aRow, int aCol, int range)
    {
        int[] objectsHit = new int[4];
        bool playerHit = false;
        if (isVertical)
        {
            //check player occupying a square
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < range; j++)
                {
                    if (players[i].row == aRow + j && players[i].column == aCol)
                    {
                        objectsHit[i] = i;
                        playerHit = true;
                    }
                }
            }
        }

        else
        {
            //check player occupying a square
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < range; j++)
                {
                    if (players[i].row == aRow && players[i].column == aCol + j)
                    {
                        objectsHit[i] = i;
                        playerHit = true;
                    }
                }
            }
        }

            // not occupied by any player (not checking boss for now)
        if (playerHit)
        {
            return objectsHit;
        }
        return null;
    }
}
