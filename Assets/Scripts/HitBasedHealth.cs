using UnityEngine;

public class HitBasedHealth : FighterHealth
{
    [SerializeField] private int maxHits = 3;
    [SerializeField] private GameObject bloodEffectPrefab;
    [SerializeField] private HitIndicator hitIndicator;
    [SerializeField] private float damageWobbleSpeed = 5f;
    [SerializeField] private float damageWobbleAmount = 5f;
    private int hitsTaken = 0;
    private Fighters fighter;

    private RectTransform rectTransform;
    private Quaternion startRotation;
    private bool applyDamage = false;
    private float wobbleTimer = 0f;
    private float wobbleDuration = 0.5f;

    public int HitsLeft => maxHits - hitsTaken;
    public int MaxHits => maxHits;
    public override bool IsDead => hitsTaken >= maxHits;
    public override float HealthLeft => (float)HitsLeft / maxHits;

    private void Start()
    {
        fighter = GetComponent<Fighters>();
        rectTransform = hitIndicator.GetComponent<RectTransform>();
        startRotation = rectTransform.localRotation;
        hitIndicator.SetHits(HitsLeft);
    }

    private void LateUpdate()
    {
        if (!applyDamage) return;

        wobbleTimer += Time.deltaTime;
        if (wobbleTimer < wobbleDuration)
        {
            float progress = wobbleTimer / wobbleDuration;
            float amplitude = (1f - progress) * damageWobbleAmount;
            float zAngle = Mathf.Sin(wobbleTimer * damageWobbleSpeed) * amplitude;
            rectTransform.localRotation = startRotation * Quaternion.Euler(0f, 0f, zAngle);
        }
        else
        {
            rectTransform.localRotation = startRotation;
            applyDamage = false;
        }
    }

    public override void ResetHealth()
    {
        hitsTaken = 0;
        applyDamage = false;
        wobbleTimer = 0f;
        rectTransform.localRotation = startRotation;
        hitIndicator.SetHits(HitsLeft);
    }

    public override void TakeDamage(float damage, Vector3 hitPoint, Vector3 hitDirection)
    {
        if (IsDead) return;

        hitsTaken++;
        applyDamage = true;
        wobbleTimer = 0f;
        hitIndicator.SetHits(HitsLeft);

        if (bloodEffectPrefab != null)
        {
            Quaternion rotation = hitDirection.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(hitDirection) : Quaternion.identity;
            Instantiate(bloodEffectPrefab, hitPoint, rotation);
        }

        if (IsDead)
        {
            Debug.Log(gameObject.name + " has been defeated!");
        }

        if (fighter != null)
        {
            fighter.OnDamaged(IsDead);
        }
    }
}
