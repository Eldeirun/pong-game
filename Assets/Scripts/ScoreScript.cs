using UnityEngine;

public class ScoreScript : MonoBehaviour
{
    public int playerScore;
    public int opponentScore;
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
    }
    public void opponentScored()
    {
        opponentScore++;
    }
}
