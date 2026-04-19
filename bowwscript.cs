using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bowScript : MonoBehaviour
{
    // This will be the direction the bow is facing
    public Vector2 direction;

    // Reference to the target RectTransforms (target images A, B, and C)
    public RectTransform targetImageAa;
    public RectTransform targetImageBb;
    public RectTransform targetImageCc;

    // Start is called before the first frame update
    void Start()
    {
        // Initialize any necessary components here
    }

    // Method for setting bow direction to face Target A
    public void PointAtTargetA()
    {
        PointAtTarget(targetImageAa);
    }

    // Method for setting bow direction to face Target B
    public void PointAtTargetB()
    {
        PointAtTarget(targetImageBb);
    }

    // Method for setting bow direction to face Target C
    public void PointAtTargetC()
    {
        PointAtTarget(targetImageCc);
    }

    // General method for setting bow direction to face any given target
    private void PointAtTarget(RectTransform target)
    {
        // Ensure that the target is set
        if (target != null)
        {
            // Calculate the direction from the bow to the target
            Vector2 directionToTarget = target.position - transform.position;

            // Normalize the direction to have unit length
            directionToTarget.Normalize();

            // Set the bow's direction to the calculated direction
            direction = directionToTarget;

            // Rotate the bow to face the target
            FaceTarget();
        }
        else
        {
            Debug.LogWarning("Target Transform not assigned!");
        }
    }

    // Method to make the bow face the given direction
    private void FaceTarget()
    {
        // Rotate the bow to face the target's direction
        transform.right = direction;
    }
}