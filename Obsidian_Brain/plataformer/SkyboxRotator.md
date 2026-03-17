# SkyboxRotator

## 1. Planeacion
Script de ambientación encargado de rotar automáticamente el material del Skybox de la escena. Crea un efecto de cielo dinámico y en movimiento al manipular directamente la propiedad `_Rotation` del shader de Skybox activo en los `RenderSettings`.

## 2. Algoritmo
1.  **Inicialización (Start)**:
    *   Obtiene la referencia al material de Skybox asignado en la iluminación de la escena.
    *   Verifica si el material posee la propiedad `_Rotation`. Si no la tiene, deshabilita el script para evitar errores.
2.  **Ciclo de Rotación (Update)**:
    *   Si la rotación está activa (`isRotating`), incrementa el `currentAngle` sumándole el producto de `rotationSpeed` y el tiempo transcurrido (`Time.deltaTime`).
    *   **Normalización**: Mantiene el ángulo dentro del rango de 0 a 360 grados mediante restas/sumas constantes si se excede el límite.
    *   **Aplicación**: Actualiza el valor de `_Rotation` en el material.
    *   **Desplazamiento**: Si el material soporta `_Displacement`, actualiza dicho valor opcionalmente.

## 3. Pseudocodigo
```text
Clase SkyboxRotator
    Variable rotationSpeed (Velocidad)
    Variable skyboxMaterial (Material)

    Inicio Metodo Start
        skyboxMaterial = RenderSettings.skybox
        Si skyboxMaterial es nulo o no tiene "_Rotation" Entonces
            Desactivar Script
        Fin Si
    Fin Metodo

    Inicio Metodo Update
        Si isRotating es VERDADERO Entonces
            anguloActual = anguloActual + (Velocidad * Tiempo)
            
            Si anguloActual >= 360 Entonces anguloActual = anguloActual - 360
            
            skyboxMaterial.SetFloat("_Rotation", anguloActual)
        Fin Si
    Fin Metodo
Fin Clase
```

## 4. Codigo
```csharp
using UnityEngine;

public class SkyboxRotator : MonoBehaviour
{
    [Header("Rotación")]
    public float rotationSpeed = 1f;

    [Header("Opciones")]
    public Vector3 rotationAxis = Vector3.up;
    public bool isRotating = true;
    
    [Header("Displacement")]
    public float displacementAmount = 0f;

    [Header("Debug")]
    [SerializeField] private float currentAngle = 0f;

    private Material skyboxMaterial;

    void Start()
    {
        skyboxMaterial = RenderSettings.skybox;

        if (skyboxMaterial == null)
        {
            Debug.LogError("[SkyboxRotator] No hay un Skybox asignado.");
            enabled = false;
            return;
        }

        if (!skyboxMaterial.HasProperty("_Rotation"))
        {
            Debug.LogWarning("[SkyboxRotator] El material de Skybox no tiene la propiedad '_Rotation'.");
        }
    }

    void Update()
    {
        if (!isRotating || skyboxMaterial == null) return;

        currentAngle += rotationSpeed * Time.deltaTime;

        if (currentAngle >= 360f) currentAngle -= 360f;
        if (currentAngle < 0f) currentAngle += 360f;

        skyboxMaterial.SetFloat("_Rotation", currentAngle);

        if (skyboxMaterial.HasProperty("_Displacement"))
        {
            skyboxMaterial.SetFloat("_Displacement", displacementAmount);
        }
    }

    public void ResetRotation()
    {
        currentAngle = 0f;
        if (skyboxMaterial != null) skyboxMaterial.SetFloat("_Rotation", 0f);
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A[Inicio Escena] --> B[Obtener Material Skybox]
    B --> C{¿Shader Soportado?}
    C -->|Si| D[Bucle Update]
    C -->|No| E[Desactivar Script]
    D --> F[Calcular Nuevo Ángulo]
    F --> G[Actualizar '_Rotation' en Material]
    G --> D
```

## 6. Hipervinculos
- [[ProceduralTerrainGenerator]]
- [[LightRotator]]
