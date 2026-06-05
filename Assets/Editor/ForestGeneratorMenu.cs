using UnityEditor;
using UnityEngine;

public static class ForestGeneratorMenu
{
    [MenuItem("Tools/MiniDiablo/Create Forest Generator")]
    public static void CreateForestGenerator()
    {
        GameObject generatorObject = new GameObject("ForestGenerator");
        ForestGenerator generator = generatorObject.AddComponent<ForestGenerator>();
        generator.FitAreaToScianaWalls();
        generator.GenerateForest();

        Selection.activeGameObject = generatorObject;
        Undo.RegisterCreatedObjectUndo(generatorObject, "Create Forest Generator");
    }
}
