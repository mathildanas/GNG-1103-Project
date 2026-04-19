using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CorrAns : MonoBehaviour
{
   
    public void OnContinueButtonClicked()
    {
      
        Character.Instance.AddXP(10);

     
        if (Character.Instance.Level != Character.Instance.PreviousLevel)
        {
            
            switch (Character.Instance.Level)
            {
                case 1:
                    SceneManager.LoadScene("Level1");
                    break;
                case 2:
                    SceneManager.LoadScene("Level2");
                    break;
                case 3:
                    SceneManager.LoadScene("Level3");
                    break;
                case 4:
                    SceneManager.LoadScene("Level4");
                    break;
                case 5:
                    SceneManager.LoadScene("CompletedPage");
                    break;
          
                default:
                    break;
            }
        }
        else
        {
            
            SceneManager.LoadScene(Character.Instance.Level+ "QuestionScene");
            Debug.Log("Level has not changed, staying on the current scene.");
        }
    }
}