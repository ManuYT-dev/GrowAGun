using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class NPC_Handler : MonoBehaviour
{
    public static NPC_Handler Instance;

    public List<GameObject> NPCs = new();
    
    public void Initialize(PrefabID NPCKind)
    {
        string pathOBJ = "EnemyPath";
        if (NPCKind == PrefabID.CivilianNPC)
        {
            pathOBJ = "FriendlyPath";
        }            

        foreach(Transform path in this.transform.Find(pathOBJ))
        {
            List<Vector3> points = new();

            foreach (Transform point in path)
            {

                points.Add(point.position);
            }

            if (!IDToPrefab.TryGetPrefab(NPCKind, out GameObject NPCprefab))
            {
                Debug.LogWarning("[w] NPC is null");
                return;
            }

            Vector3 spawnpoint = points[0];
            points.RemoveAt(0);

            GameObject NPC = Object.Instantiate(NPCprefab, spawnpoint, Quaternion.identity);
            if (NPCKind == PrefabID.HostileNPC)
                NPC.GetComponent<HostileNPC>().itemPrefab = PrefabID.Glock_Gun;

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

            if (NPCKind == PrefabID.CivilianNPC)
                NPC.transform.GetComponent<CivilianNPC>().Instantiate(spawnpoint, points);
            else
                NPC.transform.GetComponent<HostileNPC>().Instantiate(spawnpoint, points);

            agent.enabled = true;

            this.NPCs.Add(NPC);
        }
    }

    private void Start()
    {
        Initialize(PrefabID.HostileNPC);
        Initialize(PrefabID.CivilianNPC);
    }
}
