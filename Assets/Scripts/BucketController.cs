using UnityEngine;

public class BucketController : MonoBehaviour
{
    public float speed = 10f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        MoveBucket();
        LimitMovement();
    }

    private void MoveBucket()
    {
        if (!GameManager.Instance.IsGameActive)
            return;
        
        var isPressingLeft = Input.GetKey(KeyCode.LeftArrow);
        var isPressingRight = Input.GetKey(KeyCode.RightArrow);
        
        if(isPressingLeft == isPressingRight) return;
        
        float horizontalMovement = (speed * Time.deltaTime);
        if(isPressingRight) horizontalMovement *= -1;
        transform.position += new Vector3(horizontalMovement, 0, 0);
    }
    
    private void LimitMovement()
    {
        var movementLimit = GameManager.Instance.gameWidth / 2f;
        if (transform.position.x < -movementLimit)
            transform.position = new Vector3(-movementLimit, transform.position.y, transform.position.z);
        else if (transform.position.x > movementLimit)
            transform.position = new Vector3(movementLimit, transform.position.y, transform.position.z);
    }
}
