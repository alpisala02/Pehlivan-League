using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : Singleton<GameManager>
{
    public List<Enemy> Enemies;
    public int enemyIndex = 0;
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    public void EndGame()
    {
        SceneManager.LoadScene("EndScreen");
    }
}
