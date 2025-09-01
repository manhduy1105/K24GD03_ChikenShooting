using UnityEngine;

public class ChickenLeg : MonoBehaviour
{
    public float speed = 5f;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("LimitDown"))
        {
            gameObject.GetComponent<Rigidbody2D>().linearVelocity = Quaternion.Euler(0, 0, Random.Range(-30, 30)) * Vector2.up * speed;
            speed--;
            Destroy(gameObject,1.5f);
        }
    }
}
