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
        foreach (Transform spawnareas in this.transform)
        {
            Vector3 point1 = new();
            Vector3 point2 = new();

            point1 = spawnareas.GetChild(0).position;
            point2 = spawnareas.GetChild(1).position;

            this.SpawnAreas.Add(new(point1, point2));                
        }

        int idx = 0;

        foreach (Spawnarea_Seed spawnarea_Seed in this.SpawnAreas)
        {
            for (int i = 0; i < 5; ++i)
            {
                GameObject groundseed = IDToPrefab.GetPrefab(PrefabID.Ground_Seed);
                groundseed = Object.Instantiate(groundseed);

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

            if (!Physics.CheckSphere(point, 0.1f, ~this.Ground))
            return point;
        } 
    }
    private Vector3 PositionCalculation(Spawnarea_Seed area)
    {
        // ChatGPT Prompt: Somehow the X and Z positions are also being calculated incorrectly.
        // Start:
        float startx = Mathf.Min(area.Point1.x, area.Point2.x);
        float endx = Mathf.Max(area.Point1.x, area.Point2.x);

        float startz = Mathf.Min(area.Point1.z, area.Point2.z);
        float endz = Mathf.Max(area.Point1.z, area.Point2.z);

        float starty = Mathf.Max(area.Point1.y, area.Point2.y) + 10f;
        // End

        Vector3 rayStart = new Vector3(Random.Range(startx, endx), starty, Random.Range(startz, endz));

        if (Physics.Raycast(rayStart, Vector3.down, out RaycastHit hitInfo, 100f, Ground, QueryTriggerInteraction.Ignore))
        {
            Debug.Log($"Ray hit: {hitInfo.collider.name}, point: {hitInfo.point}");
            return hitInfo.point;
        }

        Debug.LogWarning($"Raycast hat keinen Ground getroffen. RayStart war: {rayStart}");
        return rayStart;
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
