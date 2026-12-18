using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using System;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public List<Tank> tanks; //all players
    private List<Tank> aliveTanks;
    [SerializeField] private GameObject canvasButton; //disable joysticks canvas
    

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
        tanks.Remove(scriptDeadTank); //keep count of alive players
        if(tanks.Count == 1)
        {
            EndOfGame(tanks[0]);
        }

        //Disable controller for player and NPC
        try
        {
            deadTank.GetComponent<ProtoNPC>().enabled = false;
        }
        catch
        {
            deadTank.GetComponent<TankController>().enabled = false;
            canvasButton.SetActive(false);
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
        ///TEMP///
        SceneManager.LoadScene("PhysicDev");
    }
}
