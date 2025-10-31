using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartBtn : MonoBehaviour
{
    public float animationwaittime = 5f;
    void Start()
    {
        gameObject.SetActive(false);
        Invoke("EnabledStartBtn", animationwaittime);
    }


    void EnabledStartBtn()
    {
        gameObject.SetActive(true);
    }

    public void LoadMainGame()
    {
        SceneManager.LoadScene(1);
    }
}
