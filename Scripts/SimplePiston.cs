using UnityEngine;

public class SimplePiston : MonoBehaviour
{
    [Header("Movement Direction (1Other Organiser，0Representatives Close)")]
    public Vector3 moveAxis = new Vector3(0, 0, 1); // Default Row Z Axis Plugin

    [Header("Motion frequency (How fast is it?)")]
    public float speed = 5f; 

    [Header("Motion range (How far out?)")]
    public float distance = 0.5f; 

    private Vector3 startPos;

    void Start()
    {
        // Record the initial position of the machine as soon as it starts
        startPos = transform.localPosition;
    }

    void Update()
    {
        // Core Formula：Initial Location + Orientation * Sinewave(Time * Speed) * Distance
        transform.localPosition = startPos + moveAxis * Mathf.Sin(Time.time * speed) * distance;
    }
}