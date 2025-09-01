using UnityEngine;
using UnityEngine.EventSystems;

public class Player : MonoBehaviour
{
    public float speed = 5f;
    public GameObject LoseGame;
    void Start()
    {
        LoseGame.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        Move();
    }
    void Move()
    {
        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");

        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = (mouseWorldPos - transform.position).normalized;

        transform.Translate(new Vector2(x, y) * speed * Time.deltaTime);
        transform.Translate( direction * speed * Time.deltaTime );
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Eggs"))
        {
            LoseGame.SetActive(true);
            Time.timeScale = 0;
        }
        if(collision.gameObject.CompareTag("LegChicken"))
        {
            Destroy(collision.gameObject);
        }

    }
}
