using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    private BoardManager m_Board;
    private Animator m_Animator;

    private Vector2Int m_currentCell;
    private bool m_GameOver = false;
    


    public InputActionReference playerMove;

    public void Init()
    {
        m_GameOver = false;
    }

    public void Awake()
    {
        m_Animator = GetComponent<Animator>();
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerMove.action.Enable();
    }

    public void OnActionTriggered(InputAction.CallbackContext context) {
    int index = context.action.GetBindingIndexForControl(context.control);
    // Access binding data via the index
    var binding = context.action.bindings[index];
    }

    public void GameOver()
    {
        m_GameOver = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (m_GameOver)
        {
            if(Keyboard.current.enterKey.wasPressedThisFrame)
            {
                GameManager.Instance.StartNewGame();
            }
            return;
        }
        Vector2Int newCellTarget = m_currentCell;
        bool hasMoved = false;
        m_Animator.SetBool("Moving", false);

        if(Keyboard.current.wKey.wasPressedThisFrame)
        {
            newCellTarget.y += 1;
            hasMoved = true;
            m_Animator.SetBool("Moving", true);
        }
        else if(Keyboard.current.sKey.wasPressedThisFrame)
        {
            newCellTarget.y -= 1;
            hasMoved = true;
            m_Animator.SetBool("Moving", true);
        }
        else if (Keyboard.current.dKey.wasPressedThisFrame)
        {
            newCellTarget.x += 1;
            hasMoved = true;
            m_Animator.SetBool("Moving", true);
        }
        else if (Keyboard.current.aKey.wasPressedThisFrame)
        {
            newCellTarget.x -= 1;
            hasMoved = true;
            m_Animator.SetBool("Moving", true);
        }

        //This was my attempt of using the new input action system in Unity for movement but I wasn't able
        //to figure out how only move 1 tile with 1 button press so the player character was moving way to fast based on framerate
        //so instead I used the more simple code above just detecting keys

        //At least I couldnt get it to work with the premade Player/Move composite, I think if I map each action indivually it would work
        //but not be any better to the above code just instead with the new system

        // Vector2 move = playerMove.action.ReadValue<Vector2>();
        // // Debug.Log(move);
        // if(move.x > 0 && move.y > 0)
        // {
        //     newCellTarget.x +=1;
        //     newCellTarget.y +=1;
        //     hasMoved = true;
        // }
        // else if(move.x > 0 && move.y < 0)
        // {
        //     newCellTarget.x +=1;
        //     newCellTarget.y -=1;
        //     hasMoved = true;
        // }
        // else if(move.x < 0 && move.y < 0)
        // {
        //     newCellTarget.x -=1;
        //     newCellTarget.y -=1;
        //     hasMoved = true;
        // }
        // else if(move.x < 0 && move.y > 0)
        // {
        //     newCellTarget.x -=1;
        //     newCellTarget.y +=1;
        //     hasMoved = true;
        // }
        // else if(move.y > 0)
        // {
        //     newCellTarget.y += 1;
        //     hasMoved = true;
        // }
        // else if(move.y < 0)
        // {
        //     newCellTarget.y -= 1;
        //     hasMoved = true;
        // }
        // else if(move.x < 0)
        // {
        //     newCellTarget.x -= 1;
        //     hasMoved = true;
        // }
        // else if(move.x > 0)
        // {
        //     newCellTarget.x += 1;
        //     hasMoved = true;
        // }
        
        //If movement input is detected on this frame
        if(hasMoved)
        {
            //Get cell data of destination, takes <x,y> coordinate, returns cell object
            BoardManager.CellData cellData = m_Board.GetCellData(newCellTarget);

            //if the cell is not an empty tile and if the the tile is passable
            if (cellData != null && cellData.passable)
            {
                //Tick the game
                GameManager.Instance.turnManager.Tick();
                //If there is no object (e.g. food or wall)
                if (cellData.containedObject == null)
                {
                    //Then character can move to cell
                    MoveTo(newCellTarget);
                }

                //Else request object if player can enter
                //Parent class cellObject default returns True, allows player to enter the cell
                //Child class can either overide the method to return false (wallObject) or inherit default method and return true (foodObject)
                //This is better than setting the tile to be unpassable at its creation (like we do with the border)
                //Cause it allows us to make the cell passable when the object changes (like destroying a wall)
                else if (cellData.containedObject.PlayerWantsToEnter())
                {
                    MoveTo(newCellTarget);
                    
                    cellData.containedObject.PlayerEntered();
                }
            }

        }

    }
    public void Spawn(BoardManager boardManager, Vector2Int cell)
    {
        m_Board = boardManager;
        MoveTo(cell);
    }

    public void MoveTo(Vector2Int cell)
    {
        m_currentCell = cell;
        transform.position = m_Board.CellToWorld(m_currentCell);
    }

    public void Attack()
    {
        m_Animator.SetTrigger("Attack");
    }
}
