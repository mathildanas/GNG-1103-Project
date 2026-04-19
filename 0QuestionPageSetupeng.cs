using System.Collections.Generic;
using UnityEngine.SceneManagement;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class QuestionSelectoreng : MonoBehaviour
{
    [System.Serializable]
    public class Question
    {
        public string QuestionText;
        public string Response1;
        public string Response2;
        public string Response3;
        public string CorrectResponse;
    }

    private List<Question> questions = new List<Question>();
    private List<int> askedQuestionIndices = new List<int>(); // To keep track of asked questions

    // UI Text components for displaying the question and responses
    [SerializeField]
    private Text questionText; // Text component for the question
    [SerializeField]
    private Text response1Text; // Text component for response 1
    [SerializeField]
    private Text response2Text; // Text component for response 2
    [SerializeField]
    private Text response3Text; // Text component for response 3

    // UI Text components for displaying XP and Level
    [SerializeField]
    private Text xpText; // Text component for displaying XP
    [SerializeField]
    private Text levelText; // Text component for displaying Level

    void Start()
    {
        
        LoadQuestions();
        SelectRandomQuestion();
        UpdateCharacterUI(); // Update the UI with character's XP and Level
    }

    void LoadQuestions()
    {
        string filePath = Path.Combine(Application.streamingAssetsPath, "Questions_"+ Character.Instance.Level+ "eng.csv");
        
        if (File.Exists(filePath))
        {
            string[] lines = File.ReadAllLines(filePath);
            Debug.Log("CSV file found. Number of lines: " + lines.Length); // Log the number of lines in the CSV

            for (int i = 1; i < lines.Length; i++) // Skip header
            {
                string[] parts = lines[i].Split(',');
                if (parts.Length == 5)
                {
                    Question question = new Question
                    {
                        QuestionText = parts[0],
                        Response1 = parts[1],
                        Response2 = parts[2],
                        Response3 = parts[3],
                        CorrectResponse = parts[4]
                    };
                    questions.Add(question);
                }
                else
                {
                    Debug.LogWarning("Line " + (i + 1) + " is not formatted correctly: " + lines[i]);
                }
            }

            // Log the number of questions loaded
            Debug.Log("Questions loaded: " + questions.Count);
        }
        else
        {
            Debug.LogError("CSV file not found at: " + filePath);
        }
    }

private int lastQuestionIndex = -1; // Variable to keep track of the last asked question index
void SelectRandomQuestion()
{
     if (questions.Count > 0)
    {
        // Check if all questions have been asked
        if (askedQuestionIndices.Count >= questions.Count)
        {
            Debug.Log("All questions have been asked.");
            return; // Exit if all questions have been asked
        }

        int randomIndex;
        do
        {
            randomIndex = Random.Range(0, questions.Count);
        } while (askedQuestionIndices.Contains(randomIndex) || randomIndex == lastQuestionIndex); // Ensure the question hasn't been asked and is not the same as the last one

        askedQuestionIndices.Add(randomIndex); // Mark this question as asked
        lastQuestionIndex = randomIndex; // Update the last asked question index
        Question selectedQuestion = questions[randomIndex];


        // Directly set the text of the UI Text components
        questionText.text = selectedQuestion.QuestionText;
        response1Text.text = selectedQuestion.Response1;
        response2Text.text = selectedQuestion.Response2;
        response3Text.text = selectedQuestion.Response3;
        GameManager.Instance.CorrectAnswer = selectedQuestion.CorrectResponse;

        Debug.Log("Question: " + selectedQuestion.QuestionText);
        Debug.Log("Response 1: " + selectedQuestion.Response1);
        Debug.Log("Response 2: " + selectedQuestion.Response2);
        Debug.Log("Response 3: " + selectedQuestion.Response3);
        Debug.Log("Correct Response: " + selectedQuestion.CorrectResponse);
    }
    else
    {
        Debug.LogError("No questions available.");
    }
}
    void UpdateCharacterUI()
    {
        if (Character.Instance != null)
        {
            // Set the text components to the character's XP and Level
            xpText.text = " " + Character.Instance.XP;
            levelText.text = " " + Character.Instance.Level;
        }
        else
        {
            Debug.LogError("Character instance is null. Make sure the Character is initialized.");
        }
    }
   
     // Function to check the answer based on the button pressed
    // Reference to the BowAndArrowMovement script attached to the arrow object
    public BowAndArrowMovement arrowMovementScript;

    // This function will be called when the button is clicked
    public void CheckButtonAnswer(Text buttonTextComponent)
    {
        // Check if the arrow is moving using the reference to BowAndArrowMovement
        if (arrowMovementScript.IsArrowMoving())
        {
            Debug.Log("Arrow is still moving. Please wait.");
            return; // Exit the method early if the arrow is still moving
        }

        // Get the currently displayed question
        if (askedQuestionIndices.Count > 0)
        {
            int lastQuestionIndex = askedQuestionIndices[askedQuestionIndices.Count - 1];
            Question currentQuestion = questions[lastQuestionIndex];

            // Get the text from the button's Text component
            string buttonText = buttonTextComponent.text;

            // Check if the button text matches the correct response
            if (buttonText == currentQuestion.CorrectResponse)
            {
                Scene currentScene = SceneManager.GetActiveScene();

                // Unload the current scene if it's not the same as the new scene
                if (currentScene.name != "GoodResponseScene")
                {
                    // Unload the current scene asynchronously
                    SceneManager.UnloadSceneAsync(currentScene);
                }

                // Load the new scene
                SceneManager.LoadScene("GoodResponseScene");
                Debug.Log("Correct answer!");
            }
            else
            { 
                // Changing scene for wrong answer
                Scene currentScene = SceneManager.GetActiveScene();
                // Unload the current scene if it's not the same as the new scene
                if (currentScene.name != "BadResponse")
                {
                    // Unload the current scene asynchronously
                    SceneManager.UnloadSceneAsync(currentScene);
                }
                // Load the new scene
                SceneManager.LoadScene("BadResponse");
                Debug.Log("Wrong answer!");
            }
        }
    }
}

