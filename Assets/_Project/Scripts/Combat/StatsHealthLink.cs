using UnityEngine;
/// <summary>
/// Applies the maximum health from CharacterStats to the Health component.
/// </summary>
[RequireComponent(typeof(Health))]
public class StatsHealthLink : MonoBehaviour
{
    [SerializeField] private CharacterStats stats;
    private Health _health;

    private void Awake()
    {
        _health = GetComponent<Health>();
    }
    private void OnEnable()
    {
        stats.OnStatsChanged += ApplyMaxHealth;
    }
    private void OnDisable()
    {
        stats.OnStatsChanged -= ApplyMaxHealth;
    }
    private void Start()
    {
        ApplyMaxHealth();
    }
    private void ApplyMaxHealth()
    {
        _health.SetMaxHealth(stats.MaxHealth, true);
    }
}