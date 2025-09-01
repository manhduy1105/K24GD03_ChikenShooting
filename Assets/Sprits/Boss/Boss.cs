using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem.XR;
using UnityEngine.UI;

public class Boss : MonoBehaviour
{
    public Transform[] MovePoints;
    private int currentIndex = 0;

    public float speed;
    public float knifespeed;
    public GameObject knife;
    public Transform PlayerTranform;
    public Slider BossHeath;
    private float moveCooldown = 5f;
    private float lastTime;
    public GameObject HeathBar;
    public GameObject Egg;

    void Start()
    {
        gameObject.SetActive(true);
        HeathBar.SetActive(true);
        lastTime = Time.time;
        StartCoroutine(MoveToPoint(MovePoints[currentIndex]));
        StartCoroutine(SpawmEgg());
        BossHeath.value = 1f;
    }

    void Update()
    {
        if (Time.time - lastTime >= moveCooldown && transform.position == MovePoints[currentIndex].position)
        {
            currentIndex = (currentIndex + 1) % MovePoints.Length;
            StartCoroutine(MoveToPoint(MovePoints[currentIndex]));
            
        }

    }

    IEnumerator MoveToPoint(Transform target)
    {
        while (Vector3.Distance(transform.position, target.position) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
            yield return null;
        }
        transform.position = target.position;
        KnifeMove();
        lastTime = Time.time;
    }

    void KnifeMove()
    {
        var Knife = Instantiate(knife, transform.position, Quaternion.identity);
        Vector2 playerDirection = (PlayerTranform.position - transform.position).normalized;
        StartCoroutine(MoveKnife(Knife, playerDirection));
    }

    IEnumerator MoveKnife(GameObject Knife, Vector2 direction)
    {
        float lifetime = 8f;
        float elapsed = 0f;
        while (elapsed < lifetime && Knife != null)
        {
            Knife.transform.position += (Vector3)(direction * knifespeed * Time.deltaTime);
            elapsed += Time.deltaTime;
            yield return null;
        }
        if (Knife != null) Destroy(Knife);
    }

    IEnumerator SpawmEgg()
    {
        while (true)
        {
            float waitTime = Random.Range(1, 3);
            yield return new WaitForSeconds(waitTime);

            
                var bullet = Instantiate(Egg, transform.position, Quaternion.identity);
                StartCoroutine(MoveEgg(bullet));
            
        }
    }

    IEnumerator MoveEgg(GameObject bullet)
    {
        float lifetime = 8f;
        float elapsed = 0f;
        while (elapsed < lifetime && bullet != null)
        {
            bullet.transform.position += Vector3.down * speed * Time.deltaTime;
            elapsed += Time.deltaTime;
            yield return null;
        }
        if (bullet != null) Destroy(bullet);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            BossHeath.value -= 0.02f;
            if(BossHeath.value <= 0f)
            {
                BossHeath.value = 0f;
                
                
                Time.timeScale = 0f;
            }
            Destroy(collision.gameObject);
        }
    }
}
