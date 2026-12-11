using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathScreen : MonoBehaviour
{
    [SerializeField] private PlayerHearts playerHearts;
    [SerializeField] private CanvasGroup panel; // root of the death UI, inactive at start
    [SerializeField] private float showDelay = 0.8f;
    [SerializeField] private float fadeInTime = 0.5f;

    private void Awake()
    {
        Time.timeScale = 1f; // safety net after a reload
        panel.gameObject.SetActive(false);
    }

    private void Start()
    {
        playerHearts.Died += OnPlayerDied;
    }

    private void OnDestroy()
    {
        if (playerHearts != null) playerHearts.Died -= OnPlayerDied;
    }

    private void OnPlayerDied()
    {
        StartCoroutine(ShowRoutine());
    }

    private IEnumerator ShowRoutine()
    {
        yield return new WaitForSecondsRealtime(showDelay);

        panel.alpha = 0f;
        panel.gameObject.SetActive(true);
        Time.timeScale = 0f; // freezes projectiles, effects and everything else behind the screen

        for (float t = 0f; t < fadeInTime; t += Time.unscaledDeltaTime)
        {
            panel.alpha = t / fadeInTime;
            yield return null;
        }
        panel.alpha = 1f;
    }

    // Hook this up to the button's OnClick
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}