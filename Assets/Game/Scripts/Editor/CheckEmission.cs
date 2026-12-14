using UnityEditor;
using UnityEngine;

public class CheckEmission
{
    [MenuItem("Tools/Diagnostics/Check Selected Material Emission")]
    private static void Check()
    {
        Material material = Selection.activeObject as Material;

        if (material == null)
        {
            Debug.LogWarning("Selecciona un material en Project.");
            return;
        }

        Debug.Log($"Material: {material.name}");
        Debug.Log($"Shader: {material.shader.name}");
        Debug.Log($"Emission Property: {material.HasProperty("_EmissionColor")}");

        material.EnableKeyword("_EMISSION");
        EditorUtility.SetDirty(material);

        Debug.Log($"Emission Keyword: {material.IsKeywordEnabled("_EMISSION")}");

        if (material.HasProperty("_EmissionColor"))
        {
            Debug.Log($"Emission Color: {material.GetColor("_EmissionColor")}");
        }
    }
}
