using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody))]
public class EnemyChase : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField, Min(1)] private int maxHealth = 100;
    [SerializeField] private UnityEvent onDeath = new UnityEvent();

    [Header("Health UI")]
    [SerializeField] private Image healthBarFill;
    [SerializeField] private TMP_Text healthText;

    [Header("Chase Settings")]
    [SerializeField] private float detectRange = 10f;
    [SerializeField] private float stopDistance = 1.5f;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float turnSpeed = 360f;
    private bool isDead = false;

    [Header("Attack Settings")]
    [SerializeField, Min(1)] private int attackDamage = 10;
    [SerializeField, Min(0.05f)] private float attackCooldown = 1f;

    public int MaxHealth => Mathf.Max(1, maxHealth);
    public int CurrentHealth { get; private set; }
    public bool IsDead => CurrentHealth <= 0;

    private Rigidbody rb;
    private Transform player;
    private PlayerStatus playerStatus;
    private float nextAttackTime;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        CurrentHealth = MaxHealth;
        UpdateHealthUI();
    }

    private void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject == null)
        {
            Debug.LogWarning("EnemyChase: no GameObject with tag 'Player' found", this);
            return;
        }

        player = playerObject.transform;
        playerStatus = playerObject.GetComponent<PlayerStatus>();
        if (playerStatus == null)
            Debug.LogWarning("EnemyChase: add PlayerStatus to the GameObject tagged 'Player'", playerObject);
    }

    private void FixedUpdate()
    {
        if (IsDead || player == null || (playerStatus != null && playerStatus.IsDead))
        {
            Move(Vector3.zero);
            return;
        }

        Vector3 toPlayer = player.position - transform.position;
        float attackDistanceSquared = toPlayer.sqrMagnitude;
        toPlayer.y = 0f;
        float distance = toPlayer.magnitude;

        if (distance > detectRange)
        {
            Move(Vector3.zero);
            return;
        }

        FaceDirection(toPlayer);

        if (distance > stopDistance)
        {
            Move(toPlayer.normalized * moveSpeed);
            return;
        }

        Move(Vector3.zero);
        if (playerStatus != null &&
            attackDistanceSquared <= stopDistance * stopDistance &&
            Time.fixedTime >= nextAttackTime)
        {
            nextAttackTime = Time.fixedTime + Mathf.Max(0.05f, attackCooldown);
            playerStatus.TakeDamage(attackDamage);
        }
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0 || IsDead)
            return;

        CurrentHealth = Mathf.Max(0, CurrentHealth - damage);
        UpdateHealthUI();
        if (IsDead)
        {
            if (isDead)
                return;

            isDead = true;
            Move(Vector3.zero);
            onDeath.Invoke();

            if (QuestManager.Instance != null)
                QuestManager.Instance.AddKill(1);
          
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

    public void Heal(int amount)
    {
        if (amount <= 0 || IsDead)
            return;

        CurrentHealth = Mathf.Min(MaxHealth, CurrentHealth + amount);
        UpdateHealthUI();
    }

    private void UpdateHealthUI()
    {
        if (healthBarFill != null)
            healthBarFill.fillAmount = (float)CurrentHealth / MaxHealth;

        if (healthText != null)
            healthText.text = $"{CurrentHealth} / {MaxHealth}";
    }

    private void Move(Vector3 horizontalVelocity)
    {
#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = new Vector3(horizontalVelocity.x, rb.linearVelocity.y, horizontalVelocity.z);
#else
        rb.velocity = new Vector3(horizontalVelocity.x, rb.velocity.y, horizontalVelocity.z);
#endif
    }

    private void FaceDirection(Vector3 direction)
    {
        if (direction.sqrMagnitude < 0.0001f) return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        rb.MoveRotation(Quaternion.RotateTowards(rb.rotation, targetRotation, turnSpeed * Time.fixedDeltaTime));
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, stopDistance);
    }
}