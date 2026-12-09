using UnityEngine;
using System.Collections.Generic;

public class OutfitBoneSync : MonoBehaviour
{
    [Header("Bigger your master model Yuki Drag here")]
    public GameObject targetAvatar;

    // Internal structure：It's used to store the skeletal and role bones
    private struct BonePair
    {
        public Transform clothBone;       // The original bones on the clothes
        public Transform characterBone;   // The skeletal replicas of the main character
    }

    private List<BonePair> synchronizedBones = new List<BonePair>();
    private bool isInitialized = false;

    void Start()
    {
        InitializeBoneSync();
    }

    void InitializeBoneSync()
    {
        if (targetAvatar == null)
        {
            Debug.LogError($"[{name}] No target master model specified Target Avatar！");
            return;
        }

        // 1. Get Main Roles（LargeYuki）All the bones and the dictionaries（Search by Name）
        Transform[] targetBones = targetAvatar.GetComponentsInChildren<Transform>(true);
        Dictionary<string, Transform> targetBoneDict = new Dictionary<string, Transform>();
        foreach (Transform bone in targetBones)
        {
            if (!targetBoneDict.ContainsKey(bone.name))
            {
                targetBoneDict.Add(bone.name, bone);
            }
        }

        // 2. Retrieving all original bones under current clothing nodes
        Transform[] clothBones = GetComponentsInChildren<Transform>(true);
        synchronizedBones.Clear();

        // 3. Automatically match skeletal
        foreach (Transform cBone in clothBones)
        {
            // Excludes the root node itself and objects with grid renderings mounted
            if (cBone == this.transform || cBone.GetComponent<SkinnedMeshRenderer>() != null) 
                continue;

            if (targetBoneDict.TryGetValue(cBone.name, out Transform mBone))
            {
                synchronizedBones.Add(new BonePair { clothBone = cBone, characterBone = mBone });
            }
        }

        Debug.Log($"🎉 [OutfitBoneSync] It's working {synchronizedBones.Count} Root to bone！");
        isInitialized = true;
    }

    // Use LateUpdate Make sure that after the main role is played animated，The bones of the clothes are in the same frame，Never shake
    void LateUpdate()
    {
        if (!isInitialized) return;

        int count = synchronizedBones.Count;
        for (int i = 0; i < count; i++)
        {
            BonePair pair = synchronizedBones[i];
            if (pair.clothBone != null && pair.characterBone != null)
            {
                // Let the original bones of the clothes，Forced synchronisation of each frameYukiWorld coordinates and rotation of bones
                pair.clothBone.position = pair.characterBone.position;
                pair.clothBone.rotation = pair.characterBone.rotation;
            }
        }
    }
}