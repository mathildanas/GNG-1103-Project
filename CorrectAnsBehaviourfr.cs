using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CorrAnsfr : MonoBehaviour
{
   
    public void OnContinueButtonClicked()
    {
      
        Character.Instance.AddXP(10);

     
        if (Character.Instance.Level != Character.Instance.PreviousLevel)
        {
            
            switch (Character.Instance.Level)
            {
                case 1:
                    SceneManager.LoadScene("Level1fr");
                    break;
                case 2:
                    SceneManager.LoadScene("Level2fr");
                    break;
                case 3:
                    SceneManager.LoadScene("Level3fr");
                    break;
                case 4:
                    SceneManager.LoadScene("Level4fr");
                    break;
                case 5:
                    SceneManager.LoadScene("CompletedPagefr");
                    break;
          
                default:
                    break;
            }
        }
        else
        {
            
            SceneManager.LoadScene(Character.Instance.Level+ "QuestionScenefr");
            Debug.Log("Level has not changed, staying on the current scene.");
        }
    }
}