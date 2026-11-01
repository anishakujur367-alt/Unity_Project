using UnityEngine;

public class Catcher : MonoBehaviour
{
    public float speed = 10f;
    public float limit = 8f;

    public GameManager gameManager;

    void Update()
    {
        float input = Input.GetAxisRaw("Horizontal");

        transform.Translate(
            speed * input * Vector3.right * Time.deltaTime
        );

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, -limit, limit);
        transform.position = pos;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Something touched the catcher!");

        if (other.CompareTag("Coin"))
        {
            Debug.Log("COIN DETECTED!");

            if (gameManager != null)
            {
                gameManager.AddScore();
            }
            else
            {
                Debug.LogError("GameManager is not assigned!");
            }

            Destroy(other.gameObject);
        }
    }
}