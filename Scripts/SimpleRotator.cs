using UnityEngine;

public class SimpleRotator : MonoBehaviour
{
    [Header("Rotation speed(X,Y,ZIt represents the direction of the three axes)")]
    // Default Z Axes turn every second 90 degrees
    public Vector3 rotationSpeed = new Vector3(0, 0, 90f); 

    void Update()
    {
        // Time.deltaTime Make sure the rotation speed is not affected by the computer frame rate，Extremely silky
        transform.Rotate(rotationSpeed * Time.deltaTime);
    }
}