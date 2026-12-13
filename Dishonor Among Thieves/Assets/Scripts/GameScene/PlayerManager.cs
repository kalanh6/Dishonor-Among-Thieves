//using System.Runtime.InteropServices.WindowsRuntime;
using TMPro;

//using Unity.VectorGraphics;
//using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
//using static UnityEditor.ShaderGraph.Internal.KeywordDependentCollection;
//using static UnityEngine.Rendering.DebugUI.Table;

public class PlayerManager : MonoBehaviour
{
    public int playerCount;

    [SerializeField]
    public GameObject[] players = new GameObject[4];
    int playersAlive;

    // to make it easier to pass to the next script
    public PlayerScript currentPlayerScript;

    int currentPlayer = 0; // goes 0-3 for 4 players to keep a normal index


    [SerializeField]
    public Slider[] healthBars = new Slider[4];

    [SerializeField]
    Button moveButton;

    [SerializeField]
    Button attackButton;

    [SerializeField]
    Button specialAttackButton;

    //Variables from turn manager
    // goes from 0-3 and then resets
    public int playerIndex = 0;
    [SerializeField]
    public BossScript boss;

    [SerializeField]
    TMP_Text playerTurnText;

    [SerializeField]
    internal TMP_Text damageLog;

     [SerializeField]
    internal int maxMove;

    [SerializeField]
    GameManager gameManager;

    [SerializeField]
    GameObject actionBarGroup;

    [SerializeField]
    Canvas canvasUI;

    //Animation variables
    public Animator currentAnimator;

    //damage log variables
    private string[] opponentsHit = new string[4];
    private int hitBoss = 0;
    private bool hitPlayers = false;

    // changing how the camera moves
    public bool moveCamera = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerCount = players.Length;
        currentPlayerScript = players[playerIndex].GetComponent<PlayerScript>();
        currentAnimator = players[playerIndex].GetComponent<Animator>();
        currentAnimator.SetBool("Idle", true);

        //from turn man
        MoveCamera();

        playersAlive = players.Length;

        //UpdateHealthBars();
        //OnClickPass();

        gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();

    }

    // from turn man
    public void LateUpdate()
    {
        if (!(Mouse.current.rightButton.isPressed))
        {
            MoveCamera();
        }
    }

    // Update is called once per frame
    void Update()
    {
        // Move Function call----------------------------------------------------------
        // all done in PlayerScript but called here for the current Player
        // the move button was pressed and now waiting for where the player will move to
        if (currentPlayerScript.isTargeting)
        {
            currentPlayerScript.HighlightSelected();
            if(Mouse.current.leftButton.wasPressedThisFrame){
                currentPlayerScript.MoveSelected();
            }
        }

        // Attack Function
        // all done in PlayerScript but called here for the current Player
        // the attack button was pressed and now waiting for who the player will attack

        if (currentPlayerScript.isAttacking)
        {
            currentPlayerScript.HighlightBasic();

            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                currentPlayerScript.AttackSelected();
                if(specialAttackButton.interactable){
                 specialAttackButton.interactable = !currentPlayerScript.hasAttacked;
                }
                attackButton.interactable = !currentPlayerScript.hasAttacked;
            }
        }

        

        

        if (currentPlayerScript.isSpecialAttacking)
        {
            // checking which special attack to do - different per class
            switch (playerIndex)
            {
                case 0:
                    currentPlayerScript.HighlightSelected();
                    if (Mouse.current.leftButton.wasPressedThisFrame)
                    {
                        currentPlayerScript.AttackSpecial();
                    }
                    break;
                case 1:
                    currentPlayerScript.HighlightAOE();

                    if (Mouse.current.leftButton.wasPressedThisFrame)
                    {
                        Debug.Log("specialAttack clicked");
                        currentPlayerScript.AttackSpecialMage();
                    }
                    break;
                case 2:
                    currentPlayerScript.HighlightCharge();
                    if (Mouse.current.leftButton.wasPressedThisFrame)
                    {
                        currentPlayerScript.AttackSpecialTank();
                    }
                    break;
                case 3:
                    currentPlayerScript.HighlightHeal();
                    if (Mouse.current.leftButton.wasPressedThisFrame)
                    {
                        currentPlayerScript.AttackSpecialHealer();
                    }
                    break;
                default:
                    break;
            }

            specialAttackButton.interactable = !currentPlayerScript.hasAttacked;
            attackButton.interactable = !currentPlayerScript.hasAttacked;
        }

        // change scene when boss dies
        if (boss.hp <= 0)
        {
            //gameManager.AddPoints(5, playerIndex);
            gameManager.playerWon = true;
            gameManager.playerWhoWon = playerIndex;
            UpdateHealthBars();
            SceneManager.LoadScene("EndlessModeEnd");
        }
    }
    
    internal void ResetAttacked(){
        foreach(GameObject player in players){
            player.GetComponent<PlayerScript>().hasBeenAttacked = false;
        }
    }

    #region OnClick functions for Move/Attack/Etc
    public void OnMoveClick()
    {
        // player hit Move button and now needs to click a square to move to
        // Moving happens in the update and MoveSelected in PlayerScript
        if (currentPlayerScript.hasMoved == false && currentPlayerScript.isTargeting == false)
        {
            currentPlayerScript.isTargeting = true;

            currentPlayerScript.isAttacking = false;
            currentPlayerScript.isSpecialAttacking = false;
            currentPlayerScript.AOEgroup.transform.position = new Vector3(-10, 0, -2f);
        }
        // turn off targeting if player hit the move button again before moving
        //else
        //{
        //    currentPlayerScript.isTargeting = false;
        //}
        FindFirstObjectByType<AudioManager>().Play("ClickSound");
    }

    public void OnAttackClick()
    {
        //Debug.Log(currentPlayerScript.hasAttacked);
        //Debug.Log(currentPlayerScript.isAttacking);

        // player hit Move button and now needs to click a square to move to
        // Moving happens in the update and MoveSelected in PlayerScript
        if (currentPlayerScript.hasAttacked == false && currentPlayerScript.isAttacking == false)
        {
            currentPlayerScript.isAttacking = true;

            currentPlayerScript.isTargeting = false;
            currentPlayerScript.isSpecialAttacking = false;
            currentPlayerScript.AOEgroup.transform.position = new Vector3(-18.9648f, 0, -2f);
        }
        // turn off targeting if player hit the move button again before moving
        //else
        //{
        //    currentPlayerScript.isAttacking = false;
        //}
        FindFirstObjectByType<AudioManager>().Play("ClickSound");
    }

    // will need to be fixed so clicking basic attack and special attack rgight after doesnt turn it off
    public void OnSpecialAttackClick()
    {
        // player hit Move button and now needs to click a square to move to
        // Moving happens in the update and MoveSelected in PlayerScript
        if (currentPlayerScript.hasAttacked == false && currentPlayerScript.isSpecialAttacking == false)
        {
            currentPlayerScript.isSpecialAttacking = true;

            currentPlayerScript.isTargeting = false;
            currentPlayerScript.isAttacking = false;
        }
        // turn off targeting if player hit the move button again before moving
        //else
        //{
        //    currentPlayerScript.isSpecialAttacking = false;
        //    currentPlayerScript.AOEgroup.transform.position = new Vector3(-10, 0, -2f);
        //}
        FindFirstObjectByType<AudioManager>().Play("ClickSound");
    }
    #endregion

    public bool CheckAdjacentPlayer(int row, int column, int damage, bool isBoss)
    {
        bool returnBool = false;
        // int rowDiff;
        // int colDiff;
        for (int i = 0; i < playerCount; i++)
        {
            PlayerScript player = players[i].GetComponent<PlayerScript>();
            if (player.row == row && player.column == column)
            {
                continue;
            }
            //Debug.Log($"Player Checked: Player {i + 1} \n row: {player.row} col: {player.column}");
            //Debug.Log($"Attacker At:\n row: {row} col: {column}");
            // rowDiff = Mathf.Abs(player.row - row);
            // colDiff = Mathf.Abs(player.column - column);
            //if ((rowDiff == 1 ^ colDiff == 1) && (rowDiff == 0 ^ colDiff == 0)) no diagonal code
            // if (rowDiff <= 1 && colDiff <= 1)
            if(CheckAdjacentMath(player.row, player.column, row, column))
            {
                if(!player.hasBeenAttacked)
                {
                    //Debug.Log(player.health + " hp now");
                    player.health -= damage;
                    FindFirstObjectByType<AudioManager>().Play("PlayerHitSound");
                    //Debug.Log(player.health + " hp now");
                    returnBool = true;
                    player.hasBeenAttacked = true;
                    if(!isBoss){
                        opponentsHit[i] = i.ToString();
                        hitPlayers = true;
                        Debug.Log(i);
                        //damageLog.text = "Player " + (playerIndex + 1) + " attacked Player " + player.playerNumber + " for " + damage + "damage.";
                        //CheckDeath(i);
                    }
                    UpdateHealthBars();
                }
            }
        }
        if(isBoss){
            hitBoss += 1;
        }
        SetDamageLogText(damage);
        return returnBool;  
    }

    public bool CheckAdjacentMath(int aRow, int aCol, int bRow, int bCol){
        if(Mathf.Abs(aRow - bRow) <= 1){
            if(Mathf.Abs(aCol - bCol) <= 1){
                return true;
            }
        }
        return false;
    }

    public bool CheckCardinalMath(int aRow, int aCol, int bRow, int bCol)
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

    public bool CheckBossAttack2(int num, bool row, int damage){
        bool returnBool = false;
        for (int i = 0; i < playerCount; i++)
        {
            PlayerScript player = players[i].GetComponent<PlayerScript>();
            if(row){
                if(player.row == num){
                    player.health -= damage;
                    FindFirstObjectByType<AudioManager>().Play("PlayerHitSound");
                    returnBool = true;
                }
            }

            if(!row){
                if(player.column == num){
                    player.health -= damage;
                    FindFirstObjectByType<AudioManager>().Play("PlayerHitSound");
                    returnBool = true;
                }
            }
        }
        UpdateHealthBars();
         damageLog.text = "The Boss attacked all of its rows and columns";
        return returnBool;
    }

    public bool CheckSpecialAttack(int sRow, int sCol, int damage){
        int distance = 0;
        string dir = "";
        bool isVertical = false;
        bool returnBool = false;
        PlayerScript player;
        if(sRow == currentPlayerScript.row && Mathf.Abs(sCol - currentPlayerScript.column) <= 3){
            distance = sCol - currentPlayerScript.column;
        }
        //equal columns, less than 3 difference rows
        else if(sCol == currentPlayerScript.column && Mathf.Abs(sRow - currentPlayerScript.row) <= 3){
            distance = sRow - currentPlayerScript.row;
            isVertical = true;
        }

        if(isVertical){
            if(distance < 0){
                dir = "up";
            }
            else{
                dir = "down";
            }
        }

        if(!isVertical){
            if(distance < 0){
                dir = "left";
            }
            else{
                dir = "right";
            }
        }
        //Debug.Log($"Special {dir} for {Mathf.Abs(distance)} squares");
        //player check
        for(int i = 0; i < playerCount; i++){
            player = players[i].GetComponent<PlayerScript>();
            if (player.row == currentPlayerScript.row && player.column == currentPlayerScript.column)
            {
                continue;
            }
            switch(dir){
                case "left":
                    if(player.column - currentPlayerScript.column >= distance && player.row == currentPlayerScript.row){
                        player.health -= damage;
                        FindFirstObjectByType<AudioManager>().Play("PlayerHitSound");
                        //checkDeath(i);
                        //Debug.Log($"Player {i+1} hit by special");
                        //damageLog.text = "Player " + (playerIndex + 1) + " attacked Player " + (i+1) + " for " + 2 + " damage.";
                        returnBool = true;

                        opponentsHit[i] = i.ToString();
                        hitPlayers = true;
                    }
                break;
                case "right":
                    if(player.column - currentPlayerScript.column <= distance && player.row == currentPlayerScript.row){
                        player.health -= damage;
                        FindFirstObjectByType<AudioManager>().Play("PlayerHitSound");
                        //CheckDeath(i);
                        //Debug.Log($"Player {i+1} hit by special");
                        //damageLog.text = "Player " + (playerIndex + 1) + " attacked Player " + (i+1) + " for " + 2 + " damage.";
                        returnBool = true;

                        opponentsHit[i] = i.ToString();
                        hitPlayers = true;
                    }
                break;
                case "up":
                    if(player.row - currentPlayerScript.row >= distance && player.column == currentPlayerScript.column){
                        player.health -= damage;
                        FindFirstObjectByType<AudioManager>().Play("PlayerHitSound");
                        //checkDeath(i);
                        //Debug.Log($"Player {i+1} hit by special");
                        //damageLog.text = "Player " + (playerIndex + 1) + " attacked Player " + (i+1) + " for " + 2 + " damage.";
                        returnBool = true;

                        opponentsHit[i] = i.ToString();
                        hitPlayers = true;
                    }
                break;
                case "down":
                    if(player.row - currentPlayerScript.row <= distance && player.column == currentPlayerScript.column){
                        player.health -= damage;
                        FindFirstObjectByType<AudioManager>().Play("PlayerHitSound");
                        //checkDeath(i);
                        //Debug.Log($"Player {i+1} hit by special");
                        //damageLog.text = "Player " + (playerIndex + 1) + " attacked Player " + (i+1) + " for " + 2 + " damage.";
                        returnBool = true;

                        opponentsHit[i] = i.ToString();
                        hitPlayers = true;
                    }
                break;
                default:
                    break;
            }
        }
        UpdateHealthBars();
        //boss check
        for(int k = 0; k < boss.rows.Length; k++){
            for(int j = 0; j < boss.columns.Length; j++){
                switch(dir){
                    case "left":
                        if(boss.columns[j] - currentPlayerScript.column >= distance && boss.rows[k] == currentPlayerScript.row){
                            boss.hp -= damage; 
                            FindFirstObjectByType<AudioManager>().Play("BossHitSound");
                            //checkDeath(4);
                            //Debug.Log($"Boss hit by special");
                            returnBool = true;

                            hitBoss += 1;
                        }
                    break;
                    case "right":
                        if(boss.columns[j] - currentPlayerScript.column <= distance && boss.rows[k] == currentPlayerScript.row){
                            boss.hp -= damage; 
                            FindFirstObjectByType<AudioManager>().Play("BossHitSound");
                            //CheckDeath(4);
                            //TEST THIS
                            //Debug.Log($"Boss hit by special");
                            returnBool = true;

                            hitBoss += 1;
                        }
                    break;
                    case "up":
                        if(boss.rows[k] - currentPlayerScript.row >= distance && boss.columns[j] == currentPlayerScript.column){
                            boss.hp -= damage; 
                            FindFirstObjectByType<AudioManager>().Play("BossHitSound");
                            //checkDeath(4);
                            //Debug.Log($"Boss hit by special");
                            returnBool = true;

                            hitBoss += 1;
                        }
                    break;
                    case "down":
                        if(boss.rows[k] - currentPlayerScript.row <= distance && boss.columns[j] == currentPlayerScript.column){
                            boss.hp -= damage;
                            FindFirstObjectByType<AudioManager>().Play("BossHitSound");
                            //checkDeath(4); 
                            //Debug.Log($"Boss hit by special");
                            returnBool = true;

                            hitBoss += 1;
                        }
                    break;
                    default:
                    break;
                }
            }
        }
        if (returnBool)
        {
            currentPlayerScript.specialCooldown = 3;
            currentAnimator.SetTrigger("Special");
        }

        SetDamageLogText(damage);
        return returnBool;
    }

    public bool CheckSpecialAttackMage(int sRow, int sCol, int distanceAllowed, int damage)
    {
        bool returnBool = false;
        int playerRow = currentPlayerScript.row;
        int playerCol = currentPlayerScript.column;

        // didnt hit a close enough square to self
        if (distanceAllowed - Mathf.Abs(playerCol - sCol) - Mathf.Abs(playerRow - sRow) < 0)
        {
            //Debug.Log("Clicked bad square");
            return false;
        }

        //Debug.Log("Clicked good square");


        // checks all players to be next to clicked square
        for (int i = 0; i < playerCount; i++)
        {
            PlayerScript player = players[i].GetComponent<PlayerScript>();

            // hit a player
            if (CheckCardinalMath(sRow, sCol, player.row, player.column))
            {
                player.health -= damage;
                FindFirstObjectByType<AudioManager>().Play("PlayerHitSound");
                //checkDeath(i);
                returnBool = true;

                opponentsHit[i] = i.ToString();
                hitPlayers = true;
            }
        }

        // check for boss hit
        for (int i = 0; i < boss.rows.Length; i++)
        {
            for (int j = 0; j < boss.columns.Length; j++)
            {
                if (CheckCardinalMath(sRow, sCol, boss.rows[i], boss.columns[j]))
                {
                    //Debug.Log($"Boss Hit at {boss.hp} health");
                    boss.hp -= damage;
                    FindFirstObjectByType<AudioManager>().Play("BossHitSound");
                    //checkDeath(4);
                   // Debug.Log($"Boss is now at {boss.hp} health");
                    returnBool = true;

                    hitBoss += 1;
                }
            }
        }

        //Show the players what took damage
        UpdateHealthBars();
        if (returnBool)
        {
            currentPlayerScript.specialCooldown = 3;
            currentAnimator.SetTrigger("Special");
        }

        SetDamageLogText(damage);
        return returnBool;
    }
    public bool CheckSpecialAttackTank(int sRow, int sCol, int distanceAllowed, int damage)
    {
        // needs to be in a signle cardinal direction from the player
        // needs to check for walls hit/not hit
        // needs to hit players in the path it moves
        // needs to lerp the player in that direction
        // needs to check hitting boss and hit for both squares hit


        int playerRow = currentPlayerScript.row;
        int playerCol = currentPlayerScript.column;

        #region CheckDistance
        // checking for distance it moves
        // if too far it doesnt begin moving
        if (!(sRow == currentPlayerScript.row || sCol == currentPlayerScript.column))
        {
            //Debug.Log("Clicked bad square");
            return false;
        }
        if (sRow == currentPlayerScript.row && sCol == currentPlayerScript.column)
        {
            //Debug.Log("Clicked bad square");
            return false;
        }

        // good distance -> start charging
        //Debug.Log("Clicked good square");
        #endregion
        #region Check direction
        int distance = 0;
        string dir = "";
        bool isVertical = false;
        PlayerScript player;

        if (sRow == currentPlayerScript.row && Mathf.Abs(sCol - currentPlayerScript.column) <= distanceAllowed)
        {
            distance = sCol - currentPlayerScript.column;
        }
        //equal columns, less than 3 difference rows
        else if (sCol == currentPlayerScript.column && Mathf.Abs(sRow - currentPlayerScript.row) <= distanceAllowed)
        {
            distance = sRow - currentPlayerScript.row;
            isVertical = true;
        }

        if (isVertical)
        {
            if (distance < 0)
            {
                dir = "up";

                //check if you hit a wall
                if (sRow == 0)
                {
                    currentPlayerScript.health -= damage;
                    FindFirstObjectByType<AudioManager>().Play("PlayerHitSound");
                    opponentsHit[playerIndex] = playerIndex.ToString();
                    hitPlayers = true;
                    //checkDeath(2);
                }
            }
            else
            {
                dir = "down";

                //check if you hit a wall
                if (sRow == 8)
                {
                    currentPlayerScript.health -= damage;
                    FindFirstObjectByType<AudioManager>().Play("PlayerHitSound");
                    opponentsHit[playerIndex] = playerIndex.ToString();
                    hitPlayers = true;
                    //checkDeath(2);
                }
            }
        }

        if (!isVertical)
        {
            if (distance < 0)
            {
                dir = "left";

                //check if you hit a wall
                if (sCol == 0)
                {
                    currentPlayerScript.health -= damage;
                    FindFirstObjectByType<AudioManager>().Play("PlayerHitSound");
                    opponentsHit[playerIndex] = playerIndex.ToString();
                    hitPlayers = true;
                    //checkDeath(2);
                }
            }
            else
            {
                dir = "right";

                //check if you hit a wall
                if (sCol == 8)
                {
                    currentPlayerScript.health -= damage;
                    FindFirstObjectByType<AudioManager>().Play("PlayerHitSound");
                    opponentsHit[playerIndex] = playerIndex.ToString();
                    hitPlayers = true;
                    //checkDeath(2);
                }
            }
        }

        // checks all players to be next to clicked square
        for (int i = 0; i < playerCount; i++)
        {
            // dont hit yourself - (could turn this part off for a bit more strategy)
            player = players[i].GetComponent<PlayerScript>();
            if (i == playerIndex)
            {
                continue;
            }

            // checking columns for players
            if (isVertical)
            {
                // only check if its possible to hit
                if (player.column == currentPlayerScript.column)
                {
                    //check up
                    if (dir == "up")
                    {
                        if (CheckSquareBetween(player.row, sRow, currentPlayerScript.row))
                        {
                            //checkDeath(i);
                            player.health -= damage;
                            FindFirstObjectByType<AudioManager>().Play("PlayerHitSound");
                            opponentsHit[i] = i.ToString();
                            hitPlayers = true;
                        }
                    }

                    //check down
                    else if (dir == "down")
                    {
                        if (CheckSquareBetween(player.row, currentPlayerScript.row, sRow))
                        {
                            player.health -= damage;
                            FindFirstObjectByType<AudioManager>().Play("PlayerHitSound");
                            //checkDeath(i);
                            opponentsHit[i] = i.ToString();
                            hitPlayers = true;
                        }
                    }
                }
                else
                {
                    continue;
                }
            }

            //checking rows for players
            if (!isVertical)
            {
                if (player.row == currentPlayerScript.row)
                {
                    //check left
                    if (dir == "left")
                    {
                        if (CheckSquareBetween(player.column, sCol, currentPlayerScript.column))
                        {
                            player.health -= damage;
                            FindFirstObjectByType<AudioManager>().Play("PlayerHitSound");
                            //checkDeath(i);
                            opponentsHit[i] = i.ToString();
                            hitPlayers = true;
                        }
                    }

                    //check right
                    else if (dir == "right")
                    {
                        if (CheckSquareBetween(player.column, currentPlayerScript.column, sCol))
                        {
                            player.health -= damage;
                            FindFirstObjectByType<AudioManager>().Play("PlayerHitSound");
                            //checkDeath(i);
                            opponentsHit[i] = i.ToString();
                            hitPlayers = true;
                        }
                    }
                }
            }
        }

        if (isVertical)
        {
            if (currentPlayerScript.column == 4 || currentPlayerScript.column == 5)
            {
                for (int i = 0; i < boss.rows.Length; i++)
                {

                    //check up
                    if (dir == "up")
                    {
                        if (CheckSquareBetween(boss.rows[i], sRow, currentPlayerScript.row))
                        {
                            boss.hp -= damage;
                            FindFirstObjectByType<AudioManager>().Play("BossHitSound");
                            //checkDeath(4);
                            hitBoss += 1;
                        }
                    }

                    //check down
                    else if (dir == "down")
                    {
                        if (CheckSquareBetween(boss.rows[i], currentPlayerScript.row, sRow))
                        {
                            boss.hp -= damage;
                            FindFirstObjectByType<AudioManager>().Play("BossHitSound");
                            //checkDeath(4);
                            hitBoss += 1;
                        }
                    }
                }
            }
        }
        else
        {
            if (currentPlayerScript.row == 4 || currentPlayerScript.row == 5)
            {
                for (int i = 0; i < boss.columns.Length; i++)
                {
                    //check up
                    if (dir == "left")
                    {
                        if (CheckSquareBetween(boss.columns[i], sCol, currentPlayerScript.column))
                        {
                            boss.hp -= damage;
                            FindFirstObjectByType<AudioManager>().Play("BossHitSound");
                            //checkDeath(4);
                            hitBoss += 1;
                        }
                    }

                    //check down
                    else if (dir == "right")
                    {
                        if (CheckSquareBetween(boss.columns[i], currentPlayerScript.column, sCol))
                        {
                            boss.hp -= damage;
                            FindFirstObjectByType<AudioManager>().Play("BossHitSound");
                            //checkDeath(4);
                            hitBoss += 1;
                        }
                    }
                }
            }
        }
        #endregion
        //Show the players what took damage
        UpdateHealthBars();
        currentPlayerScript.specialCooldown = 0;
        currentAnimator.SetTrigger("Special");
        SetDamageLogText(damage);
        return true;
    }

    public void CheckSpecialAttackHeal(int damage){
        int bossGiveBack; // 1 per player. Damage each player for 2
        PlayerScript player;
        for(int i = 0; i < playerCount; i++){
            player = players[i].GetComponent<PlayerScript>();
            if(player.row == currentPlayerScript.row && player.column == currentPlayerScript.column){
            continue;
            }
            if(player.health <= 0){
                continue;
            }
            //Debug.Log($"Healing boss and attacking Player {i+1}");
            player.health -= damage;
            FindFirstObjectByType<AudioManager>().Play("PlayerHitSound");
            //checkDeath(i);
            boss.hp += Mathf.Abs(damage / 2);

            opponentsHit[i] = i.ToString();
            hitPlayers = true;
            hitBoss = Mathf.Abs(damage / 2);
        }
        currentPlayerScript.health += damage;
        UpdateHealthBars();
        currentPlayerScript.specialCooldown = 3;
        currentAnimator.SetTrigger("Special");
        SetDamageLogText(damage);
    }

    public bool CheckSquare(int row, int column, bool moving)
    {
        if(moving){
            //Debug.Log($"Trying to move from {currentPlayerScript.row}, {currentPlayerScript.column} to {row}, {column}");
        }
        if(currentPlayerScript.isTargeting){
            //Debug.Log(row + " " + column);

            for (int i = 0; i < playerCount; i++)
            {
                PlayerScript player = players[i].GetComponent<PlayerScript>();
                //Debug.Log(i);

                if ((player.row == row) && (player.column == column))
                {
                    if(moving){
                    currentPlayerScript.isTargeting = false;
                    }
                    return false;
                }
                if((Mathf.Abs(currentPlayerScript.row - row) + Mathf.Abs(currentPlayerScript.column - column)) > maxMove){
                    if(moving){
                    currentPlayerScript.isTargeting = false;
                    }
                    return false;
                }
            }
            //Debug.Log("Moved");
            if(moving){
                moveButton.interactable = false;
            }
            return true;
        }
        if(currentPlayerScript.isAttacking){
            if(CheckAdjacentMath(currentPlayerScript.row, currentPlayerScript.column, row, column)){
                return true;
            }
        }
        if(currentPlayerScript.isSpecialAttacking){
            //Debug.Log("check square");
            if(currentPlayerScript.column == column && currentPlayerScript.row == row){
                //Debug.Log("check self");
                return false;
            }
            switch (playerIndex)
            {
                case 0:
                case 2:
                    if (row == currentPlayerScript.row && Mathf.Abs(column - currentPlayerScript.column) <= 3)
                    {
                        return true;
                    }
                    //equal columns, less than 3 difference rows
                    else if (column == currentPlayerScript.column && Mathf.Abs(row - currentPlayerScript.row) <= 3)
                    {
                        return true;
                    }
                    return false;
                case 1:
                case 3:
                    //Debug.Log("got to player index 1/3");
                    //the 5 is distance allowed (didnt feel like moving it
                    if ((2 - Mathf.Abs(currentPlayerScript.column - column) - Mathf.Abs(currentPlayerScript.row - row)) >= 0)
                    {
                        return true;
                    }
                    return false;

                default:
                    break;
            }
            
        }

        for (int i = 0; i < playerCount; i++)
        {
            PlayerScript player = players[i].GetComponent<PlayerScript>();
            //Debug.Log(i);

            if ((player.row == row) && (player.column == column))
            {
                
                return true;
            }
        }
        return false;
    }

    private void UpdateHealthBars()
    {
        int alive = players.Length;
        for (int i = 0; i < healthBars.Length; i++)
        {
            healthBars[i].value = players[i].GetComponent<PlayerScript>().health;
            

            if (players[i].GetComponent<PlayerScript>().health <= 0)
            {
                alive--;

                Vector3 moveBehind = new Vector3(players[i].transform.position.x, players[i].transform.position.y, 5);
                players[i].transform.position = moveBehind;

                //make them never hit again by anything
                players[i].GetComponent<PlayerScript>().row = -2;
                players[i].GetComponent<PlayerScript>().column = -2;

                CheckDeath(i);

                // if (playerIndex != i)
                // {
                //     gameManager.AddPoints(5, playerIndex);
                // }
            }

        }
        playersAlive = alive;

        CheckDeath(4);
    }

    public void OnClickPass()
    {
        UpdateHealthBars();
        healthBars[playerIndex].handleRect.GetComponent<Image>().color = Color.grey;

        currentAnimator.SetBool("Idle", false);

        if (playerIndex == 3)
        { //change to total Players instead of 4
            if(boss.adjacentAttack){
            boss.BossAttack();
            }
            else if(!boss.adjacentAttack){
            boss.BossAttack2();
            }
            
            playerIndex = 0;
            for(int i = 0; i < playerCount; i++){
                if(players[i].GetComponent<PlayerScript>().specialCooldown > 0){
                    players[i].GetComponent<PlayerScript>().specialCooldown--;
                }
            }
        }
        else
        {
            playerIndex += 1;
        }

        currentAnimator = players[playerIndex].GetComponent<Animator>();
        currentAnimator.SetBool("Idle", true);

        if (players[playerIndex].GetComponent<PlayerScript>().health <= 0)
        {

            Vector3 moveBehind = new Vector3(players[playerIndex].transform.position.x, players[playerIndex].transform.position.y, 5);
            players[playerIndex].transform.position = moveBehind;
            
            //make them never hit again by anything
            players[playerIndex].GetComponent<PlayerScript>().row = -2;
            players[playerIndex].GetComponent<PlayerScript>().column = -2;

            if (playersAlive > 0)
            {
                OnClickPass();
            }
            else
            {
                gameManager.playerWon = false;
                SceneManager.LoadScene("EndlessModeEnd");
            }
        }

        //playerTurnText.text = "Player " + (playerIndex);

        // give playerManager the correct current player script for the next player
        currentPlayerScript = players[playerIndex].GetComponent<PlayerScript>();
        players[playerIndex].GetComponent<PlayerScript>().hasMoved = false;
        players[playerIndex].GetComponent<PlayerScript>().hasAttacked = false;
        players[playerIndex].GetComponent<PlayerScript>().isAttacking = false;
        players[playerIndex].GetComponent<PlayerScript>().isSpecialAttacking = false;

        healthBars[playerIndex].handleRect.GetComponent<Image>().color = healthBars[playerIndex].fillRect.GetComponent<Image>().color;
        //Debug.Log($"Current player = {playerIndex}");



        if(currentPlayerScript.specialCooldown == 0){
            specialAttackButton.interactable = true;
        }
        else if(currentPlayerScript.specialCooldown != 0){
            specialAttackButton.interactable = false;
        }
        moveButton.interactable = true;
        attackButton.interactable = true;
        //FindFirstObjectByType<AudioManager>().Play("ClickSound");
        FindFirstObjectByType<AudioManager>().Play("PlayerStartSound");
        ResetAttacked();
    }

    private void MoveCamera()
    {
        
            Vector3 playerPosition = new Vector3(players[playerIndex].transform.position.x,players[playerIndex].transform.position.y, -10);
            Vector3 bossPosition = new Vector3(3, 3, -10);
            //Vector3 offset = new Vector3(offsetValue, 0, 0);

            //float width = canvasUI.GetComponent<RectTransform>().rect.width;

            //left side
            if (playerPosition.x < bossPosition.x)
            {
                Camera.main.transform.position = Vector3.Lerp(Camera.main.transform.position, (playerPosition + 2 * bossPosition) / 3.0f, 5f * Time.deltaTime);

                //actionBarGroup.transform.position = new Vector3(canvasUI.transform.position.x - (width), actionBarGroup.transform.position.y, actionBarGroup.transform.position.z);
            }
            //right side
            else
            {
                Camera.main.transform.position = Vector3.Lerp(Camera.main.transform.position, (playerPosition + 2 * bossPosition) / 3.0f, 5f * Time.deltaTime);

                //actionBarGroup.transform.position = new Vector3(canvasUI.transform.position.x + (width), actionBarGroup.transform.position.y, actionBarGroup.transform.position.z);
        }

        //Camera.main.transform.position = new Vector3(4.75f, 2.94f, -10);
    }

    /// <summary>
    /// used in a for loop of checking players' squares for rows and/or columns
    /// first used in SpecialAttackTank
    /// </summary>
    /// <param name="playerCheckProp">what the value starts at for the checked player</param>
    /// <param name="rangeBegin">where the range starts for checking against the player</param>
    /// <param name="rangeEnd">where it is ends to check the player against</param>
    /// <returns>return true if the player is in the range; returns false if the player is not in the range at all</returns>
    private bool CheckSquareBetween(int playerCheckProp, int rangeBegin, int rangeEnd)
    {
        if (playerCheckProp >= rangeBegin && playerCheckProp <= rangeEnd)
        {
            Debug.Log("checkProp, rangeBegin, rangeEnd");
            Debug.Log(playerCheckProp);
            Debug.Log(rangeBegin);
            Debug.Log(rangeEnd);

            return true;
        }
        return false;
    }
    public bool CheckIfOccupied(int aRow, int aCol)
    {
        PlayerScript player;
        //check player occupying a square
        for (int i = 0; i < 4; i++)
        {
            if (i == 2)
            {
                continue;
            }

            player = players[i].GetComponent<PlayerScript>();
            if (player.row == aRow && player.column == aCol)
            {
                return true;
            }
        }

        for (int i = 0; i < boss.columns.Length; i++)
        {
            for (int j = 0; j < boss.rows.Length; j++)
            {
                if (boss.rows[j] == aRow && boss.columns[i] == aCol)
                {
                    return true;
                }
            }
                
        }

        return false;
    }

    public void CheckDeath(int playerHitIndex){
        if(playerHitIndex == 4){
            if(boss.hp <= 0){
                Debug.Log($"Player {playerIndex} killed the Boss for 10 points");
                gameManager.AddPoints(10, playerIndex);
                return;
            }
        }
        if(playerHitIndex != 4){
            if(players[playerHitIndex].GetComponent<PlayerScript>().health <= 0){
                Debug.Log($"Player {playerIndex} killed Player {playerHitIndex} for 5 points");
                gameManager.AddPoints(5, playerIndex);
            }
        }
    }

    /// <summary>
    /// damage log uses array, bool for hit players, and an integer for how many squares of the boss the attack hit.
    /// Each check for hit adds to the array which player number was hit
    /// hit players becomes true with hitting any number of players
    /// the boss number is how many squares (up to two) the boss was hit on
    /// everything is reset after the text is added
    /// </summary>
    /// <param name="damage">the damage that each player/boss takes</param>
    public void SetDamageLogText(int damage)
    {
        damageLog.text = "Player " + (playerIndex + 1) + " attacked";
        for (int i = 0; i < 4; i++)
        {
            if (opponentsHit[i] == i.ToString())
            {
                damageLog.text += " Player " + (i + 1) + " ";
                opponentsHit[i] = "";
            }
            if (i == 3 && hitPlayers == true)
            {
                damageLog.text += "for " + damage + " damage.";
            }
        }
        
        if (hitBoss > 0)
        {
            if (playerIndex != 3)
            {
                damageLog.text += " The Boss takes " + (hitBoss * damage) + " damage.";
            }
            else
            {
                damageLog.text += " The Boss heals for " + (hitBoss) + ".";
            }

            hitBoss = 0;
        }
    }
}
