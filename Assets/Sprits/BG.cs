using UnityEngine;

public class BG : MonoBehaviour
{

    private SpriteRenderer sr;
    private float Chieudai;
    public int speed = 2;
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        Chieudai = sr.bounds.size.y;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.down * speed * Time.deltaTime;
        if (transform.position.y < -Chieudai )
        {
            transform.position = new Vector3(transform.position.x, transform.position.y + 2 * Chieudai, transform.position.z);
        }
    }
}
