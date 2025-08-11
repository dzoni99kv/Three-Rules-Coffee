using UnityEngine;
using System.Collections;

public class NPCSpawner : MonoBehaviour
{
    [Header("NPC")]
    public GameObject npcPrefab;
    public GameObject[] npcPrefabs;
    public Transform spawnPoint;
    public Transform[] sitPoints;        // drop your scene sit points here

    [Header("Door")]
    public GameObject doorObject;
    public float doorDisableSeconds = 2f;

    // NEW: gating flag for spawns
    private bool canSpawn = true;

    void Start()
    {
        StartCoroutine(SpawnAndToggleDoor());
    }

    public IEnumerator SpawnAndToggleDoor()
    {
        if (!canSpawn) yield break; 
        SetDoorActive(false);

        GameObject prefabToSpawn = null;
        if (npcPrefabs != null && npcPrefabs.Length > 0)
        {
            int i = Random.Range(0, npcPrefabs.Length);
            prefabToSpawn = npcPrefabs[i];
        }
        else
        {
            prefabToSpawn = npcPrefab;
        }

        if (prefabToSpawn == null)
        {
            Debug.LogError("[NPCSpawner] No prefab assigned!");
        }
        else
        {
            Vector3 pos = spawnPoint ? spawnPoint.position : transform.position;
            pos.z = 0f;

            var npcObj = Instantiate(prefabToSpawn, pos, Quaternion.identity);
            Debug.Log($"[NPCSpawner] Spawned: {npcObj.name} at {pos}");

            var npcScript = npcObj.GetComponent<NPCBehaviour>();
            if (npcScript != null && sitPoints != null && sitPoints.Length > 0)
            {
                npcScript.SetSitPoints(sitPoints);
            }
            else
            {
                Debug.LogWarning("[NPCSpawner] NPCBehaviour missing or no sit points assigned!");
            }
        }

        yield return new WaitForSeconds(doorDisableSeconds);
        SetDoorActive(true);
    }

    void SetDoorActive(bool isActive)
    {
        if (!doorObject) return;

        var sr = doorObject.GetComponent<SpriteRenderer>();
        if (sr) sr.enabled = isActive;

        var col = doorObject.GetComponent<Collider2D>();
        if (col) col.enabled = isActive;

        var tmr = doorObject.GetComponent<UnityEngine.Tilemaps.TilemapRenderer>();
        if (tmr) tmr.enabled = isActive;

        var tmc = doorObject.GetComponent<UnityEngine.Tilemaps.TilemapCollider2D>();
        if (tmc) tmc.enabled = isActive;

        var comp = doorObject.GetComponent<CompositeCollider2D>();
        if (comp) comp.enabled = isActive;
    }

    public void SpawnNext()
    {
        StartCoroutine(SpawnAndToggleDoor());
    }

    public void SetEnabled(bool enabled)
    {
        canSpawn = enabled;
    }

    public IEnumerator SpawnAfterDelay(float seconds)
    {
        canSpawn = false;
        yield return new WaitForSeconds(seconds);
        canSpawn = true;
        SpawnNextIfAllowed();
    }

    public void SpawnNextIfAllowed()
    {
        if (!canSpawn) return;
        SpawnNext();
    }

    public void DespawnAll()
    {
        var npcs = FindObjectsOfType<NPCBehaviour>(true);
        foreach (var n in npcs)
        {
            Destroy(n.gameObject);
        }
    }
}
