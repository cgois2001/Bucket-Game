using UnityEngine;

public class GameOver : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        if (!GameManager.Instance.IsGameActive)
            return;
        
        if (collision.gameObject.CompareTag(GameManager.Instance.BallTag))
        {
            Destroy(collision.gameObject);
            GameManager.Instance.RemoveChance();
            
            if (GameManager.Instance.ChangesRemaining == 0)
            {
                GameManager.Instance.StopGame();
            }
        }
    }
}
