using System.Collections;
using UnityEngine;

public class ChickenEgg : MonoBehaviour
{
    public GameObject bulletpre;
    public float speed = 2f;
    public float minDelay = 2f;
    public float maxDelay = 5f;

    void Start()
    {
        StartCoroutine(SpawnEgg());
    }

    IEnumerator SpawnEgg()
    {
        while (true)
        {
            float waitTime = Random.Range(minDelay, maxDelay);
            yield return new WaitForSeconds(waitTime);

            GameObject bullet = Instantiate(bulletpre, transform.position, Quaternion.identity);
            Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.down * speed;
            }
        }
    }
}
