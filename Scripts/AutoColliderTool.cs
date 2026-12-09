using UnityEngine;
using UnityEditor;

public class AutoColliderTool : EditorWindow
{
    [MenuItem("Tools/Map Physical Collapse Automatic Identification Launch")]
    public static void ShowWindow()
    {
        GetWindow<AutoColliderTool>("Collision Automation Tool");
    }

    private GameObject rootObject;

    private void OnGUI()
    {
        GUILayout.Space(10);
        GUILayout.Label("Japanese box court map - Collision Body Automatic Identification Emplacement Tool (The perfect version)", EditorStyles.boldLabel);
        GUILayout.Space(5);

        rootObject = (GameObject)EditorGUILayout.ObjectField("Map Root Node (Root)", rootObject, typeof(GameObject), true);

        GUILayout.Space(15);
        if (GUILayout.Button("One key to identify and place physical collisions", GUILayout.Height(40)))
        {
            if (rootObject == null)
            {
                EditorUtility.DisplayDialog("Hint", "Please go firstHierarchyDrag to the parent point of the map（Like what?：Game Map）", "OK");
                return;
            }
            ExecuteSetup();
        }
    }

    private void ExecuteSetup()
    {
        Transform[] allChildren = rootObject.GetComponentsInChildren<Transform>(true);

        int meshColliderCount = 0;
        int treeColliderCount = 0;
        int lampColliderCount = 0;
        int skippedCount = 0;

        Undo.RegisterCompleteObjectUndo(rootObject, "Auto Add Colliders");

        foreach (Transform t in allChildren)
        {
            GameObject obj = t.gameObject;
            string nameLower = obj.name.ToLower();

            // 🌟 Core Breakout 1：If it's inside a cherry tree or a street lamp, LOD Sub-matter（Like LOD_0），Skip，No more collisions
            bool isLodChild = nameLower.Contains("lod");
            if (!isLodChild && t.parent != null)
            {
                string pName = t.parent.name.ToLower();
                if (pName.Contains("sakura") || pName.Contains("tree") || pName.Contains("Tree") ||
                    pName.Contains("lamp") || pName.Contains("Lights"))
                {
                    isLodChild = true;
                }
            }
            if (isLodChild) continue;

            // First, clean up the old collage
            Collider[] oldColliders = obj.GetComponents<Collider>();
            foreach (var oldC in oldColliders)
            {
                DestroyImmediate(oldC);
            }

            // ==================== Intelligence Identification Core Radar ====================

            // 🌲 Policy A：Precisely capture the cherry tree LOD Root
            if (nameLower.Contains("sakura") || nameLower.Contains("tree") || nameLower.Contains("Tree"))
            {
                CapsuleCollider cc = obj.AddComponent<CapsuleCollider>();
                cc.center = new Vector3(0f, 1.5f, 0f);
                cc.radius = 0.25f;
                cc.height = 3.0f;

                treeColliderCount++;
                continue;
            }

            // 🏮 Policy B：Precisely capture the light/Stone lantern LOD Root (Case Full Perception Error)
            if (nameLower.Contains("lamp") || nameLower.Contains("Lights"))
            {
                // The lanterns use a block collide，More like the bottom seat
                BoxCollider bc = obj.AddComponent<BoxCollider>();

                // 【Default Initial Size】Centre Up 1 Rice，High 2 Rice，It's a big deal 0.6 Rice。
                bc.center = new Vector3(0f, 1.0f, 0f);
                bc.size = new Vector3(0.6f, 2.0f, 0.6f);

                // Focus：Turn the light still，And then when you're baked, you can shine directly around！
                GameObjectUtility.SetStaticEditorFlags(obj, StaticEditorFlags.ContributeGI | StaticEditorFlags.OccluderStatic);

                lampColliderCount++;
                continue;
            }

            // 3. Remaining buildings and ground（You have to have a grid filter to have the meaning of a grid collide）
            MeshFilter mf = obj.GetComponent<MeshFilter>();
            if (mf == null) continue;

            // 🛣️ Policy C：Identification of ground、Road、Step、Slope、The porch
            if (nameLower.Contains("road") || nameLower.Contains("ground") || nameLower.Contains("Road") ||
                nameLower.Contains("stairs") || nameLower.Contains("slope") || nameLower.Contains("Poe") ||
                nameLower.Contains("veranda") || nameLower.Contains("ground_out") || nameLower.Contains("Province") ||
                nameLower.Contains("BDSM") || nameLower.Contains("The porch"))
            {
                MeshCollider mc = obj.AddComponent<MeshCollider>();
                mc.convex = false;

                GameObjectUtility.SetStaticEditorFlags(obj, StaticEditorFlags.ContributeGI | StaticEditorFlags.OccluderStatic);
                meshColliderCount++;
            }
            // 🏯 Policy D：Identify the Heavenly Guard、Wall、Housing、Fence、Window、Rooftop、The subject of the dungeon
            else if (nameLower.Contains("wall") || nameLower.Contains("cube") || nameLower.Contains("yagura") ||
                     nameLower.Contains("tenshu") || nameLower.Contains("fance") || nameLower.Contains("fence") ||
                     nameLower.Contains("window") || nameLower.Contains("dungeon") || nameLower.Contains("roof") ||
                     nameLower.Contains("board") || nameLower.Contains("room") || nameLower.Contains("Atom") ||
                     nameLower.Contains("Building") || nameLower.Contains("Prison") || nameLower.Contains("Wall"))
            {
                MeshCollider mc = obj.AddComponent<MeshCollider>();

                GameObjectUtility.SetStaticEditorFlags(obj, StaticEditorFlags.ContributeGI | StaticEditorFlags.OccluderStatic);
                meshColliderCount++;
            }
            else
            {
                skippedCount++;
            }
        }

        // Battery feedback
        EditorUtility.DisplayDialog("It's done！",
            $"Physical collisions are complete！\n\n" +
            $"🛣️ Ground/Construction (MeshCollider): {meshColliderCount} individual\n" +
            $"🌲 Sakura root (CapsuleCollider): {treeColliderCount} individual\n" +
            $"🏮 Roadlights/Stonelights (BoxCollider): {lampColliderCount} individual\n" +
            $"⚠️ Skipped Unidentified Object: {skippedCount} individual",
            "Invincible，Take off！");
    }
}