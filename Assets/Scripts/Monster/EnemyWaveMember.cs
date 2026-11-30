
using UnityEngine;

public class EnemyWaveMember : MonoBehaviour
{
    private EnemySpawnManager spawnManager;

    private bool isDead = false;

    public void Initialize(EnemySpawnManager manager)
    {
        spawnManager = manager;
    }

    public void NotifyDeath()
    {
        if (isDead)
            return;

        isDead = true;

        if (spawnManager != null)
        {
            spawnManager.EnemyDied();
        }
    }
}
