using UnityEngine;

/// <summary>
/// Rotates a Light transform (or any transform) automatically, similar to SkyboxRotator.
/// </summary>
public class LightRotator : MonoBehaviour
{
    [Header("Rotation")]
    [Tooltip("Rotation speed in degrees per second")]
    public float rotationSpeed = 1f;

    [Tooltip("Rotation axis")]
    public Vector3 rotationAxis = Vector3.up;

    [Tooltip("Enable/disable rotation in runtime")]
    public bool isRotating = true;

    [Header("Debug")]
    [Tooltip("Current angle shown in Inspector")]
    [SerializeField] private float currentAngle = 0f;

    private void Update()
    {
        if (!isRotating) return;

        float delta = rotationSpeed * Time.deltaTime;
        transform.Rotate(rotationAxis, delta, Space.Self);

        // Track angle for debug info
        currentAngle += delta;
        if (currentAngle >= 360f) currentAngle -= 360f;
        if (currentAngle < 0f) currentAngle += 360f;
    }

    /// <summary>
    /// Resets the rotation to identity.
    /// </summary>
    public void ResetRotation()
    {
        transform.localRotation = Quaternion.identity;
        currentAngle = 0f;
    }

    /// <summary>
    /// Sets a specific absolute angle on the rotation axis.
    /// </summary>
    public void SetAngle(float angle)
    {
        currentAngle = angle % 360f;
        transform.localRotation = Quaternion.AngleAxis(currentAngle, rotationAxis);
    }
}
