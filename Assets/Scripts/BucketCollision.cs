using UnityEngine;

public class BucketCollision : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        if (!GameManager.Instance.IsGameActive)
            return;
        
        if (collision.gameObject.CompareTag(GameManager.Instance.BallTag))
        {
            GameManager.Instance.AddScore();
            Destroy(collision.gameObject);
        }
    }
}
