using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class ResponseDisplayfr : MonoBehaviour
{
    public Text badResponseText;

    void Start()
    {
        
        badResponseText.text = GameManager.Instance.CorrectAnswer;
    }

     public void OnContinueButtonClickedbad()
    {
  
        SceneManager.LoadScene(Character.Instance.Level+ "QuestionScenefr");
        Debug.Log("Level has not changed, staying on the current scene.");
        
    }
}
