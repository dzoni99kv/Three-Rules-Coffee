using UnityEngine;

public class NPCBehaviour : MonoBehaviour
{
    public DialogManager dialogManager;
    public string[] dialogLines;

    public string[] coffeeTypes = { "Espresso", "Latte", "Cappuccino", "Americano", "Mocha" };

    public float moveSpeed = 1.5f;
    public float firstMoveDown = 4.6f;  
    public float secondMoveRight = 3.0f; 


    private Transform[] sitPoints;

    private Vector2 roamTarget;
    private Rigidbody2D rb;

    private bool reachedFirst = false;
    private bool reachedSecond = false;
    private bool isSitting = false;

    private bool playerInRange = false;
    private bool hasTalked = false;       
    private bool pendingSit = false;     
    private bool usedSit = false;         
    private bool prevDialogOpen = false;  

    private const float arriveDist = 0.12f;

    private CoffeeStationController.CoffeeType requestedType = CoffeeStationController.CoffeeType.Espresso;
    private bool openedStationForThisNPC = false;

    public void SetSitPoints(Transform[] points) => sitPoints = points;

    void Start()
    {
        
        rb = GetComponent<Rigidbody2D>();
        if (dialogManager == null) dialogManager = FindObjectOfType<DialogManager>();

        string coffee = coffeeTypes[Random.Range(0, coffeeTypes.Length)];
        dialogLines = new string[] { $"Hello, I would like to order {coffee}." };

        if (!System.Enum.TryParse(coffee, out requestedType))
            requestedType = CoffeeStationController.CoffeeType.Espresso;

        PickFirstTarget();
    }

    void Update()
    {
        bool dialogOpen = dialogManager != null && dialogManager.IsOpen;

        if (hasTalked && !openedStationForThisNPC && prevDialogOpen && !dialogOpen)
        {
            var station = FindObjectOfType<CoffeeStationController>(true);
            if (station)
            {
                station.LoadOrder(requestedType);
            }
            openedStationForThisNPC = true;
        }

        if (playerInRange && reachedSecond && !isSitting && !usedSit && Input.GetKeyDown(KeyCode.Return))
        {
            if (dialogOpen)
                pendingSit = true; 
            else
                TryTeleportToRandomSit();
        }

        if (pendingSit && prevDialogOpen && !dialogOpen && playerInRange && reachedSecond && !isSitting && !usedSit)
        {
            TryTeleportToRandomSit();
            pendingSit = false;
        }

        prevDialogOpen = dialogOpen;
    }

    void FixedUpdate()
    {
        if (isSitting) return;

        if (!reachedFirst)
        {
            MoveTowardTarget();
        }
        else if (!reachedSecond)
        {
            MoveTowardTarget();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        playerInRange = true;

        if (!hasTalked && reachedSecond && dialogManager != null)
        {
            dialogManager.StartDialog(dialogLines);
            hasTalked = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerInRange = false;
    }


    void PickFirstTarget()
    {
        Vector2 current = transform.position;
        roamTarget = current + new Vector2(0f, -firstMoveDown); 
    }

    void PickSecondTarget()
    {
        Vector2 current = transform.position;
        roamTarget = current + new Vector2(secondMoveRight, 0f); 
    }

    void MoveTowardTarget()
    {
        Vector2 pos = rb.position;
        Vector2 dir = (roamTarget - pos).normalized;
        rb.MovePosition(pos + dir * moveSpeed * Time.fixedDeltaTime);

        if (Vector2.Distance(pos, roamTarget) < arriveDist)
        {
            if (!reachedFirst)
            {
                reachedFirst = true;
                PickSecondTarget();
            }
            else if (!reachedSecond)
            {
                reachedSecond = true;
            }
        }
    }


    void TryTeleportToRandomSit()
    {
        if (sitPoints == null || sitPoints.Length == 0)
        {
            var tagged = GameObject.FindGameObjectsWithTag("SitPoint");
            if (tagged != null && tagged.Length > 0)
            {
                sitPoints = new Transform[tagged.Length];
                for (int i = 0; i < tagged.Length; i++) sitPoints[i] = tagged[i].transform;
            }
        }

        if (sitPoints == null || sitPoints.Length == 0)
        {
            Debug.LogWarning("[NPC] No sitPoints available to teleport.");
            return;
        }

        Transform chosen = sitPoints[Random.Range(0, sitPoints.Length)];
        if (chosen == null)
        {
            Debug.LogWarning("[NPC] Chosen sit point was null.");
            return;
        }

        transform.position = chosen.position; 
        usedSit = true;
        SitDown();
    }

    public void OnDrinkServed()  
    {
        if (!isSitting && !usedSit)
            TryTeleportToRandomSit();

    
    }

    void SitDown()
    {
        isSitting = true;
    }
    void DespawnAndRequestNext()
{
    
    var spawner = FindObjectOfType<NPCSpawner>(true);
    if (spawner) spawner.SpawnNext();
    Destroy(gameObject);
}

}
