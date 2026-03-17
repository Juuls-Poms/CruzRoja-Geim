# UIDryPlatform

## 1. Planeación
**Descripción Mínima:** Actualizador de barra de vida / progresión de plataformas secas.
**Explicación Escrita:** Controlador visual increíblemente ligero diseñado única y estrictamente para manipular y encoger/crecer una barra de salud (`fillImage.fillAmount`) atada en el lienzo del objeto (World Space UI) de una plataforma marchita interactuable del mundo (`DryPlatform`).

## 2. Algoritmo
1. **Atributo `fillImage`**: La clase solo expone al inspector una imagen, forzando que su "Image Type" en Unity esté fijada a "Filled" para funcionar.
2. **`UpdateUI(float current, float max)`**: Un método externo de paso simple invocado usualmente por el código de la plataforma y diseñado con la ecuación purista matemática de ratio (`ProgresoRelativo = Actual / Maximo`). Al calcularlo, lo iguala.

## 3. Pseudocódigo
```pseint
Proceso UIDryPlatform
    Definir ComponenteDeImagenFill

    Subproceso ActualizarInformacionUI(CantidadActual, CantidadMaxima)
        Si ComponenteDeImagenFill No esta Vacio Entonces
            ComponenteDeImagenFill.PorcentajeDeLlenado <- CantidadActual / CantidadMaxima
        FinSi
    Fin Subproceso
FinProceso
```

## 4. Código
```csharp
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIDryPlatform : MonoBehaviour
{
    public Image fillImage;

    public void UpdateUI(float current, float max)
    {
        if (fillImage != null)
        {
            fillImage.fillAmount = current / max;
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A[UpdateUI llamado exteriormente] --> B{¿Está mapeada la fillImage?}
    B -- Sí --> C[Computar Current / Max Float]
    C --> D[Sobrescribir fillImage.fillAmount de Unity UI]
    B -- No --> E[Ignorar silenciosamente]
```

## 6. Hipervínculos
- *(No hace llamadas directas a otros scripts, es gobernado y llamado pasivamente por [[DryPlatform]])*
