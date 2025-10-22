using UnityEngine;

public class DropItem : MonoBehaviour
{
    public float speed = 5f;
    private Transform player;
    private Rigidbody rb;
    private bool isAttracted = false;

    private DropItemData dropData;
    private SpriteRenderer spriteRenderer;
    private TrailRenderer trail;
    private PlayerStats playerStats;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        spriteRenderer = GetComponent<SpriteRenderer>();
        trail = GetComponent<TrailRenderer>();
        trail.enabled = false;
    }

    public void Initialize(Transform playerTransform, DropItemData data, PlayerStats stats)
    {
        player = playerTransform;
        dropData = data;
        playerStats = stats;
        isAttracted = true;

        if (dropData == null)
        {
            Debug.LogError("Drop data is null!");
            return;
        }
        spriteRenderer.sprite = dropData.icon;
    }

    void FixedUpdate()
    {
        if (isAttracted && player != null)
        {
            if (!trail.enabled)
                trail.enabled = true;

            Vector3 direction = (player.position - transform.position).normalized;
            rb.velocity = direction * speed;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Item itemToAdd = Inventory.instance.allItems.Find(i => i.name == dropData.itemName);
            if (itemToAdd != null)
            {
                int dropAmount = Random.Range(dropData.minDropAmount, dropData.maxDropAmount + 1);
                Inventory.instance.Add(itemToAdd, dropAmount);
            }
            else
            {
                Debug.LogError($"Item {dropData.itemName} tidak ditemukan di allItems!");
            }

            Destroy(gameObject);
        }
    }
}
