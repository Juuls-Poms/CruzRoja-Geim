using UnityEngine;

/// <summary>
/// Rota automáticamente el Skybox usando la propiedad "_Rotation" del material de Skybox.
/// Asigna este script a cualquier GameObject en la escena (ej. Main Camera o un Empty).
/// </summary>
public class SkyboxRotator : MonoBehaviour
{
    [Header("Rotación")]
    [Tooltip("Velocidad de rotación en grados por segundo")]
    public float rotationSpeed = 1f;

    [Header("Opciones")]
    [Tooltip("Eje de rotación: X=Pitch, Y=Yaw, Z=Roll (normalmente se usa Y)")]
    public Vector3 rotationAxis = Vector3.up;

    [Tooltip("Activar/desactivar la animación en runtime")]
    public bool isRotating = true;
    
    [Header("Displacement")]
    public float displacementAmount = 0f;

    [Header("Debug")]
    [Tooltip("Mostrar el ángulo actual en el Inspector")]
    [SerializeField] private float currentAngle = 0f;

    private Material skyboxMaterial;

    void Start()
    {
        // Obtener el material del Skybox actual
        skyboxMaterial = RenderSettings.skybox;

        if (skyboxMaterial == null)
        {
            Debug.LogError("[SkyboxRotator] No hay un Skybox asignado en Window > Lighting > Environment > Skybox Material.");
            enabled = false;
            return;
        }

        // Verificar que el material tenga la propiedad _Rotation (Skybox/Cubemap la tiene)
        if (!skyboxMaterial.HasProperty("_Rotation"))
        {
            Debug.LogWarning("[SkyboxRotator] El material de Skybox no tiene la propiedad '_Rotation'. " +
                             "Asegúrate de usar el shader 'Skybox/Cubemap' o 'Skybox/Panoramic'.");
        }
    }

    void Update()
    {
        if (!isRotating || skyboxMaterial == null) return;

        // Calcular el ángulo basado en el eje de rotación (principalmente Y)
        float axisMagnitude = rotationAxis.magnitude > 0 ? rotationAxis.normalized.y : 1f;
        currentAngle += rotationSpeed * Time.deltaTime;

        // Mantener el ángulo entre 0 y 360
        if (currentAngle >= 360f) currentAngle -= 360f;
        if (currentAngle < 0f) currentAngle += 360f;

        // Aplicar rotación al Skybox
        skyboxMaterial.SetFloat("_Rotation", currentAngle);

        // Apply Displacement
        if (skyboxMaterial.HasProperty("_Displacement"))
        {
            skyboxMaterial.SetFloat("_Displacement", displacementAmount);
        }
    }

    /// <summary>
    /// Reinicia la rotación al ángulo 0.
    /// </summary>
    public void ResetRotation()
    {
        currentAngle = 0f;
        if (skyboxMaterial != null)
            skyboxMaterial.SetFloat("_Rotation", 0f);
    }

    /// <summary>
    /// Establece un ángulo específico manualmente.
    /// </summary>
    public void SetAngle(float angle)
    {
        currentAngle = angle % 360f;
        if (skyboxMaterial != null)
            skyboxMaterial.SetFloat("_Rotation", currentAngle);
    }

    void OnDisable()
    {
        // Opcional: resetear al desactivar el script
        // ResetRotation();
    }
}
