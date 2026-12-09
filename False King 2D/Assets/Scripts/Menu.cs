using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public void LoadFirstLevel()
    {
        SceneManager.LoadScene(1);
    }

    public void LoadMainMenu()
    {
        var session = FindObjectOfType<GameSession>();
        if (session != null)
        {
            Destroy(session.gameObject);
        }
        SceneManager.LoadScene(0);
        session.ResetValues();
    }
}
