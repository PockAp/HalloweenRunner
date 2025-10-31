using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoadSpawn : MonoBehaviour
{
    public GameObject[] roads;
    public Transform playertransform;
    private float roadlength = 200f;
    private int startroudsamount = 2;
    public float spawntrigger = 100f;
    private List<GameObject> roadlist = new List<GameObject>();
    private float spawnposit = 0f;
    void Start()
    {
        for(int i = 0; i < startroudsamount; i++)
        {
            SpawnRandomRoad();
        }
    }

    
    void Update()
    {
        if(playertransform.position.z + spawntrigger > spawnposit - (startroudsamount * roadlength))
        {
            SpawnRandomRoad();
        }
        DeleteOldRoads();
    }

    void SpawnRandomRoad()
    {
        if(roads.Length == 0 || roads == null)
        { 
            return;
        }
        int index = Random.Range(0, roads.Length);
        Vector3 spawnposition = new Vector3(0, 0, spawnposit);
        GameObject nextroad = Instantiate(roads[index], spawnposition, transform.rotation);
        roadlist.Add(nextroad);
        spawnposit += roadlength;
    }

    void DeleteOldRoads()
    {
        while(roadlist.Count > startroudsamount)
        {
            GameObject firstroad = roadlist[0];
            if(playertransform.position.z - firstroad.transform.position.z > spawntrigger)
            {
                Destroy(firstroad);
                roadlist.RemoveAt(0);
            }
            else
            {
                break;
            }
        }
    }
}
