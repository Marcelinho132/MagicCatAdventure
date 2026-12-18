using UnityEngine;

public class YSort : MonoBehaviour
{
    [SerializeField] private bool alwaysBehind = false; // flat things like water
    [SerializeField] private bool isStatic = false;     // sort once instead of every frame
    [SerializeField] private float yOffset = 0f;        // use if the pivot isn't at the feet
    [SerializeField] private int flatOrder = -10000;

    private const float Precision = 100f;

    private SpriteRenderer[] renderers;
    private int[] baseOrders;

    private void Awake()
    {
        renderers = GetComponentsInChildren<SpriteRenderer>();
        baseOrders = new int[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
            baseOrders[i] = renderers[i].sortingOrder;

        Apply();
    }

    private void LateUpdate()
    {
        if (!isStatic && !alwaysBehind)
            Apply();
    }

    private void Apply()
    {
        int order = alwaysBehind
            ? flatOrder
            : -Mathf.RoundToInt((transform.position.y + yOffset) * Precision);
        order = Mathf.Clamp(order, -30000, 30000);

        for (int i = 0; i < renderers.Length; i++)
            renderers[i].sortingOrder = order + baseOrders[i];
    }
}