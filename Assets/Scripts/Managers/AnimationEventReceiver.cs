
using UnityEngine;

public class AnimationEventReceiver : MonoBehaviour
{
    [SerializeField] private PlayerMovement playerMovement;

    public void EnableWeaponHitbox()
    {
        playerMovement.EnableWeaponHitbox();
    }

    public void DisableWeaponHitbox()
    {
        playerMovement.DisableWeaponHitbox();
    }
}
