using UnityEngine;

[ExecuteAlways]
public class PreviewPose : MonoBehaviour
{
    public Animator animator;
    public string stateName;

    [Range(0,1)]
    public float normalizedTime = 0f;

    void Update()
    {
        if (!Application.isPlaying && animator != null)
        {
            animator.Play(stateName, 0, normalizedTime);
            animator.Update(0);
        }
    }
}
