using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

public class SpawnRandomPostitionObstaclesAndPickUps : MonoBehaviour
{
    public GameObject[] obstacles;
    public GameObject[] pickups;
    public GameObject[] rareobjects;
    public Transform playertransform;
    public float distancebetweenlines = 3f;
    public float playerdistanceforwardspawn = 50f;
    public float minzspawn = 10f;
    public int maxobjectsonscene = 10;
    private int rndx;
    private List<GameObject> spawnedobjectslist = new List<GameObject>();
    private float nextspawnzpostion;
    void Start()
    {
        nextspawnzpostion = playertransform.position.z + playerdistanceforwardspawn / 2;
    }


    void Update()
    {
        while (spawnedobjectslist.Count < maxobjectsonscene && nextspawnzpostion < playertransform.position.z + playerdistanceforwardspawn)
        {
            SpawnRandomObject(nextspawnzpostion);
            nextspawnzpostion += minzspawn;
        }
        for (int i = spawnedobjectslist.Count - 1; i >= 0; i--)
        {
            if (spawnedobjectslist[i] == null)
            {
                spawnedobjectslist.RemoveAt(i);
                continue;
            }
            if (spawnedobjectslist[i].transform.position.z < playertransform.position.z - minzspawn)
            {
                Destroy(spawnedobjectslist[i]);
                spawnedobjectslist.RemoveAt(i);
            }
        }
    }

    void SpawnRandomObject(float zpos)
    {
        GameObject[] prefabarray;
        float rnd = Random.value;
        bool isobstacleornot = false;
        if (rnd > 0.9f)
        {
            prefabarray = rareobjects;
        }
        else if(rnd > 0.45)
        {
            prefabarray = pickups;
        }
        else
        {
            prefabarray = obstacles;
            isobstacleornot = true;
        }
        int prefabindex = Random.Range(0, prefabarray.Length);
        GameObject prefabtospawn = prefabarray[prefabindex];
        if(isobstacleornot)
        {
            if (prefabindex == 4 || prefabindex == 0 || prefabindex == 1)
            {
                rndx = 0;
            }
            else if (prefabindex == 2)
            {
                rndx = Random.Range(0, 2);
            }
            else
            {
                rndx = Random.Range(-1, 2);
            }
        }
        Vector3 spawnposprefab = new Vector3(prefabtospawn.transform.position.x + rndx * distancebetweenlines, prefabtospawn.transform.position.y, zpos);
        GameObject spawnedobject = Instantiate(prefabtospawn, spawnposprefab, prefabtospawn.transform.rotation);
        spawnedobjectslist.Add(spawnedobject);
    }
}
