using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using System;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public List<Tank> tanks; //a renseigner
    private List<Tank> aliveTanks;
    

    [SerializeField] private GameObject restartButton;

    void Start()
    {
        instance = this;
        OnMapLoad(); //temporary to test
    }

    public void OnMapLoad()
    {
        aliveTanks = tanks;
    }

    public void PlayerDied(GameObject deadTank)
    {
        Tank scriptDeadTank = deadTank.GetComponent<Tank>();
        tanks.Remove(scriptDeadTank);
        if(tanks.Count == 1)
        {
            EndOfGame(tanks[0]);
        }

        ///TESTING///
        try
        {
            deadTank.GetComponent<ProtoNPC>().enabled = false;
        }
        catch
        {
            deadTank.GetComponent<TankController>().enabled = false;
        }
    }

    public void EndOfGame(Tank winningTank)
    {
        winningTank.roundWon++;
        Debug.Log(winningTank.player + "win, score : " + winningTank.roundWon);
        restartButton.SetActive(true);
    }

    public void RestartGame()
    {
        ///TEMPORAIRE///
        SceneManager.LoadScene("PhysicDev");
    }
}
