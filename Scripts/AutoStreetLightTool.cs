using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class AutoStoneLanternTool : EditorWindow
{
    [MenuItem("Tools/Auto-launching tool for stone lanterns")]
    public static void ShowWindow()
    {
        GetWindow<AutoStoneLanternTool>("It's a pebble");
    }

    private GameObject rootObject;
    
    [Header("Light Foundation Settings")]
    private Color lightColor = new Color(1f, 0.65f, 0.3f);  // It's an orange-coloured fire
    private float lightIntensity = 2.0f;                    // It doesn't have to be too strong
    private float lightRange = 6.0f;                        // Shine around 6 The surface of rice
    private LightType lightType = LightType.Point;          // 🌟 Force default as point light source (Point)

    [Header("Position calibration")]
    // 🌟 Rock lanterns are usually short，Bring the lights up from the bottom 0.8 About rice，It's in the emptiness
    private Vector3 positionOffset = new Vector3(0f, 0.8f, 0f); 

    [Header("Render Settings")]
    private bool enableShadows = true;                     
    private LightmapBakeType bakeType = LightmapBakeType.Mixed; 

    private void OnGUI()
    {
        GUILayout.Space(10);
        GUILayout.Label("⛩️ Courtyard scene - Stone Lamp Cage Light Source One Series Set", EditorStyles.boldLabel);
        GUILayout.Space(5);

        rootObject = (GameObject)EditorGUILayout.ObjectField("Map Root Node (Root)", rootObject, typeof(GameObject), true);

        GUILayout.Space(10);
        GUILayout.Label("💡 Light source parameter fine-tuning", EditorStyles.boldLabel);
        lightType = (LightType)EditorGUILayout.EnumPopup("Light source type (Type)", lightType);
        lightColor = EditorGUILayout.ColorField("Light Colour", lightColor);
        lightIntensity = EditorGUILayout.Slider("Light strength (Intensity)", lightIntensity, 0.1f, 10f);
        lightRange = EditorGUILayout.Slider("Light range (Range)", lightRange, 1f, 30f);
        
        GUILayout.Space(10);
        GUILayout.Label("📍 Space Alignment", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("Hint: The anchor of the rock lantern model is usually in the bottom seat。Please adjust Y Axis，Lift the light up to the center of the rock。", MessageType.Info);
        positionOffset = EditorGUILayout.Vector3Field("Position Offset (Position Offset)", positionOffset);

        GUILayout.Space(10);
        GUILayout.Label("⚙️ Rendering and Performance", EditorStyles.boldLabel);
        enableShadows = EditorGUILayout.Toggle("Open Shadow (Shadows)", enableShadows);
        bakeType = (LightmapBakeType)EditorGUILayout.EnumPopup("Light Rendering Mode", bakeType);

        GUILayout.Space(20);
        
        if (GUILayout.Button("One-click generation/Shine the stone lights", GUILayout.Height(35)))
        {
            if (rootObject == null)
            {
                EditorUtility.DisplayDialog("Hint", "Please drag to the parent point of the map！", "OK");
                return;
            }
            ExecuteLighting();
        }

        if (GUILayout.Button("Clear only all automatically generated stone lights", GUILayout.Height(25)))
        {
            if (rootObject != null) ClearOldLights();
        }
    }

    private void ExecuteLighting()
    {
        ClearOldLights();

        Transform[] allChildren = rootObject.GetComponentsInChildren<Transform>(true);
        int lightCount = 0;

        Undo.RegisterCompleteObjectUndo(rootObject, "Auto Add Stone Lantern Lights");

        foreach (Transform t in allChildren)
        {
            if (t == null) continue;
            GameObject obj = t.gameObject;
            string nameLower = obj.name.ToLower();

            // 🌟 A key word for a rock lantern
            if (nameLower.Contains("lamp_a_01") || nameLower.Contains("toro") || 
                nameLower.Contains("Stonelights") || nameLower.Contains("The lantern") || nameLower.Contains("lantern"))
            {
                // If the model itself is an empty parent node，You can apply offsets directly to this node
                Vector3 spawnPosition = t.TransformPoint(positionOffset);

                GameObject lightGO = new GameObject("StoneLantern_AutoLight");
                lightGO.transform.position = spawnPosition;
                lightGO.transform.SetParent(t, true);

                Light lightComponent = lightGO.AddComponent<Light>();
                lightComponent.type = lightType;
                lightComponent.color = lightColor;
                lightComponent.intensity = lightIntensity;
                lightComponent.range = lightRange;
                lightComponent.lightmapBakeType = bakeType;
                
                // The shadow of the stone lantern is important，It allows the emptiness of stone to project a very good light on the ground
                lightComponent.shadows = enableShadows ? LightShadows.Soft : LightShadows.None;

                Undo.RegisterCreatedObjectUndo(lightGO, "Create Stone Lantern Light");
                lightCount++;
            }
        }

        EditorUtility.DisplayDialog("The light worked！", $"Successfully {lightCount} The rock lantern lit the fire！", "Great");
    }

    private void ClearOldLights()
    {
        Transform[] allChildren = rootObject.GetComponentsInChildren<Transform>(true);
        List<GameObject> toDestroy = new List<GameObject>();

        foreach (Transform t in allChildren)
        {
            if (t != null && t.name == "StoneLantern_AutoLight")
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