# LightRotator

## 1. Planeacion
Este script es el encargado de simular el paso del tiempo a través de la luz. Su función es hacer que la iluminación del sol (o de cualquier lámpara) gire de forma constante y fluida. Esto crea un efecto visual donde las sombras se mueven naturalmente por el escenario, dando una sensación de realismo y vida al mundo del juego.

## 2. Algoritmo
1.  **Configuración de giro**: El script toma una velocidad de rotación y un eje (normalmente el eje vertical o inclinado) para saber cómo debe moverse la luz.
2.  **Ciclo de rotación**: En cada instante del juego, el objeto gira un poco más. El script se asegura de que este movimiento sea suave y no de saltos bruscos.
3.  **Control de ángulos**: Mantiene un contador interno del ángulo actual. Si el sol completa una vuelta entera (360 grados), el contador se reinicia automáticamente para seguir girando indefinidamente.
4.  **Gestión externa**: Permite que otros scripts detengan el movimiento o coloquen la luz en una "hora" específica (ángulo exacto) de forma inmediata.

## 3. Pseudocodigo
```pseint
Proceso LightRotator
    Definir Velocidad, Eje, AnguloActual, EstaActivado

    Cada Frame (Update):
        Si EstaActivado Entonces
            Paso = Velocidad * TiempoFrame
            RotarFisicamente(Eje, Paso)
            
            AnguloActual = AnguloActual + Paso
            Si AnguloActual >= 360 Entonces AnguloActual <- 0
        FinSi
    Fin Cada Frame

    Funcion ForzarAngulo(NuevoAngulo)
        AnguloActual <- NuevoAngulo
        ColocarRotacionInstantanea(NuevoAngulo)
    Fin Funcion
FinProceso
```

## 4. Codigo

#### #Funcion_Update
#### #Control_Ciclo_Solar
#### #Funciones_Reset_y_SetAngle
```csharp
using UnityEngine;

public class LightRotator : MonoBehaviour
{
    [Header("Rotation")]
    public float rotationSpeed = 1f;
    public Vector3 rotationAxis = Vector3.up;
    public bool isRotating = true;

    [Header("Debug")]
    [SerializeField] private float currentAngle = 0f;

    private void Update()
    {
        if (!isRotating) return;

        float delta = rotationSpeed * Time.deltaTime;
        transform.Rotate(rotationAxis, delta, Space.Self);

        currentAngle += delta;
        if (currentAngle >= 360f) currentAngle -= 360f;
        if (currentAngle < 0f) currentAngle += 360f;
    }

    public void ResetRotation()
    {
        transform.localRotation = Quaternion.identity;
        currentAngle = 0f;
    }

    public void SetAngle(float angle)
    {
        currentAngle = angle % 360f;
        transform.localRotation = Quaternion.AngleAxis(currentAngle, rotationAxis);
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Inicio del Ciclo Solar"] --> B{"¿La rotación está activa?"}
    B -- "Sí" --> C["Calcular progreso según la velocidad"]
    C --> D["Aplicar rotación física al sol/luz"]
    D --> E["Actualizar el contador de grados"]
    E --> F{"¿Superó los 360 grados?"}
    F -- "Sí" --> G["Reiniciar contador a 0"]
    F -- "No" --> H["Fin del ciclo del frame"]
    G --> H
    B -- "No" --> H
```

## 6. Hipervinculos
- [[SkyboxRotator]]
- [[LevelManager]]
