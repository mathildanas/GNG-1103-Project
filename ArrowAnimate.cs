using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BowAndArrowMovement : MonoBehaviour
{
    public float moveSpeed = 50000f;  // Base move speed (adjust as necessary)
    public RectTransform targetImageA;
    public RectTransform targetImageB;
    public RectTransform targetImageC; // The image we want the arrow to move to on the canvas

    private bool isArrowMoving = false; // Flag to track if the arrow is moving

    // This method can now be called directly in the Inspector
    public void MoveArrowToTargetA()
    {
        // Check if the arrow is already moving. If it is, we do not allow it to move again.
        if (!isArrowMoving)
        {
            // Set the flag to true to indicate the arrow is moving
            isArrowMoving = true;


            // Start the movement of the arrow towards the target image position
            StartCoroutine(MoveArrowToTargetCoroutineA());
        }
    }

    public void MoveArrowToTargetB()
    {
        // Check if the arrow is already moving. If it is, we do not allow it to move again.
        if (!isArrowMoving)
        {
            // Set the flag to true to indicate the arrow is moving
            isArrowMoving = true;

    

            // Start the movement of the arrow towards the target image position
            StartCoroutine(MoveArrowToTargetCoroutineB());
        }
    }

    public void MoveArrowToTargetC()
    {
        // Check if the arrow is already moving. If it is, we do not allow it to move again.
        if (!isArrowMoving)
        {
            // Set the flag to true to indicate the arrow is moving
            isArrowMoving = true;

            // Start the movement of the arrow towards the target image position
            StartCoroutine(MoveArrowToTargetCoroutineC());
        }
    }

    // Coroutine to move the arrow to the target position on the canvas
    private IEnumerator MoveArrowToTargetCoroutineA()
    {
        // Get the target position in world space from the RectTransform
        Vector3 targetWorldPosition = targetImageA.position;

        // Adjust speed based on the scale of the object
        float scaleFactor = Mathf.Max(transform.localScale.x, transform.localScale.y, transform.localScale.z);
        float adjustedMoveSpeed = moveSpeed / scaleFactor;  // Adjust speed based on scale

        // Define the offset from the target position (2.925 units on the x-axis and 4.32 units on the y-axis)
        Vector3 targetOffset = new Vector3(2.925f, 4.32f, 0f);

        // Calculate the target position with the offset
        Vector3 targetFinalPosition = targetWorldPosition + targetOffset;

        // Continuously move the arrow towards the target position with the specified offset
        while (Vector3.Distance(transform.position, targetFinalPosition) > 0.01f)  // Small threshold to stop
        {
            // Move the arrow towards the target position at the adjusted speed
            transform.position = Vector3.MoveTowards(transform.position, targetFinalPosition, adjustedMoveSpeed * Time.deltaTime);

            // Yield until the next frame
            yield return null;
        }

        // Ensure the arrow is exactly at the target position after the movement ends
        transform.position = targetFinalPosition;

        // Set the flag back to false to indicate the arrow has finished moving
        isArrowMoving = false;
    }

    private IEnumerator MoveArrowToTargetCoroutineB()
    {
        // Get the target position in world space from the RectTransform
        Vector3 targetWorldPosition = targetImageB.position;

        // Adjust speed based on the scale of the object
        float scaleFactor = Mathf.Max(transform.localScale.x, transform.localScale.y, transform.localScale.z);
        float adjustedMoveSpeed = moveSpeed / scaleFactor;  // Adjust speed based on scale

        // Define the offset from the target position (2.925 units on the x-axis and 4.32 units on the y-axis)
        Vector3 targetOffset = new Vector3(2.925f, 4.32f, 0f);

        // Calculate the target position with the offset
        Vector3 targetFinalPosition = targetWorldPosition + targetOffset;

        // Continuously move the arrow towards the target position with the specified offset
        while (Vector3.Distance(transform.position, targetFinalPosition) > 0.01f)  // Small threshold to stop
        {
            // Move the arrow towards the target position at the adjusted speed
            transform.position = Vector3.MoveTowards(transform.position, targetFinalPosition, adjustedMoveSpeed * Time.deltaTime);

            // Yield until the next frame
            yield return null;
        }

        // Ensure the arrow is exactly at the target position after the movement ends
        transform.position = targetFinalPosition;

        // Set the flag back to false to indicate the arrow has finished moving
        isArrowMoving = false;
    }

    private IEnumerator MoveArrowToTargetCoroutineC()
    {
        // Get the target position in world space from the RectTransform
        Vector3 targetWorldPosition = targetImageC.position;

        // Adjust speed based on the scale of the object
        float scaleFactor = Mathf.Max(transform.localScale.x, transform.localScale.y, transform.localScale.z);
        float adjustedMoveSpeed = moveSpeed / scaleFactor;  // Adjust speed based on scale

        // Define the offset from the target position (2.925 units on the x-axis and 4.32 units on the y-axis)
        Vector3 targetOffset = new Vector3(2.925f, 4.32f, 0f);

        // Calculate the target position with the offset
        Vector3 targetFinalPosition = targetWorldPosition + targetOffset;

        // Continuously move the arrow towards the target position with the specified offset
        while (Vector3.Distance(transform.position, targetFinalPosition) > 0.01f)  // Small threshold to stop
        {
            // Move the arrow towards the target position at the adjusted speed
            transform.position = Vector3.MoveTowards(transform.position, targetFinalPosition, adjustedMoveSpeed * Time.deltaTime);

            // Yield until the next frame
            yield return null;
        }

        // Ensure the arrow is exactly at the target position after the movement ends
        transform.position = targetFinalPosition;

        // Set the flag back to false to indicate the arrow has finished moving
        isArrowMoving = false;
    }

    // Getter method to check if the arrow is moving
    public bool IsArrowMoving()
    {
        return isArrowMoving;
    }
}