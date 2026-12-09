using UnityEngine;

public class ClothRemapper : MonoBehaviour
{
    [Header("The main model Root Bones dragged here")]
    public Transform targetRoot; 

    [ContextMenu("Redirect the bones")]
    public void RemapBones()
    {
        SkinnedMeshRenderer clothRenderer = GetComponent<SkinnedMeshRenderer>();
        if (clothRenderer == null || targetRoot == null) return;

        // Look for all bones with the same name on the main model
        Transform[] newBones = new Transform[clothRenderer.bones.Length];
        for (int i = 0; i < clothRenderer.bones.Length; i++)
        {
            string boneName = clothRenderer.bones[i].name;
            newBones[i] = FindChildByName(targetRoot, boneName);
        }

        clothRenderer.bones = newBones;

        // Rematch the bones
        if (clothRenderer.rootBone != null)
        {
            clothRenderer.rootBone = FindChildByName(targetRoot, clothRenderer.rootBone.name);
        }

        Debug.Log($"{gameObject.name} The bones have been successfully redirected to the main model！");
    }

    private Transform FindChildByName(Transform parent, string targetName)
    {
        if (parent.name == targetName) return parent;
        foreach (Transform child in parent)
        {
            Transform result = FindChildByName(child, targetName);
            if (result != null) return result;
        }
        return null;
    }
}