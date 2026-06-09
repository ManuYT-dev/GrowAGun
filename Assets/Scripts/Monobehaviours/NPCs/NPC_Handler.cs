using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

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
            Vector3 spawnpoint = points[0];
            points.RemoveAt(0);

            NavMeshAgent agent = NPC.GetComponent<NavMeshAgent>();

            if (agent != null)
            {
                agent.enabled = false;

                if (NavMesh.SamplePosition(spawnpoint, out NavMeshHit hit, 2f, NavMesh.AllAreas))
                {
                    spawnpoint = hit.position + new Vector3(0f,0.99f,0f);
                }
                else
                {
                    Debug.LogWarning("Kein NavMesh in der Nähe vom Spawnpoint gefunden.");
                    Object.Destroy(NPC);
                    continue;
                }
            }
            else
            {
                NPC.transform.position = spawnpoint;
                Debug.LogWarning("NPC hat keinen NavMeshAgent.");
            }


            NPC.transform.GetComponent<CivilianNPC>().Instantiate(spawnpoint, points);
            agent.enabled = true;

            this.NPCs.Add(NPC);
        }
    }

    private void Start()
    {
        //Initialize();
    }
}
