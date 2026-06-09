using System.Collections.Generic;
using UnityEngine;

public class NPC_Handler : MonoBehaviour
{
    public static NPC_Handler Instance;

    public List<GameObject> NPCs = new List<GameObject>();
    
    public void Initialize()
    {
        foreach(Transform path in this.transform)
        {
            List<Vector3> points = new List<Vector3>();

            foreach (Transform point in path)
            {
                points.Add(point.position);
            }

            if (!IDToPrefab.TryGetPrefab(PrefabID.CivilianNPC, out GameObject NPCprefab))
            {
                Debug.LogWarning("[w] pot_hologram is null");
                return;
            }

            GameObject NPC = Object.Instantiate(NPCprefab); 
            Vector3 spawnpoints = points[0];
            points.RemoveAt(0);

            NPC.transform.GetComponent<CivilianNPC>().Instantiate(spawnpoints, points);

            this.NPCs.Add(NPC);
        }
    }

    private void Start()
    {
        Initialize();
    }
}
