using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance{ get; private set; }
    
    public float gameWidth = 10f;
    
    [HideInInspector]
    public int Score{get; private set; } = 0;
    
    [HideInInspector]
    public int ChangesRemaining {get; private set; } = 5;
    
    [HideInInspector] 
    public bool IsGameActive{get; private set; } = true;
    
    [HideInInspector]
    public string BallTag{get; private set; } = "Ball";
    
    [HideInInspector]
    public string BucketTag{get; private set; } = "Bucket";

    void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(this);
        else 
            Instance = this;
    }

    public void AddScore()
    {
        Score++;
        Debug.Log("Score: " + Score);
    }

    public void RemoveChance()
    {
        ChangesRemaining--;
        Debug.Log("Chances Remaining: " + ChangesRemaining);
    }

    public void StopGame()
    {
        IsGameActive = false;
        DestroyAllBalls();
        ResetBucketPosition();
        Debug.Log("GAME OVER!!!");
    }

    private void DestroyAllBalls()
    {
        var balls = GameObject.FindGameObjectsWithTag(BallTag);
        foreach (var ball in balls)
            Destroy(ball);
    }
    
    private void ResetBucketPosition()
    {
        var buckets = GameObject.FindGameObjectsWithTag(BucketTag);
        foreach (var bucket in buckets)
            bucket.transform.position = new Vector3(0f, -1.5f, 1.18f);
    }
}
