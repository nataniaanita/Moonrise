using UnityEngine;
using System.Collections;

public class TreeCutting : MonoBehaviour
{
    public int hitsToCut = 3;
    private int currentHits = 0;

    public DropItemData woodDropData;
    public Transform dropPosition;

    private PlayerInventory playerInventory;
    private PlayerInteraction playerInteraction;
    private Player player;

    private Coroutine choppingCoroutine;
    private bool isFalling = false;
    private bool isCutting = false;

    public void Initialize(PlayerInventory inventory, PlayerInteraction interaction, Player playerRef)
    {
        playerInventory = inventory;
        playerInteraction = interaction;
        player = playerRef;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (playerInventory != null && Inventory.instance.IsWeaponEquipped("AXE"))
            {
                playerInteraction.ShowInteractUI("CUT TREE");
            }
            else
            {
                playerInventory.ShowErrorMessage("You need an Axe to cut the tree!");
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInteraction.HideInteractUI();
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F) && playerInteraction.IsInteractingWith(this.gameObject))
        {
            if (playerInventory != null && Inventory.instance.IsWeaponEquipped("AXE"))
            {
                if (!isFalling && choppingCoroutine == null)
                {
                    choppingCoroutine = StartCoroutine(ChopTree());
                }
            }
            else
            {
                playerInventory.ShowErrorMessage("You need an Axe to cut the tree!");
            }
        }
    }

    private IEnumerator ChopTree()
    {
        isCutting = true;
        playerInteraction.StartChoppingAnimation();
        yield return new WaitForSeconds(0.8f);

        currentHits++;
        Debug.Log($"Tree hit {currentHits}/{hitsToCut}");

        playerInteraction.ResetToIdleAnimation();

        if (currentHits >= hitsToCut)
        {
            StartCoroutine(FallTree());
        }

        isCutting = false;
        choppingCoroutine = null;
    }

    public void InterruptChop()
    {
        if (isCutting)
        {
            StopCoroutine(choppingCoroutine);
            choppingCoroutine = null;
            isCutting = false;
            playerInteraction.ResetToIdleAnimation();
        }
    }

    private IEnumerator FallTree()
    {
        Debug.Log("🌲 Tree has fallen!");
        isFalling = true;

        Quaternion targetRotation = Quaternion.Euler(0, transform.rotation.eulerAngles.y, transform.rotation.eulerAngles.z);
        float elapsedTime = 0f;
        float fallDuration = 1f;
        Quaternion startRotation = transform.rotation;

        while (elapsedTime < fallDuration)
        {
            transform.rotation = Quaternion.Slerp(startRotation, targetRotation, elapsedTime / fallDuration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.rotation = targetRotation;
        yield return new WaitForSeconds(0.1f);
        Destroy(gameObject);

        SpawnWood();
    }

    private void SpawnWood()
    {
        if (DropManager.Instance != null && woodDropData != null)
        {
            DropManager.Instance.SpawnDrop(woodDropData, dropPosition.position);
        }
        else
        {
            Debug.LogError("DropManager atau woodDropData tidak ditemukan!");
        }
    }
}
