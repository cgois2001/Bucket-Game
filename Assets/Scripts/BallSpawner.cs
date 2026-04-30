using System.Collections.Generic;
using UnityEngine;

public class BallSpawner : MonoBehaviour
{
    public Vector3 spawnPosition = new Vector3(0f, 4f, 0f);
    public List<GameObject> balls;
    public float interval = 1f;
    private float _cooldown = 0f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!GameManager.Instance.IsGameActive)
            return;
        
        _cooldown -= Time.deltaTime;
        if (_cooldown <= 0f)
        {
            _cooldown = interval;
            SpawnBall();
        }
    }

    private void SpawnBall()
    {
        var ball = balls[Random.Range(0, balls.Count)];
        var xOffset = Random.Range(-GameManager.Instance.gameWidth/2f, GameManager.Instance.gameWidth/2f);
        var position = spawnPosition + new Vector3(xOffset, 0f, 0f);
        Instantiate(ball, position, ball.transform.rotation);
    }
}
