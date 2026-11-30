using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class PlayerStatus : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField, Min(1)] private int maxHealth = 100;
    [SerializeField] private UnityEvent onDeath = new UnityEvent();

    [Header("UI References")]
    [SerializeField] private Image healthBarFill;
    [SerializeField] private TMP_Text healthText;

    public int MaxHealth => Mathf.Max(1, maxHealth);
    public int CurrentHealth { get; private set; }
    public bool IsDead => CurrentHealth <= 0;

    private void Awake()
    {
        CurrentHealth = MaxHealth;
        UpdateHealthUI();
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0 || IsDead)
            return;

        CurrentHealth = Mathf.Max(0, CurrentHealth - damage);
        UpdateHealthUI();

        if (IsDead)
            onDeath.Invoke();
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
}