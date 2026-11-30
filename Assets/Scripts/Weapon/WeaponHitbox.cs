
using UnityEngine;
using System.Collections.Generic;

public class WeaponHitbox : MonoBehaviour
{
    [SerializeField] private int damage = 10;

    private HashSet<MonsterHealth> hitTargets = new HashSet<MonsterHealth>();

    private Collider hitboxCollider;

    private void Awake()
    {
        hitboxCollider = GetComponent<Collider>();
        hitboxCollider.enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        MonsterHealth monster =
            other.GetComponentInParent<MonsterHealth>();

        if (monster == null || hitTargets.Contains(monster))
            return;

        hitTargets.Add(monster);

        monster.TakeDamage(damage);

        Debug.Log("Hit Monster! Damage: " + damage);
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
