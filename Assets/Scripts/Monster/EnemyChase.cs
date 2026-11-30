using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyChase : MonoBehaviour
{
    [Header("Chase Settings")]
    [SerializeField] private float detectRange = 10f; 
    [SerializeField] private float stopDistance = 1.5f; 
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float turnSpeed = 360f; 

    private Rigidbody rb;
    private Transform player;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
            player = playerObject.transform;
        else
            Debug.LogWarning("EnemyChase: no GameObject with tag 'Player' found", this);
    }

    private void FixedUpdate()
    {
        if (player == null)
        {
            Move(Vector3.zero);
            return;
        }

        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;
        float distance = toPlayer.magnitude;

        if (distance > detectRange)
        {
            Move(Vector3.zero);
            return;
        }

        FaceDirection(toPlayer);

        if (distance > stopDistance)
            Move(toPlayer.normalized * moveSpeed);
        else
            Move(Vector3.zero);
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