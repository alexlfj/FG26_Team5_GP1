using UnityEngine;

public class Hover : MonoBehaviour
{
    [Header("Rotation")]
    public bool isRotating = false;
    public bool rotateX = false;
    public bool rotateY = false;
    public bool rotateZ = false;
    public float rotationSpeed = 90f;

    [Header("Floating")]
    public bool isFloating = false;
    public bool useEasingForFloating = false;
    public float floatHeight = 1f;
    public float floatSpeed = 1f;
    public Vector3 floatDirection = Vector3.up;

    private Vector3 initialPosition;
    private float floatTimer;

    
    [Header("Scaling")]
    public Vector3 startScale;
    private Vector3 initialScale;
    public Vector3 endScale;

    public bool isScaling = false;
    public bool useEasingForScaling = false;
    public float scaleLerpSpeed = 1f;
    private float scaleTimer;

    void Start()
    {
        initialScale = transform.localScale;
        initialPosition = transform.localPosition;
        startScale = initialScale;
        endScale = initialScale * (endScale.magnitude / startScale.magnitude);
    }

    void FixedUpdate()
    {
        if (isRotating)
        {
            Vector3 rotationVector = new Vector3(
                rotateX ? 1 : 0,
                rotateY ? 1 : 0,
                rotateZ ? 1 : 0
            );

            transform.Rotate(rotationVector * rotationSpeed * Time.deltaTime);
        }

        if (isFloating)
        {
            floatTimer += Time.deltaTime * floatSpeed;

            float t = useEasingForFloating
                ? EaseInOutQuad(Mathf.PingPong(floatTimer, 1f))
                : (Mathf.Sin(floatTimer * Mathf.PI * 2f) + 1f) / 2f;

            transform.localPosition = initialPosition
                                      + floatDirection.normalized * ((t - 0.5f) * floatHeight);
        }

        if (isScaling)
        {
            scaleTimer += Time.deltaTime * scaleLerpSpeed;

            float t = Mathf.PingPong(scaleTimer, 1f);

            if (useEasingForScaling)
                t = EaseInOutQuad(t);

            transform.localScale = Vector3.Lerp(startScale, endScale, t);
        }
    }

    float EaseInOutQuad(float t)
    {
        return t < 0.5f
            ? 2 * t * t
            : 1 - Mathf.Pow(-2 * t + 2, 2) / 2;
    }
}