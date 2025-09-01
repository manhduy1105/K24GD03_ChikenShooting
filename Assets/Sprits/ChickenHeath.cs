using UnityEngine;

public class ChickenHeath : MonoBehaviour
{
    [SerializeField] private int Heath = 5;
    public GameObject UPLV;
    public GameObject drop;
    public float speedUPLV =2f;
    public float ChikenLegSpeed =2f;
    void Start()
    {
        Heath = 5;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Bullet"))
        {
            Heath--;
            Destroy(collision.gameObject);
            if (Heath == 0)
            {
                Destroy(gameObject);
                int TyLe = Random.Range(1, 10);
                if (TyLe == 4)
                {
                    var uplv = Instantiate(UPLV, transform.position, Quaternion.identity);
                    uplv.GetComponent<Rigidbody2D>().linearVelocity = Vector2.down * speedUPLV;
                }

                var DROP = Instantiate(drop, transform.position, Quaternion.Euler(0, 0, Random.Range(-30, 30)));
                DROP.GetComponent<Rigidbody2D>().linearVelocity = Quaternion.Euler(0, 0, Random.Range(-30, 30))*Vector2.down * ChikenLegSpeed;
            }
        }
    }
}
