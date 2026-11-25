using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Ball : MonoBehaviour, IItem
{
    public void Collect()
    {
        SoundEffectManager.Play("Ball");
        Destroy(gameObject);
    }
    
   
}
