using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Camera Reference")]
    public Camera cam;

    [Header("Third Person Settings")]
    public float distance = 5f;                              // ระยะกล้องห่างจากตัวละคร
    public Vector3 targetOffset = new Vector3(0f, 1.6f, 0f); // จุดที่กล้องหมุนรอบ (ประมาณระดับหัว/ไหล่)
    public float lookSensitivity = 0.15f;                    // ความไวเมาส์
    public float minPitch = -10f;                            // มุมต่ำสุด (กล้องอยู่ต่ำ มองขึ้น)
    public float maxPitch = 60f;                             // มุมสูงสุด (กล้องอยู่สูง มองลง)

    [Header("Smoothing")]
    public float followSmoothTime = 0.08f; // ยิ่งมากกล้องยิ่งตามช้า/นุ่ม
    public float zoomOutSpeed = 6f;        // ความเร็วที่กล้องถอยกลับหลังพ้นสิ่งกีดขวาง

    [Header("Collision")]
    public LayerMask collisionMask = ~0;   // เลเยอร์ที่กล้องชนแล้วถูกดึงเข้ามา (แนะนำ: เฉพาะฉาก/พื้น)
    public float collisionRadius = 0.25f;

    private float yaw;
    private float pitch = 15f;
    private float currentDistance;
    private Vector3 pivot;
    private Vector3 pivotVelocity;
    private bool cursorLocked;

    private readonly RaycastHit[] hits = new RaycastHit[8];

    void Start()
    {
        if (cam == null) cam = GetComponent<Camera>();
        if (cam == null) cam = Camera.main;

        currentDistance = distance;

        if (target != null)
        {
            yaw = target.eulerAngles.y; // เริ่มต้นให้กล้องอยู่ด้านหลังตัวละคร
            pivot = target.position + targetOffset;
        }

        SetCursorLock(true);
    }

    void LateUpdate()
    {
        if (target == null || cam == null) return;

        // กด Esc เพื่อปลด/ล็อกเมาส์
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            SetCursorLock(!cursorLocked);

        // หมุนกล้องรอบตัวละครด้วยเมาส์
        // (ไม่คูณ deltaTime เพราะ delta คือระยะที่เมาส์ขยับในเฟรมนั้นอยู่แล้ว)
        if (cursorLocked && Mouse.current != null)
        {
            Vector2 delta = Mouse.current.delta.ReadValue();
            yaw += delta.x * lookSensitivity;
            pitch = Mathf.Clamp(pitch - delta.y * lookSensitivity, minPitch, maxPitch);
        }

        // จุดหมุนของกล้องตามตัวละครแบบนุ่ม ๆ
        pivot = Vector3.SmoothDamp(
            pivot,
            target.position + targetOffset,
            ref pivotVelocity,
            followSmoothTime
        );

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 backDirection = rotation * Vector3.back;

        // มีกำแพง/พื้นบังด้านหลัง → ดึงกล้องเข้ามาทันที, พ้นแล้วค่อย ๆ ถอยออก
        float safeDistance = GetSafeDistance(pivot, backDirection);

        currentDistance = safeDistance < currentDistance
            ? safeDistance
            : Mathf.Lerp(currentDistance, safeDistance, zoomOutSpeed * Time.deltaTime);

        cam.transform.SetPositionAndRotation(
            pivot + backDirection * currentDistance,
            rotation
        );
    }

    float GetSafeDistance(Vector3 origin, Vector3 direction)
    {
        float result = distance;

        int count = Physics.SphereCastNonAlloc(
            origin,
            collisionRadius,
            direction,
            hits,
            distance,
            collisionMask,
            QueryTriggerInteraction.Ignore
        );

        for (int i = 0; i < count; i++)
        {
            // ข้าม collider ของตัวละครเอง
            if (hits[i].transform.IsChildOf(target))
                continue;

            result = Mathf.Min(result, hits[i].distance);
        }

        return result;
    }

    void SetCursorLock(bool locked)
    {
        cursorLocked = locked;
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}