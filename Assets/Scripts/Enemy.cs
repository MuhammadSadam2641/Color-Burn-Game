using Unity.Jobs;
using UnityEditor.ShaderGraph;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int enemyspeed = 10;

    public Player player;
    public Color lives2;
    public Color lives1;
    public Color lives0;

    void Start()
    {
        player = GameObject.Find("Player").GetComponent<Player>();
    }
    void Update()
    {
        transform.Translate(Vector3.down * enemyspeed * Time.deltaTime);
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        // if (other.CompareTag("Player"))
        //if(other.tag == "Player")
        {
            //Destroy(other.gameObject);
            player.lives--;

            // A switch statement gives you the ability to execute different code blocks based 
            // on the value of a variable.”
            switch (player.lives)
            {
                case 0:
                    player.GetComponent<MeshRenderer>().material.color = Color.red;

                    break;
                case 1:
                    player.GetComponent<MeshRenderer>().material.color = Color.gray;
                    break;
                case 2:
                    player.GetComponent<MeshRenderer>().material.color = Color.blue;

                    break;


                default:
                    //player.GetComponent<MeshRenderer>().material.color = Color.green;
                    Destroy(other.gameObject);
                    break;
            }
        }
    }
}

