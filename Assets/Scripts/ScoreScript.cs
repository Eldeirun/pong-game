using UnityEngine;
using UnityEngine.SceneManagement;
public class ScoreScript : MonoBehaviour
{
    public int playerScore;
    public int opponentScore;
    public int matchScore = 3;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerScore = 0;
        opponentScore = 0;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void playerScored()
    {
        playerScore++;
        if (playerScore == matchScore)
        {
            playerScore = 0;
            opponentScore = 0;
        }
    }
    public void opponentScored()
    {
        opponentScore++;

        if (playerScore == matchScore)
        {
            playerScore = 0;
            opponentScore = 0;
        }
    }

    void nextRound()
    {
        GameObject playerPaddle = GameObject.find("Player Paddle");
        GameObject opponentPaddle = GameObject.find("Opponent Paddle");
        
    }
}
