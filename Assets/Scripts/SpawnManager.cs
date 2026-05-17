using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
public class SpawnManager : MonoBehaviour
{
    public GameObject[] waypoints;
    public GameObject enemy;
    public GameObject[] enemyprefab;
    public int maxenemy = 25;
    public int currentenemy;
    public int randomindex;
    public bool ismaxenemy = false;
    public bool isspawing = false;
    public bool ismanaged = false;
    public GameObject spawnedenemy;
    public List<GameObject> enemyinscene = new List<GameObject>();
    public List<int> waypointsindex = new List<int>();
    public Color randomcolor;
    public float randomrval;
    public float randomgval;
    public float randombval;
    public int oldwaypoints;
    public Dictionary<GameObject, int> waypointsschema = new Dictionary<GameObject, int>();

    void Start()
    {
        for (int i = 0; i <= waypoints.Length - 1; i++)
        {
            waypointsindex.Add(i);
            //  "Take the value of i and store it in the list waypointsindex."
        }
    }
    void Update()
    {
        checkenemy();

        if (ismaxenemy == false && isspawing == false)
        {
            StartCoroutine(checkcoroutine());
        }

        if (ismanaged == false)
        {
            StartCoroutine(respawncoroutine());
        }
    }
    public void enemyspawn()
    {
        if (currentenemy <= maxenemy && waypointsindex.Count > 0 && enemyinscene.Count <= maxenemy)
        {
            int randomindex = Random.Range(0, waypointsindex.Count);
            GameObject selectedindex = waypoints[randomindex];
            int shapeindex = Random.Range(0, enemyprefab.Length);
            spawnedenemy = Instantiate(enemyprefab[shapeindex], selectedindex.transform.position, Quaternion.identity);
            waypointsindex.RemoveAt(randomindex);
            //is main spawnedenemy hai ya key hai or randomindex hai value
            //ya sara is dictionary main store ho raha hai
            waypointsschema[spawnedenemy] = randomindex;
            currentenemy++;
            enemyinscene.Add(spawnedenemy);
        }
    }
    void managedenemy()
    {
        foreach (GameObject enemy in enemyinscene)
        {
            if (waypointsschema.ContainsKey(enemy))
            {
                int oldwaypoints = waypointsschema[enemy];
                if (!waypointsindex.Contains(oldwaypoints))
                {
                    waypointsindex.Add(oldwaypoints);
                }
            }
            if (enemy.transform.position.y <= -6.49f)
            //&& enemy != null
            {
                randomrval = Random.Range(0, 255);
                randomgval = Random.Range(0, 255);
                randombval = Random.Range(0, 255);
                randomcolor = new Color(randomrval / 255, randomgval / 255, randombval / 255);
                int randomindex = Random.Range(0, waypointsindex.Count);
                int selectindex = waypointsindex[randomindex];
                GameObject selectedindex = waypoints[selectindex];
                waypointsindex.RemoveAt(randomindex);//selectindex
                waypointsschema[enemy] = selectindex;// randomindex
                enemy.transform.position = selectedindex.transform.position;
                enemy.GetComponent<MeshRenderer>().material.color = randomcolor;

            }

        }
    }
    void checkenemy()
    {
        if (currentenemy <= maxenemy)
        {
            ismaxenemy = false;
        }
        else
        {
            ismaxenemy = true;
        }
    }
    IEnumerator checkcoroutine()
    {
        isspawing = true;
        enemyspawn();
        yield return new WaitForSeconds(0.5f);
        isspawing = false;
    }
    IEnumerator respawncoroutine()
    {
        ismanaged = true;
        managedenemy();
        yield return new WaitForSeconds(0.5f);
        ismanaged = false;

    }
}



