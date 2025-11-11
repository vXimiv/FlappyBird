using UnityEngine;

public class PipeMovement : MonoBehaviour
{
    private float speed;
    private float despawnX;

    public void Initialize(float moveSpeed, float despawnPosition)
    {
        speed = moveSpeed;
        despawnX = despawnPosition;
    }

    void Update()
    {
        // Move pipe to the left
        transform.position += Vector3.left * speed * Time.deltaTime;

        // Despawn when off screen
        if (transform.position.x < despawnX)
        {
            Destroy(gameObject);
        }
    }
}