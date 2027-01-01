using UnityEngine;

[RequireComponent(typeof(Camera))]
public class FixedHorizontalFov : MonoBehaviour
{
    [Header("Seitenverhaeltnis, fuer das die Szene gebaut ist")]
    [SerializeField] private float referenceWidth = 16f;
    [SerializeField] private float referenceHeight = 9f;

    private Camera cam;
    private float baseFieldOfView;
    private float baseOrthographicSize;

    private void Awake()
    {
        cam = GetComponent<Camera>();

        baseFieldOfView = cam.fieldOfView;
        baseOrthographicSize = cam.orthographicSize;
    }

    private void LateUpdate()
    {
        if (!cam)
            return;

        float referenceAspect = referenceWidth / referenceHeight;
        float currentAspect = cam.aspect;

        // Breiter oder gleich 16:9: normale Ansicht
        if (currentAspect >= referenceAspect)
        {
            if (cam.orthographic)
                cam.orthographicSize = baseOrthographicSize;
            else
                cam.fieldOfView = baseFieldOfView;

            return;
        }

        // Schmaler als 16:9: so weit rauszoomen, dass die volle Breite sichtbar bleibt
        if (cam.orthographic)
        {
            cam.orthographicSize = baseOrthographicSize * referenceAspect / currentAspect;
        }
        else
        {
            float baseVerticalRad = baseFieldOfView * Mathf.Deg2Rad;
            float horizontalRad = 2f * Mathf.Atan(Mathf.Tan(baseVerticalRad / 2f) * referenceAspect);
            float newVerticalRad = 2f * Mathf.Atan(Mathf.Tan(horizontalRad / 2f) / currentAspect);

            cam.fieldOfView = newVerticalRad * Mathf.Rad2Deg;
        }
    }
}