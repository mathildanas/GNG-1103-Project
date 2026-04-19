using System.Collections.Generic;
using UnityEngine.SceneManagement;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class QuestionSelectorfr : MonoBehaviour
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
    private List<int> askedQuestionIndices = new List<int>();

    [SerializeField]
    private Text questionText;
    [SerializeField]
    private Text response1Text;
    [SerializeField]
    private Text response2Text;
    [SerializeField]
    private Text response3Text;

    [SerializeField]
    private Text xpText;
    [SerializeField]
    private Text levelText; 

    void Start()
    {
        
        LoadQuestions();
        SelectRandomQuestion();
        UpdateCharacterUI();
    }

    void LoadQuestions()
    {
        string filePath = Path.Combine(Application.streamingAssetsPath, "Question_" + Character.Instance.Level + ".csv");
        
        if (File.Exists(filePath))
        {
            string[] lines = File.ReadAllLines(filePath);
            Debug.Log("CSV file found. Number of lines: " + lines.Length); 

            for (int i = 1; i < lines.Length; i++) 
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

            Debug.Log("Questions loaded: " + questions.Count);
        }
        else
        {
            Debug.LogError("CSV file not found at: " + filePath);
        }
    }

private int lastQuestionIndex = -1; 
void SelectRandomQuestion()
{
     if (questions.Count > 0)
    {
 
        if (askedQuestionIndices.Count >= questions.Count)
        {
            Debug.Log("All questions have been asked.");
            return; 
        }

        int randomIndex;
        do
        {
            randomIndex = Random.Range(0, questions.Count);
        } while (askedQuestionIndices.Contains(randomIndex) || randomIndex == lastQuestionIndex);

        askedQuestionIndices.Add(randomIndex);
        lastQuestionIndex = randomIndex;
        Question selectedQuestion = questions[randomIndex];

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
            
            xpText.text = " " + Character.Instance.XP;
            levelText.text = " " + Character.Instance.Level;
        }
        else
        {
            Debug.LogError("Character instance is null. Make sure the Character is initialized.");
        }
    }
   
   public void CheckButtonAnswer(Text buttonTextComponent)
{
 
    if (askedQuestionIndices.Count > 0)
    {
        int lastQuestionIndex = askedQuestionIndices[askedQuestionIndices.Count - 1];
        Question currentQuestion = questions[lastQuestionIndex];

        string buttonText = buttonTextComponent.text;

        if (buttonText == currentQuestion.CorrectResponse)
        {
           Scene currentScene = SceneManager.GetActiveScene();

            if (currentScene.name != "GoodResponseScene")
            {
            SceneManager.UnloadSceneAsync(currentScene);
            }

            SceneManager.LoadScene("GoodResponseScene");
            Debug.Log("Correct answer!");
            
        }
        else
        { 
            Scene currentScene = SceneManager.GetActiveScene();
            if (currentScene.name != "BadResponse")
            {
            SceneManager.UnloadSceneAsync(currentScene);
            }
            SceneManager.LoadScene("BadResponse");
      
            Debug.Log("Wrong answer!");
        }
    }

}
}
