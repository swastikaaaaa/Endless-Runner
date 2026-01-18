
using UnityEngine;
using UnityEngine.SceneManagement; 

public class gameManager : MonoBehaviour
{
    // Start is called before the first frame update
    bool gameHasEnded=false;
    public float RestartDelay=1f;
    public GameObject completeLevelUI;

    public void CompleteLevel()
    {
        completeLevelUI.SetActive(true);
        Invoke("LoadNextLevel",RestartDelay);
    }
   public void EndGame()
    {
        if (gameHasEnded == false)
        {
            gameHasEnded=true;
            //Debug.Log("game over");
            Invoke("Restrat",RestartDelay);
        }
    }
    public void Restrat()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        
    }
    public void LoadNextLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex +1);    
        
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
