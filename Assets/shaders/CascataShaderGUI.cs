// CascataShaderGUI.cs
// Place inside any Editor folder in your Assets (e.g. Assets/Editor/).

#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public class CascataShaderGUI : ShaderGUI
{
    bool _foldAnim      = true;
    bool _foldWaves     = true;
    bool _foldTransform = true;
    bool _foldColors    = true;
    bool _foldShadows   = true;
    bool _foldFreqs     = false;
    bool _foldFoam      = true;
    bool _foldReflect   = true;

    public override void OnGUI(MaterialEditor editor, MaterialProperty[] props)
    {
        Material mat = editor.target as Material;
        EditorGUI.BeginChangeCheck();

        // ── Animation ─────────────────────────────────────────────────────────
        _foldAnim = BeginSection(_foldAnim, "▶  Animation");
        if (_foldAnim)
        {
            Toggle(props, "_EnableAnimation", "Enable Animation");
            Prop(editor, props, "_TimeScale", "Time Scale");
        }
        EndSection();

        // ── Waves ─────────────────────────────────────────────────────────────
        _foldWaves = BeginSection(_foldWaves, "▶  Waves");
        if (_foldWaves)
        {
            Toggle(props, "_EnableWaves", "Enable Waves");
            Prop(editor, props, "_WaveAmplitude", "Wave Amplitude");
        }
        EndSection();

        // ── Texture Transform ─────────────────────────────────────────────────
        _foldTransform = BeginSection(_foldTransform, "▶  Texture Transform");
        if (_foldTransform)
        {
            Prop(editor, props, "_TexTileX",    "Tile X  (horizontal repeat)");
            Prop(editor, props, "_TexTileY",    "Tile Y  (vertical repeat)");
            Prop(editor, props, "_TexOffsetX",  "Offset X");
            Prop(editor, props, "_TexOffsetY",  "Offset Y");
            Prop(editor, props, "_TexRotation", "Rotation (degrees)");
        }
        EndSection();

        // ── Colors ────────────────────────────────────────────────────────────
        _foldColors = BeginSection(_foldColors, "▶  Colors");
        if (_foldColors)
        {
            Prop(editor, props, "_ColBase",    "Base");
            Prop(editor, props, "_ColShadow1", "Shadow 1");
            Prop(editor, props, "_ColShadow2", "Shadow 2");
            Prop(editor, props, "_ColShadow3", "Shadow 3");
            Prop(editor, props, "_ColFoam",    "Foam");
            Prop(editor, props, "_ColLight",   "Light / Reflection");
            Prop(editor, props, "_ColSplash",  "Splash");
        }
        EndSection();

        // ── Shadow Thresholds ─────────────────────────────────────────────────
        _foldShadows = BeginSection(_foldShadows, "▶  Shadow Thresholds");
        if (_foldShadows)
        {
            Prop(editor, props, "_LightShadowThreshold", "Light Shadow");
            Prop(editor, props, "_MidShadowThreshold",   "Mid Shadow");
            Prop(editor, props, "_DarkShadowThreshold",  "Dark Shadow");
        }
        EndSection();

        // ── Noise Frequencies (collapsed by default) ──────────────────────────
        _foldFreqs = BeginSection(_foldFreqs, "▶  Noise Frequencies  (advanced)");
        if (_foldFreqs)
        {
            Prop(editor, props, "_NoiseFreq1", "Freq 1 – Light Shadow");
            Prop(editor, props, "_NoiseFreq2", "Freq 2 – Mid Shadow");
            Prop(editor, props, "_NoiseFreq3", "Freq 3 – Dark / Foam base");
            Prop(editor, props, "_NoiseFreq4", "Freq 4 – Foam Speed");
            Prop(editor, props, "_NoiseFreq5", "Freq 5 – Foam Low");
            Prop(editor, props, "_NoiseFreq6", "Freq 6 – Foam Shape");
            Prop(editor, props, "_NoiseFreq7", "Freq 7 – Splash");
            Prop(editor, props, "_BubbleFreq", "Bubble Frequency");
        }
        EndSection();

        // ── Foam ──────────────────────────────────────────────────────────────
        _foldFoam = BeginSection(_foldFoam, "▶  Foam");
        if (_foldFoam)
        {
            Prop(editor, props, "_FoamSpeedThreshold", "Speed Threshold");
            Prop(editor, props, "_FoamThreshold",      "Shape Threshold");
        }
        EndSection();

        // ── Reflections ───────────────────────────────────────────────────────
        _foldReflect = BeginSection(_foldReflect, "▶  Reflections");
        if (_foldReflect)
        {
            Prop(editor, props, "_MidReflectionY",  "Mid Reflection Y");
            Prop(editor, props, "_MidReflectionBW", "Mid Reflection Bandwidth");
            Prop(editor, props, "_TopReflectionY",  "Top Reflection Y");
            Prop(editor, props, "_TopReflectionBW", "Top Reflection Bandwidth");
        }
        EndSection();

        if (EditorGUI.EndChangeCheck())
            EditorUtility.SetDirty(mat);
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    static MaterialProperty Find(string name, MaterialProperty[] props)
        => FindProperty(name, props, false);

    static bool BeginSection(bool state, string label)
    {
        GUIStyle style = new GUIStyle(EditorStyles.foldoutHeader) { fontStyle = FontStyle.Bold };
        return EditorGUILayout.BeginFoldoutHeaderGroup(state, label, style);
    }

    static void EndSection()
    {
        EditorGUILayout.EndFoldoutHeaderGroup();
        EditorGUILayout.Space(4);
    }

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
