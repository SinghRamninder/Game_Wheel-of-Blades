using UnityEngine;

public abstract class FighterHealth : MonoBehaviour
{
    public enum GameMode { FullHealth, HitBased }

    public static GameMode Mode { get; private set; } = GameMode.FullHealth;

    public abstract bool IsDead { get; }
    public abstract float HealthLeft { get; }
    public abstract void TakeDamage(float damage, Vector3 hitPoint, Vector3 hitDirection);
    public abstract void ResetHealth();

    public static void SetGameMode(GameMode mode)
    {
        Mode = mode;
    }

    public static FighterHealth GetActive(GameObject target)
    {
        FighterHealth[] healths = target.GetComponents<FighterHealth>();
        for (int i = 0; i < healths.Length; i++)
        {
            if (healths[i].enabled)
            {
                return healths[i];
            }
        }
        return null;
    }
}
