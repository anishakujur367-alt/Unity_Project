using UnityEngine;

public class Catcher : MonoBehaviour
{
    public float speed = 10f;
    public float limit = 8f;

    public GameManager gameManager;

    void Update()
    {
        float input = Input.GetAxisRaw("Horizontal");

        transform.Translate(speed * input * Vector3.right * Time.deltaTime);

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, -limit, limit);
        transform.position = pos;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Coin"))
        {
            gameManager.AddScore();
            Destroy(other.gameObject);
        }

        if (other.CompareTag("Bomb"))
        {
            gameManager.LoseLife();
            Destroy(other.gameObject);
        }
    }
}