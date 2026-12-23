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
    [Header ("Turn System")]

    [SerializeField]
    public GameObject[] players = new GameObject[4];

    public int playerCount;
    int playersAlive;
    public int playerIndex = 0;

    // to make it easier to pass to the next script
    public PlayerScript currentPlayerScript;

    [Header("UI Elements")]
    [SerializeField]
    public Slider[] healthBars = new Slider[4];

    [SerializeField]
    Button moveButton;

    [SerializeField]
    Button attackButton;

    [SerializeField]
    Button specialAttackButton;
    
    [SerializeField]
    public BossScript boss;

    [SerializeField]
    GameObject actionBarGroup;

    [SerializeField]
    Canvas canvasUI;

    

    // this is an instance so we dont need once i fix the calls to it
    [SerializeField]
    GameManager gameManager;

    [SerializeField]
    internal int maxMove;

    //Animation variables
    public Animator currentAnimator;

    [Header("Damage Log")]

    [SerializeField]
    internal TMP_Text damageLog;

    private string[] opponentsHit = new string[4];
    private int hitBoss = 0;
    private bool hitPlayers = false;

    [Header("Camera")]
    // changing how the camera moves
    public bool moveCamera = false;

    /// <summary>
    /// Setup for all of the players, animators, and the camera
    /// </summary>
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

    /// <summary>
    /// Only checks for actions to be taken by the player
    /// Once an action has been taken, then it will start having calls every frame
    /// 
    /// Calls 3 different methods from PlayerScript (will be changed eventually)
    /// Move/Basic Attack/Special Attack x3
    /// Implementes all of the checks below (get ready to read all those hehe)
    /// </summary>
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

        // Attack Function-------------------------------------------------------------
        // all done in PlayerScript but called here for the current Player
        // the basic attack button was pressed and now waiting for how the player will attack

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

        // Special Attack Function-----------------------------------------------------
        // all done in PlayerScript but called here for the current Player
        // the special attack button was pressed and now waiting for how the player will attack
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
                        //Debug.Log("specialAttack clicked");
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

    /// <summary>
    /// Keeps the Camera at the current player
    /// </summary>
    public void LateUpdate()
    {
        if (!(Mouse.current.rightButton.isPressed))
        {
            MoveCamera();
        }
    }

    
    /// <summary>
    /// Resets the hasBeenAttacked variable for all players
    /// Called in the ClickPass method
    /// (Why is it up here and why is it a whole method? Its three lines of code made into five)
    /// </summary>
    internal void ResetAttacked(){
        foreach(GameObject player in players){
            player.GetComponent<PlayerScript>().hasBeenAttacked = false;
        }
    }

    #region OnClick functions for Move/Attack/Etc
    
    /// <summary>
    /// When the Move button in the action bar is pressed, start setting up for the player to hit another player/boss
    /// currentPlayer.isTargeting = True means the player is currently trying to move to another square
    /// </summary>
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
        FindFirstObjectByType<AudioManager>().Play("ClickSound");
    }

    /// <summary>
    /// Called when the Basic attack button has been selected
    /// If the player hasn't attacked already, then this will set up for the current player using a basic attack
    /// </summary>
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
        FindFirstObjectByType<AudioManager>().Play("ClickSound");
    }

    /// <summary>
    /// Called when the Special attack button has been selected
    /// If the player hasn't attacked already, then this will set up for the current player using a special attack
    /// Each player has a different special but it will be called correctly based on the Update method checks for special attacks
    /// </summary>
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
        FindFirstObjectByType<AudioManager>().Play("ClickSound");
    }
    #endregion

    /// <summary>
    /// Checks if any player/boss is within the clicked square (row, column)
    ///  Clicked square has to be within the 8 surrounding squares to the current player
    /// Uses CheckAdjacent Square
    /// Used by Basic attacks in PlayerScript
    /// </summary>
    /// <param name="row">the row of the square clicked on</param>
    /// <param name="column">the column of the square clicked on</param>
    /// <param name="damage"> the damage dealt to the final target</param>
    /// <param name="isBoss"> True: it is checking the four squares of the boss</param>
    /// <returns>True: hits a player/boss and takes the action away
    ///          False: doesn't hit player/boss and doesn't take the attack actions away</returns>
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

    /// <summary>
    /// Checks if the two squares aSquare(aRow,aCol) and bSquare(bRow, bCol) 
    /// are touching in any direction (including diagonally)
    /// Used for CheckAdjacentPlayer and CheckSquare
    /// </summary>
    /// <param name="aRow">Square A's row</param>
    /// <param name="aCol">Square A's column</param>
    /// <param name="bRow">Square B's row</param>
    /// <param name="bCol">Square B's column</param>
    /// <returns>True: they are adjacent
    ///          False: they are not adjacent</returns>
    public bool CheckAdjacentMath(int aRow, int aCol, int bRow, int bCol){
        if(Mathf.Abs(aRow - bRow) <= 1){
            if(Mathf.Abs(aCol - bCol) <= 1){
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// Checks if the two squares aSquare(aRow,aCol) and bSquare(bRow, bCol) 
    /// are adjacent Up/Down/LeftRight from each other
    /// Used for the mage attack
    /// </summary>
    /// <param name="aRow">Square A's row</param>
    /// <param name="aCol">Square A's column</param>
    /// <param name="bRow">Square B's row</param>
    /// <param name="bCol">Square B's column</param>
    /// <returns>True: they are adjacent
    ///          False: they are not adjacent Up/Down/L/R</returns>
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

    /// <summary>
    /// Called in the boss script to check for the players being in the bosses Cross Cttack
    /// (I want to update this method, cause theres a better way to write this; not high prio though)
    /// </summary>
    /// <param name="num">the row or column to check for; 
    /// should be 4 or 5 because the boss is always in the middle of the board</param>
    /// <param name="row">Does it need to check each player's row or column. True: row False: column</param>
    /// <param name="damage"> how much damage the attack deals to each player that it hits </param>
    /// <returns> True: hits player(s)
    ///           False: doesn't hit any players </returns>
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

    /// <summary>
    /// Fencer Strike - Someone can come up with a better name
    /// Called from the PlayerScript on the Duelist's turn for Special Attacking
    /// The attack hits cardinally up to 3 blocks away fro the player
    /// Hits all three squares for equal damage
    /// Could be updated/buff to compare withthe other specials
    /// </summary>
    /// <param name="sRow">The row to check</param>
    /// <param name="sCol">The column to check</param>
    /// <param name="damage">the damage dealt to players/boss in the range</param>
    /// <returns> True: if hits a player/boss then the attack hits; takes the action and puts on cooldown
    ///           False: The attack doesn't hit, so dont cancel the action and cooldown is not set </returns>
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

    /// <summary>
    /// Lightning Cross Attack
    /// Called from the PlayerScript on the Mage's turn for Special Attacking
    /// Red highlighted cross on the board where the lighning attack hits --> red cross made within PlayerScript highlight mage method
    /// Checks for the center an the cardinally adjacent squares to the square clicked on
    /// </summary>
    /// <param name="sRow"> Clicked square's row, which is the middle of the cross </param>
    /// <param name="sCol"> Clicked square's column, which is the middle of the cross </param>
    /// <param name="distanceAllowed"> the range of the attack, currently 2 but subject to change </param>
    /// <param name="damage"> the damage dealt to any players/boss in the cross </param>
    /// <returns></returns>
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

    /// <summary>
    /// Charge Attack
    /// Called from the PlayerScript on the Tanks's turn for Special Attacking
    /// Moves the Tank forward in the Cardinal directions (up to 5 squares currently; subject to change)
    /// Any players/boss in the distance moved to are damaged
    /// If the range is ended on a wall, the Tank player will take the damage as well
    /// Uses the CheckSquareBetween method to find the players in the distance travelled
    /// </summary>
    /// <param name="sRow">Row to check up to from current row</param>
    /// <param name="sCol">Column to check up to from current column</param>
    /// <param name="distanceAllowed">The range that the player is allowed to move to. current 5 but subject to change </param>
    /// <param name="damage"> the damage that is dealt to the players in the occupied squares</param>
    /// <returns> True: The clicked square is allowed
    ///           False: The clicked square is not in the correct direction or outside the distanceAlllowed </returns>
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

    /// <summary>
    /// Life Steal Attack
    /// Called from the PlayerScript on the Healer's turn for Special Attacking
    /// Deals damage to all other players (eventually in a range possibly) and heals the boss and itself for double damage
    /// </summary>
    /// <param name="damage">Damage dealth/Double for the heal to itself and boss. Currently 1 damage </param>
    public void CheckSpecialAttackHeal(int damage){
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

    /// <summary>
    /// 3 different sections in this method
    /// probably should make 2 overload methods eventually --> Needs to be formated better even without overloads
    /// checks if the current square can be clicked on for Moving/Basic Attacking/Special Attacking
    /// </summary>
    /// <param name="row">row to check </param>
    /// <param name="column">column to check </param>
    /// <param name="moving">is the player moving or attacking; changes which sectio the method goes to --> fixed with overloads </param>
    /// <returns></returns>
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

    /// <summary>
    /// Set the health bars to what each players are supposedto be at
    /// Should be called after every player attack, passing the turn, and boss attack
    /// </summary>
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

    /// <summary>
    /// Calls multiple methods that need to resolve when the Pass Button is pressed
    /// Finalizes all moves, attacks, health bars, players dying, and points gaining.
    /// Resets any variables that need to be changed
    /// </summary>
    public void OnClickPass()
    {
        // have players taken damage, died, or healed?
        UpdateHealthBars();
        healthBars[playerIndex].handleRect.GetComponent<Image>().color = Color.grey;

        // change the animation to the End Animation for the current player
        currentAnimator.SetBool("Idle", false);

        // if its the final player's turn, then the boss should attack
        // it still works if a player is dead cause ClickPass will call itself later if the next/final player is dead
        if (playerIndex == 3)
        { //change to total Players instead of 4
            if(boss.adjacentAttack){
            boss.BossAttack();
            }
            else if(!boss.adjacentAttack){
            boss.BossAttack2();
            }
            
            playerIndex = 0;


            // tick down the special attack cooldowns by 1
            for(int i = 0; i < playerCount; i++){
                if(players[i].GetComponent<PlayerScript>().specialCooldown > 0){
                    players[i].GetComponent<PlayerScript>().specialCooldown--;
                }
            }
        }
        else
        {
            // if its not the final player, go to the next without the Boss attacking
            playerIndex += 1;
        }


        /////////////////////////////////////////////////////
        // This section is starting up the next players turn!
        /////////////////////////////////////////////////////


        // get all the next players objects and variables --> could be changed when we start implementing indiv player scripts for the different classes
        currentAnimator = players[playerIndex].GetComponent<Animator>();
        currentAnimator.SetBool("Idle", true);

        if (players[playerIndex].GetComponent<PlayerScript>().health <= 0)
        {

            Vector3 moveBehind = new Vector3(players[playerIndex].transform.position.x, players[playerIndex].transform.position.y, 5);
            players[playerIndex].transform.position = moveBehind;
            
            //make them never hit again by anything
            players[playerIndex].GetComponent<PlayerScript>().row = -2;
            players[playerIndex].GetComponent<PlayerScript>().column = -2;

            // current player is dead, so pas the turn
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


        // set the action bar to whats needed
        if(currentPlayerScript.specialCooldown == 0){
            specialAttackButton.interactable = true;
        }
        else if(currentPlayerScript.specialCooldown != 0){
            specialAttackButton.interactable = false;
        }

        // reset the rest of the action bar
        moveButton.interactable = true;
        attackButton.interactable = true;
        //FindFirstObjectByType<AudioManager>().Play("ClickSound");
        FindFirstObjectByType<AudioManager>().Play("PlayerStartSound");
        ResetAttacked();
    }

    /// <summary>
    /// Move the camera position to the current player with an offset towards the Boss position
    /// </summary>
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
            return true;
        }
        return false;
    }
    
    /// <summary>
    /// Checks if the range of squares is occupied by any players or the boss
    /// Used only by the Tank Special Charge Attack
    /// </summary>
    /// <param name="aRow">the row that the charge is on</param>
    /// <param name="aCol">the column the charge is one</param>
    /// <returns></returns>
    public bool CheckIfOccupied(int aRow, int aCol)
    {
        PlayerScript player;
        //check player occupying a square
        for (int i = 0; i < 4; i++)
        {
            // skip the tank player; dont hit itself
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

    /// <summary>
    /// Gives points to the Current Player when another Player or Boss dies
    /// </summary>
    /// <param name="playerHitIndex"> Which player died. Players = 0-3 and Boss = 4 </param>
    public void CheckDeath(int playerHitIndex){
        if(playerHitIndex == 4){
            if(boss.hp <= 0){
                //Debug.Log($"Player {playerIndex} killed the Boss for 10 points");
                gameManager.AddPoints(10, playerIndex);
                return;
            }
        }
        if(playerHitIndex != 4){
            if(players[playerHitIndex].GetComponent<PlayerScript>().health <= 0){
                //Debug.Log($"Player {playerIndex} killed Player {playerHitIndex} for 5 points");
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
