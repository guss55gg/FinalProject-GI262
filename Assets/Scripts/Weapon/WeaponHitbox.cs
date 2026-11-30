using UnityEngine;
using System.Collections.Generic;

public class WeaponHitbox : MonoBehaviour
{
    [SerializeField] private int damage = 10;

    private HashSet<EnemyChase> hitTargets = new HashSet<EnemyChase>();

    private Collider hitboxCollider;

    private void Awake()
    {
        hitboxCollider = GetComponent<Collider>();
        hitboxCollider.enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        EnemyChase enemy = other.GetComponentInParent<EnemyChase>();

        if (enemy == null || hitTargets.Contains(enemy))
            return;

        hitTargets.Add(enemy);
        enemy.TakeDamage(damage);

        Debug.Log("Hit Enemy! Damage: " + damage);
    }

    public void EnableHitbox()
    {
        hitTargets.Clear();
        hitboxCollider.enabled = true;
    }

    public void DisableHitbox()
    {
        hitboxCollider.enabled = false;
    }
}