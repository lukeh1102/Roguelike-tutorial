using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance {get; private set;}
    public BoardManager boardManager;
    public PlayerController playerController;

    public TurnManager turnManager {get; private set;}

    public UIDocument UIDoc;

    private Label m_FoodLabel;
    private int m_FoodAmount = 25;
    private int m_CurrentLevel = 1;

    private VisualElement m_GameOverPanel;
    private Label m_GameOverMessage;

    private void Awake()
    {
        //If a gameManager already exist, destory this one
        if(Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        //Otherwise, store this one in Instance
        Instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        turnManager = new TurnManager();
        turnManager.OnTick += OnTurnHappen;//Adds the OnTurnHappen method to OnTick event wits invoked

        m_FoodLabel = UIDoc.rootVisualElement.Q<Label>("FoodLabel");
        

        m_GameOverPanel = UIDoc.rootVisualElement.Q<VisualElement>("GameOverPanel");
        m_GameOverMessage = m_GameOverPanel.Q<Label>("GameOverMessage");

        m_GameOverPanel.style.visibility = Visibility.Hidden;

        StartNewGame();

    }

    public void StartNewGame()
    {
        m_GameOverPanel.style.visibility = Visibility.Hidden;

        m_FoodAmount = 25;
        m_CurrentLevel = 1;
        m_FoodLabel.text = "Food : " + m_FoodAmount;

        boardManager.ClearBoard();
        boardManager.init();

        playerController.Spawn(boardManager, new Vector2Int(1,1));
        playerController.Init();

    }

    public void NewLevel()
    {
        boardManager.ClearBoard();

        boardManager.init();

        playerController.Spawn(boardManager, new Vector2Int(1,1));

        ++m_CurrentLevel;
    }

    void OnTurnHappen()
    {
        ChangeFood(-1);
    }

    public void ChangeFood(int changeAmount)
    {
        if (m_FoodAmount <= 0)
        {
            m_GameOverPanel.style.visibility = Visibility.Visible;
            m_GameOverMessage.text = "Game Over!\nYou traveled through " + m_CurrentLevel + " levels\nPress Enter to restart";

            playerController.GameOver();
        }
        m_FoodAmount += changeAmount;
        m_FoodLabel.text = "Food: " + m_FoodAmount;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
