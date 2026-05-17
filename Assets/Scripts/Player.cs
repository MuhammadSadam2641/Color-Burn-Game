using TMPro;
using Unity.Mathematics;
using UnityEngine;

public class Player : MonoBehaviour
{
    public int speed = 5;
     public int score = 0;
    public int lives = 3;
    public TextMeshProUGUI textscore;
    public TextMeshProUGUI livestext;

    public GameObject bulletprefab;
    public GameObject firepos;

   
    void Start()
    {
        transform.position = new Vector3(0, 0, 0);
    }

    void Update()
    {
        shoot();
        textscore.text = "your Score is: " + score;
        livestext.text = "lives is :" + lives;
        if (Input.GetKey(KeyCode.W) && transform.position.y <= 5.66f)
        {
            transform.Translate(Vector3.up * speed * Time.deltaTime);
        }
        else if (Input.GetKey(KeyCode.S) && transform.position.y >= -3.6f)
        {
            transform.Translate(Vector3.down * speed * Time.deltaTime);
        }
        else if (Input.GetKey(KeyCode.A) && transform.position.x >= -9.4f)
        {
            transform.Translate(Vector3.left * speed * Time.deltaTime);
        }
        else if (Input.GetKey(KeyCode.D) && transform.position.x <= 9.4f)
        {
            transform.Translate(Vector3.right * speed * Time.deltaTime);
        }

    }
    void shoot()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(bulletprefab, firepos.transform.position, quaternion.identity);
        }

    }
}
