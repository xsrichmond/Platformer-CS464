using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class FallZone : MonoBehaviour
{
    public GameEnd gameEnd;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            
            gameEnd.GameOver("FELL");
        }
        
    }
}
