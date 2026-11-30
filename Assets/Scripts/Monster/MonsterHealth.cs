
using UnityEngine;

public class MonsterHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    private int currentHealth;
    private bool isDead = false;
    private void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Debug.Log("True");
            Die();
        }
        else
        {
            Debug.Log("false");
        }
    }


    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        Debug.Log(isDead);

        ItemsDrop drop = FindAnyObjectByType<ItemsDrop>();

        if (drop != null)
            drop.Drop();
        else
            Debug.LogWarning("ItemsDrop Manager Not Found");

        EnemyWaveMember waveMember = GetComponent<EnemyWaveMember>();

        if (waveMember != null)
            waveMember.NotifyDeath();

        Destroy(gameObject);
    }

}
