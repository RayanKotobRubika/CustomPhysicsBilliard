using System;
using System.Collections.Generic;
using UnityEngine;

public class BallMovement : MonoBehaviour
{
    [HideInInspector] public List<BallMovement> CurrentBallsInCollision;
    public float Mass { get; set; }
    public float Radius { get; set; }
    public Transform BallTransform { get; private set; }
    public Vector3 Speed { get; private set; }
    
    private float _restitution;

    private float _frictionDamping;
    private Vector3 _acceleration;
    private Vector3 _force;
    private float _time;

    private bool _isMoving;
    public bool IsMoving { get => _isMoving; }
    private bool _accelerationUpdated;

    private void Awake()
    {
        BallTransform = transform;
    }

    private void Start()
    {
        Speed = Vector3.zero;
        _frictionDamping = GameManager.Instance.FrictionDamping;
        _restitution = GameManager.Instance.Restitution;
        _isMoving = false;
    }

    private void Update()
    {
        if (_isMoving)
        {
            UpdatePosition();
        }
    }

    private void UpdatePosition()
    {
        Speed *= _frictionDamping;  
        transform.position += Speed * Time.deltaTime;

        if (Speed.magnitude < 0.05f) 
        {
            Speed = Vector3.zero;
            _isMoving = false;
        }
    }

    public void AddSpeed(Vector3 initialSpeed)
    {
        Speed = initialSpeed;
        _isMoving = true;
    }

    public void XBounce()
    {
        Speed = new Vector3(-Speed.x, 0, Speed.z) * _restitution;
    }

    public void ZBounce()
    {
        Speed = new Vector3(Speed.x, 0, -Speed.z) * _restitution;
    }
    
    public void HandleBallCollision(BallMovement hitBall)
    {
        Vector3 collisionNormal = (hitBall.transform.position - transform.position).normalized;
        float dotProduct = Vector3.Dot(Speed.normalized, collisionNormal);

        Vector3 hitSpeed = collisionNormal * (dotProduct * Speed.magnitude);

        hitBall.AddSpeed(hitSpeed);

        Speed -= hitSpeed * _restitution;
    }
}