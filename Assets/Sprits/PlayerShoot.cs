using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    public float speed = 5f;
    public GameObject bulletLV1;
    public static int SavedLV = 1;
    public int CurrentLV =1;
    void Start()
    {
        CurrentLV = SavedLV;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space)) {
            switch (CurrentLV)
            {
                case 1: BulletLV1();
                    break;
                case 2:BulletLV2();
                    break;
                case 3:BulletLV3();
                    break;
                case 4 :BulletLV4();
                    break;
                case 5:BulletLV5(); 
                    break;
                case 6:BulletLV6();
                    break;
                case 7:BulletLV7();
                    break;
                default:
                    break;
            }
        }
    }

    void BulletLV1()
    {
        var bullet = Instantiate(bulletLV1, transform.position, Quaternion.identity);
        bullet.GetComponent<Rigidbody2D>().linearVelocity = Vector2.up * speed;
        Destroy(bullet,3f);
    }
    void BulletLV2()
    {
        SingleStraightBullet(-0.125f, 0);
        SingleStraightBullet(0.125f, 0);
    }
    void BulletLV3()
    {
        SingleStraightBullet(-0.125f, 0);
        SingleStraightBullet(0.125f, 0);
        SingleStraightBullet(0, 0.125f);
    }
    void BulletLV4()
    {
        float[] lv4 = { -10f,-4f,4f,10f };
        foreach (var item in lv4)
            SingleEulerBullet(0, 0, item);

    }
    void BulletLV5()
    {
        float[] lv4 = { -15f,-7f,0f,7f,15f };
        foreach (var item in lv4)
            SingleEulerBullet(0, 0, item);

    }
    void BulletLV6()
    {
        SingleStraightBullet(-0.125f, 0);
        SingleStraightBullet(0.125f, 0);
        float[] lv4 = { -15f,-7f,7f,15f };
        foreach (var item in lv4)
            SingleEulerBullet(0, 0, item);

    }
    void BulletLV7()
    {
        SingleEulerBullet(-0.125f, 0, -7.5f);
        SingleEulerBullet(0.125f, 0, -7.5f);
        SingleEulerBullet(-0.125f, 0, 7.5f);
        SingleEulerBullet(0.125f, 0, 7.5f);

        float[] lv4 = { -15f,0f,15f };
        foreach (var item in lv4)
            SingleEulerBullet(0, 0, item);

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Present"))
        {if (CurrentLV < 7)
            {
                CurrentLV++;
                SavedLV = CurrentLV;
            }
            Destroy(collision.gameObject);
        }
    }
    void SingleStraightBullet(float xx,float yy)
    {
        Vector2 offset = new Vector2(xx, yy);
        var bullet = Instantiate(bulletLV1, (Vector2)transform.position + offset, Quaternion.identity);
        bullet.GetComponent<Rigidbody2D>().linearVelocity = Vector2.up * speed;
        Destroy(bullet, 3f);
    }

    void SingleEulerBullet(float xx,float yy,float zz)
    {
        Vector2 offset = new Vector2(xx, yy);
        
        var bullet = Instantiate(bulletLV1, (Vector2)transform.position + offset, Quaternion.Euler(0,0,zz));
        bullet.GetComponent<Rigidbody2D>().linearVelocity = Quaternion.Euler(0, 0, zz) * Vector2.up * speed;
        Destroy(bullet, 3f);
    }
}
