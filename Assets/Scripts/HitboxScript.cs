using UnityEngine;

public class HitboxScript : MonoBehaviour
{
    [SerializeField] private bool isHitboxOfPlayer;
    [SerializeField] private ScoreScript scorescript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag.Equals("Ball"))
        {
            if(isHitboxOfPlayer) scorescript.opponentScored();
            else scorescript.playerScored();
        }
    }
}
