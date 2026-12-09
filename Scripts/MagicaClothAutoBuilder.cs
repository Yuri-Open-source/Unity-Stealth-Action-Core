#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.IO;

public class MagicaClothBatchBuilder : EditorWindow
{
    private DefaultAsset sourceFolder; // Folders for original prefabricated
    private DefaultAsset targetFolder; // Synchronising folder

    [MenuItem("Tools/MagicaCloth/Batch Data Generation Console")]
    public static void ShowWindow()
    {
        GetWindow<MagicaClothBatchBuilder>("Magica Batch baking tool");
    }

    void OnGUI()
    {
        GUILayout.Space(10);
        EditorGUILayout.LabelField("Configure Processing Directory", EditorStyles.boldLabel);

        sourceFolder = (DefaultAsset)EditorGUILayout.ObjectField("1. Synchronising folder", sourceFolder, typeof(DefaultAsset), false);
        targetFolder = (DefaultAsset)EditorGUILayout.ObjectField("2. Destination Folder for Data Output", targetFolder, typeof(DefaultAsset), false);

        GUILayout.Space(20);

        GUI.backgroundColor = Color.green;
        if (GUILayout.Button("Start full automatic batch generation and binding", GUILayout.Height(40)))
        {
            if (sourceFolder == null || targetFolder == null)
            {
                EditorUtility.DisplayDialog("Error", "Dude，Could not close temporary folder: %s！", "Okay");
                return;
            }
            RunBatchProcess();
        }
        GUI.backgroundColor = Color.white;
    }

    private void RunBatchProcess()
    {
        string sourcePath = AssetDatabase.GetAssetPath(sourceFolder);
        string targetPath = AssetDatabase.GetAssetPath(targetFolder);

        string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { sourcePath });

        if (prefabGuids.Length == 0)
        {
            EditorUtility.DisplayDialog("Hint", "No prefabricated found in source folder Body！", "Okay");
            return;
        }

        int processedCount = 0;
        int total = prefabGuids.Length;

        try
        {
            for (int i = 0; i < total; i++)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(prefabGuids[i]);
                EditorUtility.DisplayProgressBar("Batch processing", $"Processing: {Path.GetFileName(assetPath)}", (float)i / total);

                GameObject prefabContents = PrefabUtility.LoadPrefabContents(assetPath);
                Component[] cloths = prefabContents.GetComponentsInChildren<Component>(true);
                bool isModified = false;

                foreach (Component c in cloths)
                {
                    if (c.GetType().Name == "MagicaCloth")
                    {
                        string prefabName = Path.GetFileNameWithoutExtension(assetPath);
                        string specificFolderPath = $"{targetPath}/{prefabName}";

                        // 1. Synchronising folder
                        if (!AssetDatabase.IsValidFolder(specificFolderPath))
                        {
                            AssetDatabase.CreateFolder(targetPath, prefabName);
                        }

                        // 2. Extract the original name of the current object (For example:："Sleeves")
                        string originalName = c.gameObject.name;
                        string dataFileName = $"{prefabName}_{originalName}_Data.asset";
                        string fullDataPath = $"{specificFolderPath}/{dataFileName}";

                        // 3. Secure creation of data assets
                        ScriptableObject clothData = AssetDatabase.LoadAssetAtPath<ScriptableObject>(fullDataPath);
                        if (clothData == null)
                        {
                            // 【Rehabilitation of core】MagicaCloth 2 Other Organiser PreBuildScriptableObject！
                            clothData = ScriptableObject.CreateInstance("MagicaCloth2.PreBuildScriptableObject");
                            
                            // Back up（Preventing extreme-version differences）
                            if (clothData == null) clothData = ScriptableObject.CreateInstance("MagicaCloth2.MagicaClothData");
                            if (clothData == null) clothData = ScriptableObject.CreateInstance("MagicaCloth.MagicaClothData");

                            if (clothData != null)
                            {
                                AssetDatabase.CreateAsset(clothData, fullDataPath);
                            }
                            else
                            {
                                Debug.LogError($"Could not initialise Bonobo MC2 Data class，Please check the plugin version！");
                                continue;
                            }
                        }

                        // 4. Smart search and bind slots
                        SerializedObject so = new SerializedObject(c);
                        so.Update();

                        SerializedProperty iterator = so.GetIterator();
                        bool enterChildren = true;
                        bool dataAssigned = false;
                        bool buildIdAssigned = false;

                        // All hidden and visible properties in depth through components
                        while (iterator.Next(enterChildren))
                        {
                            enterChildren = true;

                            // Search Object Slot（PreBuildData Box）
                            if (iterator.propertyType == SerializedPropertyType.ObjectReference)
                            {
                                string lowerName = iterator.name.ToLower();
                                if (lowerName.Contains("prebuild") || lowerName.Contains("clothdata"))
                                {
                                    if (iterator.objectReferenceValue != clothData)
                                    {
                                        iterator.objectReferenceValue = clothData;
                                        dataAssigned = true;
                                    }
                                }
                            }
                            // Search String Slot（BuildIDBox）
                            else if (iterator.propertyType == SerializedPropertyType.String)
                            {
                                string lowerName = iterator.name.ToLower();
                                if (lowerName == "buildid" || lowerName == "_buildid")
                                {
                                    // Perfectly inherit the original name！
                                    if (iterator.stringValue != originalName)
                                    {
                                        iterator.stringValue = originalName;
                                        buildIdAssigned = true;
                                    }
                                }
                            }
                        }

                        if (dataAssigned || buildIdAssigned)
                        {
                            so.ApplyModifiedProperties();
                            isModified = true;
                        }
                    }
                }

                // 5. Application and preservation of prefabricated modifications
                if (isModified)
                {
                    PrefabUtility.SaveAsPrefabAsset(prefabContents, assetPath);
                    processedCount++;
                }

                PrefabUtility.UnloadPrefabContents(prefabContents);
            }
        }
        finally
        {
            EditorUtility.ClearProgressBar();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        EditorUtility.DisplayDialog("Processing completed", $"Scan {total} Prefabricated。\n\nSuccessfully processed {processedCount} individual！\nBuildID Synced fully automatically to the original name of the object！\n\nCheck the target folder，Then we'll light it up Build Yeah！", "It's so comfortable");
    }
}
#endif