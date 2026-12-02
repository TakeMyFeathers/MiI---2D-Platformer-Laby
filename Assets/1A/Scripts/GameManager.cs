// Autor: Marcin Brzozowski
using UnityEngine;

public enum GameState
{
    [InspectorName("Gameplay")] GAME,
    [InspectorName("Gameplay")]PAUSE_MENU,
    [InspectorName("Gameplay")]LEVEL_COMPLETED
}

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public GameState currentGameState = GameState.PAUSE_MENU;

    private int score = 0;

    void setGameState(GameState newGameState)
    {
        currentGameState = newGameState;
    }

    public void PauseMenu()
    {
      setGameState(GameState.PAUSE_MENU);  
    }
    public void InGame()
    {
      setGameState(GameState.GAME);  
    }
    public void LevelCompleted()
    {
      setGameState(GameState.LEVEL_COMPLETED);  
    }
    public void GameOver()
    {
      setGameState(GameState.LEVEL_COMPLETED);  
    }

    public void addPoints(int points)
    {
        score+=points;
        Debug.LogFormat("Current score: {0}", score);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if(instance==null) instance=this;
        else Debug.LogError("Duplicated Game Manager", gameObject);
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.Escape))
        {
            if (currentGameState==GameState.GAME)PauseMenu();
            else InGame();
        }    
    }
}
