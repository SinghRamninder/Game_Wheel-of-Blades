using UnityEngine;

public abstract class FighterHealth : MonoBehaviour
{
    public abstract bool IsDead { get; }
    public abstract float HealthLeft { get; }
    public abstract void TakeDamage(float damage, Vector3 hitPoint, Vector3 hitDirection);
    public abstract void ResetHealth();
}
