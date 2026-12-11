using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerHearts : MonoBehaviour
{
    public int maxHearts = 3;
    public int currentHearts;
    public float invulnerableTime = 0.5f;

    public UnityEvent<int, int> OnHealthChanged;

    private float invulnerableUntil;
    private bool invulnerable;

    public event System.Action Died;
    public bool IsDead => currentHearts <= 0;
    void Start()
    {
        currentHearts = maxHearts;
        OnHealthChanged.Invoke(currentHearts, maxHearts);
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.pKey.wasPressedThisFrame)
        {
            LoseHeart();
        }
    }

    public void LoseHeart()
    {
        if (invulnerable) return;
        if (currentHearts <= 0) return;
        if (Time.time < invulnerableUntil) return;

        invulnerableUntil = Time.time + invulnerableTime;

        currentHearts--;
        StartCoroutine(HitFlash());
        OnHealthChanged.Invoke(currentHearts, maxHearts);
        Debug.Log("Hearts: " + currentHearts);

        if (currentHearts == 0)
        {
            Died?.Invoke();
        }

    }



    private IEnumerator HitFlash()
    {
        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
        if (sr == null) yield break;
        Color original = sr.color;
        sr.color = Color.red;
        yield return new WaitForSeconds(0.15f);
        sr.color = original;
    }

    public void SetInvulnerable(bool value) { invulnerable = value; }

    public void GrantInvulnerability(float seconds)
    {
        invulnerableUntil = Mathf.Max(invulnerableUntil, Time.time + seconds);
    }

}