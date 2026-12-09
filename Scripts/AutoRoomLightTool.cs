using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class AutoRoomLightTool : EditorWindow
{
    [MenuItem("Tools/Indoor light automatic delivery tool")]
    public static void ShowWindow()
    {
        GetWindow<AutoRoomLightTool>("Indoor auto-lights");
    }

    private GameObject rootObject;
    private Color lightColor = new Color(1f, 0.75f, 0.45f); // Default sweet Japanese paper lantern warms yellow light
    private float lightIntensity = 3.0f;                    // Light strength
    private float lightRange = 8.0f;                        // Light range
    private bool enableShadows = true;                     // Whether to open a shadow（It's easy to get through walls，Suggested Open）

    private void OnGUI()
    {
        GUILayout.Space(10);
        GUILayout.Label("Japanese Box Court - Small indoor light source one-key batch layout", EditorStyles.boldLabel);
        GUILayout.Space(5);

        rootObject = (GameObject)EditorGUILayout.ObjectField("Map Root Node (Root)", rootObject, typeof(GameObject), true);

        GUILayout.Space(10);
        GUILayout.Label("💡 Light source parameter fine-tuning", EditorStyles.boldLabel);
        lightColor = EditorGUILayout.ColorField("Light Colour", lightColor);
        lightIntensity = EditorGUILayout.Slider("Light strength (Intensity)", lightIntensity, 0.1f, 10f);
        lightRange = EditorGUILayout.Slider("Light range (Range)", lightRange, 1f, 30f);
        enableShadows = EditorGUILayout.Toggle("Open Shadow (Shadows)", enableShadows);

        GUILayout.Space(20);

        if (GUILayout.Button("One-click generation/Refresh interior light", GUILayout.Height(35)))
        {
            if (rootObject == null)
            {
                EditorUtility.DisplayDialog("Hint", "Please drag to the parent point of the map！", "OK");
                return;
            }
            ExecuteLighting();
        }

        if (GUILayout.Button("Clear only all automatically generated lights", GUILayout.Height(25)))
        {
            if (rootObject != null) ClearOldLights();
        }
    }

    private void ExecuteLighting()
    {
        // 1. Clean up the old light that was generated last time，Prevent duplicate stacking
        ClearOldLights();

        Transform[] allChildren = rootObject.GetComponentsInChildren<Transform>(true);
        int lightCount = 0;

        Undo.RegisterCompleteObjectUndo(rootObject, "Auto Add Room Lights");

        foreach (Transform t in allChildren)
        {
            if (t == null) continue;
            GameObject obj = t.gameObject;
            string nameLower = obj.name.ToLower();

            // 2. Smart recognition room/Building Key
            if (nameLower.Contains("house") || nameLower.Contains("room") || nameLower.Contains("tenshu") ||
                nameLower.Contains("Atom") || nameLower.Contains("Building") ||
                nameLower.Contains("Home") || nameLower.Contains("Temple"))
            {
                // Exclusion of interference items on pure walls or foundations
                if (nameLower.Contains("wall") || nameLower.Contains("foundation") || nameLower.Contains("fence"))
                    continue;

                MeshRenderer renderer = obj.GetComponent<MeshRenderer>();

                // 3. Calculate the central point of the object（Priority use of grid centres，That's rightTransformBetter coordinates）
                Vector3 spawnPosition = renderer != null ? renderer.bounds.center : t.position;

                // 4. Create point light source objects
                GameObject lightGO = new GameObject("Room_AutoLight");
                lightGO.transform.position = spawnPosition;
                lightGO.transform.SetParent(t, true);

                // 5. Mount and Configure Light Component
                Light lightComponent = lightGO.AddComponent<Light>();
                lightComponent.type = LightType.Point;
                lightComponent.color = lightColor;
                lightComponent.intensity = lightIntensity;
                lightComponent.range = lightRange;

                if (enableShadows)
                {
                    lightComponent.shadows = LightShadows.Soft; // Default Soft Shadow，Keep the light from penetrating through the gang
                }
                else
                {
                    lightComponent.shadows = LightShadows.None;
                }

                Undo.RegisterCreatedObjectUndo(lightGO, "Create Room Light");
                lightCount++;
            }
        }

        EditorUtility.DisplayDialog("The light worked！", $"Successfully {lightCount} An indoor building with a heating light！", "Great");
    }

    private void ClearOldLights()
    {
        Transform[] allChildren = rootObject.GetComponentsInChildren<Transform>(true);
        List<GameObject> toDestroy = new List<GameObject>();

        foreach (Transform t in allChildren)
        {
            if (t != null && t.name == "Room_AutoLight")
            {
                toDestroy.Add(t.gameObject);
            }
        }

        foreach (var obj in toDestroy)
        {
            DestroyImmediate(obj);
        }
    }
}