using UnityEngine;
using UnityEngine.UI;

public class ResponseHandler : MonoBehaviour
{
    // Reference to the correct response text
    private string correctResponse;

    // Method to set the correct response (call this when you load a question)
    public void SetCorrectResponse(string response)
    {
        correctResponse = response;
    }

    // Method to handle button click
    public void OnResponseButtonClick(Button clickedButton)
    {
        // Get the text of the clicked button
        string selectedResponse = clickedButton.GetComponentInChildren<Text>().text;

        // Check if the selected response is correct
        if (selectedResponse == correctResponse)
        {
            Debug.Log("Correct Response!");
            // Handle correct response logic (e.g., increase score, load next question, etc.)
        }
        else
        {
            Debug.Log("Incorrect Response!");
            // Handle incorrect response logic (e.g., show feedback, reduce score, etc.)
        }
    }
}