using System.Collections.Generic;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem.iOS;

public class Groundseed_handler : MonoBehaviour
{
    public static Groundseed_handler Instance { get; private set; }

    public LayerMask Ground;

    public List<Spawnarea_Seed> SpawnAreas = new();

    private void Start()
    {
        if (Instance != null && Instance != this)        
            Destroy(this);
        else
            Instance = this;
        

        Initialize();
    }

    public void Initialize()
    {
        this.Ground = LayerMask.NameToLayer("Ground");

        foreach (Transform spawnareas in this.transform)
        {
            int i = 0;

            foreach (Transform point in spawnareas)
            {
                Vector3 point1 = new();
                Vector3 point2 = new();

                if (i == 0)
                    point1 = point.position;
                else
                    point2 = point.position;

                this.SpawnAreas.Add(new(point1, point2));                    
            }
        }

        int idx = 0;

        foreach (Spawnarea_Seed spawnarea_Seed in this.SpawnAreas)
        {
            for (int i = 0; i < 5; ++i)
            {
                GameObject groundseed = IDToPrefab.GetPrefab(PrefabID.Ground_Seed);
                Object.Instantiate(groundseed);

                groundseed.GetComponent<GroundSeed>().spawnarea = idx;
            }

            idx++;
        }          
    }

    public Vector3 GetRandomPosition(int spawnarea)
    {
        while (true)
        {
            Spawnarea_Seed area = this.SpawnAreas[spawnarea];
            Vector3 point = PositionCalculation(area);

            if (!Physics.CheckSphere(point, 0.5f, ~this.Ground))
                return point;
        }      
    }
    private Vector3 PositionCalculation(Spawnarea_Seed area)
    {
        Vector3 distance = area.Point2 - area.Point1;
        Vector3 point = new Vector3(Random.Range(0, distance.x), distance.y + 10f, Random.Range(0, distance.z)) + area.Point1;

        if (Physics.Raycast(new(point, Vector3.down),out RaycastHit hitInfo, 100f, this.Ground, QueryTriggerInteraction.Ignore))
        {
            point = hitInfo.point;
            return point;
        }        

        return point;
    } 
}

public class Spawnarea_Seed
{
    public Vector3 Point1;
    public Vector3 Point2;

    public Spawnarea_Seed(Vector3 point1, Vector3 point2)
    {
        this.Point1 = point1;
        this.Point2 = point2;
    }
}
