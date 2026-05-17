using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Bullet : MonoBehaviour
{
    public int bulletspeed = 20;
    public Player players;
    public SpawnManager spawnmanager;
    //public spawn spawnmanager;
    void Start()
    {
        // <VariableName> = GameObject.Find("<GameObjectName>").GetComponent<<ScriptName>>();

        //spawnmanager = GameObject.Find("Spawns").GetComponent<spawn>();

        spawnmanager = GameObject.Find("Spawn Manager").GetComponent<SpawnManager>();
        players = GameObject.Find("Player").GetComponent<Player>();

    }

    void Update()
    {

        transform.Translate(Vector3.up * bulletspeed * Time.deltaTime);
        bulletdestroy();
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Enemy")
        {
            spawnmanager.enemyinscene.Remove(other.gameObject);
            spawnmanager.currentenemy--;
            Destroy(other.gameObject);
            Destroy(this.gameObject);
            players.score++;

        }

    }

    //یعنی other اس object کو represent کرتا ہے جو is trigger میں آیا ہے۔


    void bulletdestroy()
    {
        if (transform.position.y >= 6.8f)
        {
            Destroy(this.gameObject);
        }
    }


}

