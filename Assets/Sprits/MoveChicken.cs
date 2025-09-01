using System.Drawing;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MoveChicken : MonoBehaviour
{
    public Transform movePoint;
    public float speed = 2f;

    private ChickenEgg chickenEgg;
    

    void Start()
    {
        chickenEgg = GetComponent<ChickenEgg>();
    }

    // Update is called once per frame
    void Update()
    {
        if (gameObject.transform.position != movePoint.position)
        {
            gameObject.transform.position = Vector3.MoveTowards(transform.position, movePoint.position, speed * Time.deltaTime);
        }
       
        if (Time.time >= 30)
        {
            Destroy(gameObject);
        }
       
    }
}
