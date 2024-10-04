using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CollisionManager : MonoBehaviour
{
    public List<BallMovement> Balls;
    public List<Transform> Edges;
    public List<Transform> Holes;

    private Vector3 XLimits;
    private Vector3 ZLimits;

    private float _mass;
    private float _radius;
    
    public bool AnyBallMoving { get; set; }

    private void Start()
    {
        _mass = GameManager.Instance.BallsMass;
        _radius = GameManager.Instance.BallsRadius;

        InitEdges();
        
        InitBalls();

        AnyBallMoving = false;
    }

    private void Update()
    {
        int ballMoveCount = 0;
        foreach (BallMovement ball in Balls)
        {
            if (ball.IsMoving)
            {
                CheckCollisions(ball);
                ballMoveCount++;
            }
        }

        if (ballMoveCount > 0)
            AnyBallMoving = true;
        else
            AnyBallMoving = false;
        
    }

    private void InitEdges()
    {
        foreach (Transform edge in Edges)
        {
            if (edge.position.x == 0)
            {
                if (edge.position.z < 0)
                    ZLimits.x = edge.position.z + _radius;
                else
                    ZLimits.z = edge.position.z - _radius;
            }
            else
            {
                if (edge.position.x < 0)
                    XLimits.x = edge.position.x + _radius;
                else
                    XLimits.z = edge.position.x - _radius;
            }
        }
    }
    
    private void InitBalls()
    {
        foreach (BallMovement ball in Balls)
        {
            ball.Mass = _mass;
            ball.Radius = _radius;
            ball.BallTransform.localScale = new Vector3(_radius * 2, _radius * 2, _radius * 2);
        }
    }

    private void CheckCollisions(BallMovement movingBall)
    {
        CheckHoleCollisions(movingBall);
        
        CheckWallCollisions(movingBall);

        CheckBallCollision(movingBall);

        EmptyCollisionList(movingBall);
    }

    private void CheckHoleCollisions(BallMovement movingBall)
    {
        Vector3 checkPos = new Vector3(
            movingBall.BallTransform.position.x,
            0f,
            movingBall.BallTransform.position.y
        );

        foreach (Transform hole in Holes)
        {
            if ((checkPos - hole.position).magnitude <= 0.5f)
            {
                if (movingBall == GameManager.Instance.WhiteBall) return;
                
                DeleteBall(movingBall);
            }
        }
        
    }

    private void CheckWallCollisions(BallMovement movingBall)
    {
        if (movingBall.BallTransform.position.x < XLimits.x)
        {
            movingBall.BallTransform.position = new Vector3(
                XLimits.x + 0.01f, 
                movingBall.BallTransform.position.y, 
                movingBall.BallTransform.position.z
            );
            movingBall.XBounce();
        }

        if (movingBall.BallTransform.position.x > XLimits.z)
        {
            movingBall.BallTransform.position = new Vector3(
                XLimits.z - 0.01f, 
                movingBall.BallTransform.position.y, 
                movingBall.BallTransform.position.z
            );
            movingBall.XBounce();
        }

        if (movingBall.BallTransform.position.z < ZLimits.x)
        {
            movingBall.BallTransform.position = new Vector3(
                movingBall.BallTransform.position.x, 
                movingBall.BallTransform.position.y, 
                ZLimits.x + 0.01f
            );
            movingBall.ZBounce();
        }

        if (movingBall.BallTransform.position.z > ZLimits.z)
        {
            movingBall.BallTransform.position = new Vector3(
                movingBall.BallTransform.position.x, 
                movingBall.BallTransform.position.y, 
                ZLimits.z - 0.01f
            );
            movingBall.ZBounce();
        }
    }
    
    private void CheckBallCollision(BallMovement movingBall)
    {
        foreach (BallMovement ball in Balls)
        {
            if (ball.gameObject == movingBall.gameObject) continue;

            if ((movingBall.BallTransform.position - ball.BallTransform.position).magnitude <= _radius * 2f)
            {
                
                if (movingBall.CurrentBallsInCollision.Contains(ball)) return;
                
                ball.CurrentBallsInCollision.Add(movingBall);
                movingBall.CurrentBallsInCollision.Add(ball);
                
                movingBall.HandleBallCollision(ball);
            }
        }
    }

    private void EmptyCollisionList(BallMovement movingBall)
    {
        List<BallMovement> ballsToRemove = new List<BallMovement>();
        foreach (BallMovement ball in movingBall.CurrentBallsInCollision)
        {
            if ((movingBall.BallTransform.position - ball.BallTransform.position).magnitude > _radius * 2f)
            {
                ballsToRemove.Add(ball);
            }
        }

        foreach (BallMovement ball in ballsToRemove)
        {
            movingBall.CurrentBallsInCollision.Remove(ball);
            ball.CurrentBallsInCollision.Remove(movingBall);
        }
    }

    private void DeleteBall(BallMovement movingBall)
    {
        foreach (BallMovement ball in Balls)
        {
            if (ball.CurrentBallsInCollision.Contains(movingBall))
            {
                if (movingBall == ball) continue;
                ball.CurrentBallsInCollision.Remove(movingBall);
            }
        }

        Balls.Remove(movingBall);
        Destroy(movingBall.gameObject);
    }
}
