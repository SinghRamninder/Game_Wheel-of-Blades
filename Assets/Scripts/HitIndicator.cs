using UnityEngine;
using UnityEngine.UI;

public class HitIndicator : MonoBehaviour
{
    [SerializeField] private Image[] icons;
    [SerializeField] private Sprite fullIcon;
    [SerializeField] private Sprite lostIcon;
    [SerializeField] private float popScale = 1.6f;
    [SerializeField] private float popTime = 0.35f;

    private int shownHits = -1;
    private int poppingIcon = -1;
    private float popTimer = 0f;

    public void SetHits(int hitsLeft)
    {
        poppingIcon = -1;
        if (hitsLeft < shownHits && hitsLeft >= 0 && hitsLeft < icons.Length)
        {
            poppingIcon = hitsLeft;
            popTimer = 0f;
        }
        shownHits = hitsLeft;

        for (int i = 0; i < icons.Length; i++)
        {
            if (i < hitsLeft)
            {
                icons[i].sprite = fullIcon;
            }
            else
            {
                icons[i].sprite = lostIcon;
            }
            icons[i].transform.localScale = Vector3.one;
        }
    }

    private void Update()
    {
        if (poppingIcon < 0) return;

        popTimer += Time.deltaTime;
        float progress = Mathf.Clamp01(popTimer / popTime);
        icons[poppingIcon].transform.localScale = Vector3.one * Mathf.Lerp(popScale, 1f, progress);

        if (progress >= 1f)
        {
            poppingIcon = -1;
        }
    }
}
