using UnityEngine;
using UnityEngine.SceneManagement;

public class Win : MonoBehaviour
{
    public void buyWin()
    {
        if (Eggs.eggScore >= 30000 )
        {
            SceneManager.LoadScene(2);
        }
    }
}