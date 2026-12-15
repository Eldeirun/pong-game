using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using Unity.Mathematics;
public class ScoreScript : MonoBehaviour
{
    public int playerScore;
    public int opponentScore;
    public int matchScore = 3;
    [SerializeField] private TextMeshProUGUI playertext;
    [SerializeField] private TextMeshProUGUI opponenttext;
    GameObject playerPaddle;
    GameObject opponentPaddle;
    GameObject ball;
    private Vector2 playerPaddleLoc;
    private Vector2 opponentPaddleLoc;
    private BallScript bs;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        playerPaddle = GameObject.Find("Player Paddle");
        opponentPaddle = GameObject.Find("Opponent Paddle");
        ball = GameObject.Find("Ball");

        playerPaddleLoc = playerPaddle.transform.position;
        opponentPaddleLoc = opponentPaddle.transform.position;

        playerScore = 0;
        opponentScore = 0;

        bs = ball.GetComponent<BallScript>();

        SetScoreText();

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void playerScored()
    {
        playerScore++;
        SetScoreText();
        if (playerScore == matchScore)
        {
            playerScore = 0;
            opponentScore = 0;
        }
        else
        {
            nextRound();
        }
    }
    public void opponentScored()
    {
        opponentScore++;
        SetScoreText();
        if (opponentScore == matchScore)
        {
            playerScore = 0;
            opponentScore = 0;
        }
        else
        {
            nextRound();
        }
    }

    void nextRound()
    {
        playerPaddle.transform.position = playerPaddleLoc;
        opponentPaddle.transform.position = opponentPaddleLoc;
        bs.transform.position = Vector2.up * 0;

        bs.ballAngleDegree = UnityEngine.Random.Range(0.0f, 359.99f);
        bs.ballAngleRadians = bs.ballAngleDegree * math.PI / 180.0f;

        bs.movement = bs.ballSpeed * (Vector2.up * math.sin(bs.ballAngleRadians) + Vector2.right * math.cos(bs.ballAngleRadians));
        bs.rb.linearVelocity = bs.movement;
        
    }

    void SetScoreText()
    {
        opponenttext.text = opponentScore.ToString();
        playertext.text = playerScore.ToString();
    }
}
