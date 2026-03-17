# CascataShaderGUI

## 1. Planeacion
Script de extensión del editor (`ShaderGUI`) diseñado para personalizar la interfaz del inspector del shader "Cascata" (Cascada/Agua). Su función principal es organizar la gran cantidad de propiedades técnicas del shader en grupos lógicos y colapsables, mejorando significativamente el flujo de trabajo de los artistas técnicos.

## 2. Algoritmo
1.  **Estructura de Datos**: Define booleanos (`_foldAnim`, `_foldWaves`, etc.) para persistir el estado (abierto/cerrado) de cada sección en el inspector.
2.  **Renderizado de Interfaz (OnGUI)**:
    *   **Secciones**: Agrupa propiedades en categorías como Animación, Oleaje, Transformación de Texturas, Colores, Sombras, Frecuencias de Ruido y Espuma.
    *   **Controles Personalizados**: Utiliza métodos auxiliares para dibujar deslizadores (`Prop`) y selectores de alternancia (`Toggle`) vinculados directamente a las propiedades del shader (ej: `_EnableAnimation`, `_WaveAmplitude`).
3.  **Detección de Cambios**: Si el usuario modifica cualquier valor, marca el material como sucio (`SetDirty`) para asegurar que Unity guarde los cambios en el disco.

## 3. Pseudocodigo
```text
Clase CascataShaderGUI (Extiende ShaderGUI)
    Variables Booleanas de Seccion (Anim, Waves, Colors...)

    Inicio Metodo OnGUI (editor, props)
        Si Grupo "Animation" expandido Entonces
            Mostrar Toggle "_EnableAnimation"
            Mostrar Slider "_TimeScale"
        Fin Grupo
        
        Si Grupo "Waves" expandido Entonces
            Mostrar Toggle "_EnableWaves"
            Mostrar Slider "_WaveAmplitude"
        Fin Grupo

        // Repetir para todas las categorías técnicas...
        
        Si hubo cambios Entonces
            MarcarMaterialComoModificado()
        Fin Si
    Fin Metodo
Fin Clase
```

## 4. Codigo
```csharp
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public class CascataShaderGUI : ShaderGUI
{
    bool _foldAnim = true, _foldWaves = true, _foldColors = true, _foldFoam = true;

    public override void OnGUI(MaterialEditor editor, MaterialProperty[] props)
    {
        Material mat = editor.target as Material;
        EditorGUI.BeginChangeCheck();

        _foldAnim = BeginSection(_foldAnim, "▶  Animation");
        if (_foldAnim)
        {
            Toggle(props, "_EnableAnimation", "Enable Animation");
            Prop(editor, props, "_TimeScale", "Time Scale");
        }
        EndSection();

        _foldWaves = BeginSection(_foldWaves, "▶  Waves");
        if (_foldWaves)
        {
            Toggle(props, "_EnableWaves", "Enable Waves");
            Prop(editor, props, "_WaveAmplitude", "Wave Amplitude");
        }
        EndSection();

        _foldColors = BeginSection(_foldColors, "▶  Colors");
        if (_foldColors)
        {
            Prop(editor, props, "_ColBase", "Base");
            Prop(editor, props, "_ColFoam", "Foam");
            Prop(editor, props, "_ColLight", "Light / Reflection");
        }
        EndSection();

        _foldFoam = BeginSection(_foldFoam, "▶  Foam");
        if (_foldFoam)
        {
            Prop(editor, props, "_FoamSpeedThreshold", "Speed Threshold");
            Prop(editor, props, "_FoamThreshold", "Shape Threshold");
        }
        EndSection();

        if (EditorGUI.EndChangeCheck())
            EditorUtility.SetDirty(mat);
    }

    static MaterialProperty Find(string name, MaterialProperty[] props) => FindProperty(name, props, false);

    static bool BeginSection(bool state, string label)
    {
        GUIStyle style = new GUIStyle(EditorStyles.foldoutHeader) { fontStyle = FontStyle.Bold };
        return EditorGUILayout.BeginFoldoutHeaderGroup(state, label, style);
    }

    static void EndSection() { EditorGUILayout.EndFoldoutHeaderGroup(); EditorGUILayout.Space(4); }

    static void Prop(MaterialEditor editor, MaterialProperty[] props, string name, string label)
    {
        var p = Find(name, props);
        if (p != null) editor.ShaderProperty(p, label);
    }

    static void Toggle(MaterialProperty[] props, string name, string label)
    {
        var p = Find(name, props);
        if (p == null) return;
        EditorGUI.BeginChangeCheck();
        bool val = EditorGUILayout.Toggle(label, p.floatValue > 0.5f);
        if (EditorGUI.EndChangeCheck()) p.floatValue = val ? 1f : 0f;
    }
}
#endif
```

## 5. Flowchart
```mermaid
graph TD
    A[Inspector de Material Seleccionado] --> B[CascataShaderGUI: OnGUI]
    B --> C[Dibujar Cabeceras de Sección]
    C --> D{¿Sección Expandida?}
    D -->|Si| E[Consultar Propiedades del Shader]
    E --> F[Mostrar Sliders/Toggles en Editor]
    D -->|No| G[Ocultar Propiedades]
    F --> H{¿Usuario Cambia Valor?}
    H -->|Si| I[Actualizar Propiedad y SetDirty]
    H -->|No| J[Fin GUI]
```

## 6. Hipervinculos
- [[WaterUI]]
- [[WaterSource]]
- [[ProceduralTerrainGenerator]]
