using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; } = null;
    
    [Header("General Parameters")]
    public float CueStrength = 50f;
    public float BallsRadius = 0.5f;
    public float BallsMass = 0.7f;
    
    [Header("Physics")]
    public float FrictionDamping = 0.98f;
    public float Restitution = 1f;

    [Header("Scene")] 
    public Camera MainCamera;
    public BallMovement WhiteBall;
    public CollisionManager CurrentCollisionManager;

    public bool InputActivated { get; set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        else
        {
            Instance = this;
        }

        DontDestroyOnLoad(this.gameObject);
    }

    private void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        if (InputActivated && !CurrentCollisionManager.AnyBallMoving)
        {
            SendWhiteBall();
        }
        
        InputActivated = false;
    }

    private void SendWhiteBall()
    {
        Vector3 cameraPos = MainCamera.transform.position;
        
        Vector3 forceVector = WhiteBall.transform.position - cameraPos;
        forceVector.y = 0f;
        
        WhiteBall.AddSpeed(forceVector.normalized * CueStrength);
    }
}
