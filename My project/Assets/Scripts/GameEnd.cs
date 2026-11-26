using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Unity.Cinemachine;
using TMPro;

public class GameEnd : MonoBehaviour
{
    public GameObject gameOverPanel;
    public CinemachineCamera virtualCamera;
    public PlayerMovement player;
    public TMP_Text causeText;

    [Header("Timer")]
    public float timeLimit = 300f;

    private float timeRemaining;
    private bool isGameOver;

    private void Start()
    {
        timeRemaining = timeLimit;
    }

    private void Update()
    {
        if (isGameOver) return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0f)
        {
            GameOver("RAN OUT OF TIME");
        }
    }
    public void GameOver(string cause)
    {
        if (isGameOver) return; 
        isGameOver = true;

        SoundEffectManager.Play("GameEnd");
        causeText.text = "YOU " + cause;
        virtualCamera.Follow = null;
        player.enabled = false;
        gameOverPanel.SetActive(true);
        var rb = player.GetComponent<Rigidbody2D>();
        rb.linearDamping = 1f;
    }
    public void StopTimer()
    {
        isGameOver = true;
    }
    public void Retry()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}