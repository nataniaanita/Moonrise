using System.Collections;
using UnityEngine;
using TMPro;

public class PlayerCombat : MonoBehaviour
{
    public Animator animator;
    private bool canAttack = true;
    private int comboStep = 0;
    private PlayerInventory playerInventory;
    private float equipCooldown = 0.5f;
    private float lastEquipTime;

    public string equippedWeaponName = "SWORD";

    public GameObject damageTextPrefab;
    public Transform damageTextSpawnPoint;

    void Start()
    {
        playerInventory = FindObjectOfType<PlayerInventory>();
    }

    void Update()
    {
        if (Time.time < lastEquipTime) return;

        // Input.GetKeyDown(KeyCode.Mouse0)
        if (Input.GetKeyDown(KeyCode.Mouse0) && canAttack)
        {
            if (playerInventory != null && playerInventory.HasItemByName(equippedWeaponName) && Inventory.instance.IsWeaponEquipped("SWORD"))
            {
                Attack();
            }
        }
    }

    void Attack()
    {
        canAttack = false;
        comboStep++;

        if (comboStep == 1)
        {
            animator.SetTrigger("Attack1");
        }
        else if (comboStep == 2)
        {
            animator.SetTrigger("Attack2");
        }

        int damage = Random.Range(20, 25);
        ShowDamageText(damage);

        StartCoroutine(ResetAttack());
    }

    void ShowDamageText(int damage)
    {
        if (damageTextPrefab != null)
        {
            GameObject textInstance = Instantiate(damageTextPrefab, damageTextSpawnPoint.position, Quaternion.identity);
            textInstance.AddComponent<Billboard>();
            TextMeshProUGUI textMesh = textInstance.GetComponentInChildren<TextMeshProUGUI>();
            if (textMesh != null)
            {
                textMesh.text = damage.ToString();
            }
            Destroy(textInstance, 1f);
        }
    }


    IEnumerator ResetAttack()
    {
        yield return new WaitForSeconds(0.5f);
        canAttack = true;

        if (comboStep >= 2)
        {
            comboStep = 0;
        }
    }



    public void ResetAttackCooldown()
    {
        lastEquipTime = Time.time + equipCooldown;
    }



}
