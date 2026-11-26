using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Unity.Cinemachine;

public class GameWin : MonoBehaviour

{
    public GameObject gameWinPanel;
    public CinemachineCamera virtualCamera;
    public PlayerMovement player;
    public GameEnd gameEnd;
    private bool isGameOver;

    public void YouWon()
    {
        SoundEffectManager.Play("GameWin");
        gameEnd.StopTimer();
        virtualCamera.Follow = null;
        player.enabled = false;
        gameWinPanel.SetActive(true);
        player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
    }

   
    public void Restart()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

}
