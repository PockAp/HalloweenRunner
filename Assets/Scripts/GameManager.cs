using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public int hp = 2;
    public int maxhp = 2;
    public Image[] hpicons;
    private int candycorncount = 0;
    public Animator animatorcandycorn;
    public Sprite livered;
    public TextMeshProUGUI candycounttext;
    public Sprite liveoff;
    void Start()
    {
        UpdateCandyCountUI();
        DrawLives();
    }
    void Update()
    {
        
    }
    public void RecountHP(int value)
    {
        hp += value;
        if(hp > maxhp)
        {
            hp = maxhp;
        }
        Debug.Log("у нас " + hp + " здоровья");
        DrawLives();
        if(hp <= 0)
        {
            RestartScene();
        }
    }

    public void UpdateCandyCountUI()
    {
        candycounttext.text = candycorncount.ToString();
    }

    public void AddCandys(int value)
    {
        candycorncount += value;
        animatorcandycorn.SetTrigger("CollectingTrigger");
        UpdateCandyCountUI();
    }
    void DrawLives()
    {
        for(int i = 0; i < hpicons.Length; i++)
        {
            if(hp > i)
            {
                hpicons[i].sprite = livered;
            }
            else
            {
                hpicons[i].sprite = liveoff;
            }
        }
    }

    public void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
