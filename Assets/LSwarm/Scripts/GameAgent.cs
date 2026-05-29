using System;
using System.Collections.Generic;
using Extensions;
using LSwarm.Scripts.AStarPath.Grid;
using LSwarm.Scripts.RVO.src;
using UnityEngine;
using Random = System.Random;
using Vector2 = LSwarm.Scripts.RVO.src.Vector2;

namespace LSwarm.Scripts
{
    public class GameAgent : MonoBehaviour
    {
        public int id = -1;
        private readonly Random _mRandom = new Random();
        
        private List<Node> _aStarPath;
        private int _aStarIndex;
        
        private Vector3 _lastTargetPos;
        public Transform targetTransform;
        
        private VelocityLut velocityLut;
        
        public float reward = 0f;
            
        private void Start()
        {
            _lastTargetPos = targetTransform.transform.position;
            velocityLut = new VelocityLut(Simulator.Instance.maxSpeed);
            // AssignNewPath(); 
        }
       
        void Update()
        {
            SetPrefVelocity();
            SetPosition();
            // UpdateAStarPath();
        }
        
        private void SetPrefVelocity2()
        {
            Vector2 goalVector = _lastTargetPos.ToXZ() - Simulator.Instance.getAgentPosition(id);
            
            if (RVOMath.absSq(goalVector) > 1.0f)
            {
                goalVector = RVOMath.normalize(goalVector);
            }
            goalVector = ResolveDeadLock(goalVector);
            
            Simulator.Instance.SetAgentPrefVelocity(id, goalVector);
        }
        
        private void SetPrefVelocity()
        {
            Vector2 Vnew = Simulator.Instance.getAgentVelocity(id);
            Vector2 goalVector = _lastTargetPos.ToXZ() - Simulator.Instance.getAgentPosition(id);

            List<Vector2> filtered = FilterVelocities(goalVector, Vnew);
            Vector2 Vpref = RVOMath.absSq(goalVector) > 1.0f 
                ? RVOMath.normalize(goalVector) 
                : goalVector;
            
            Vpref = ResolveDeadLock(Vpref);

            Vector2 finalVelocity = Vpref;

            float bestScore = float.MaxValue;
            foreach (var v in filtered)
            {
                float score = RVOMath.absSq(v - Vpref);
                if (score < bestScore)
                {
                    bestScore = score;
                    finalVelocity = v;
                }
            }
 
            Simulator.Instance.SetAgentPrefVelocity(id, finalVelocity);
        }
        
        
        /*List<Vector2> FilterVelocities(Vector2 Vpref, Vector2 Vnew)
        {
            var valid = new List<Vector2>();

            foreach (var sample in velocityLut.Samples)
            {
                if (RVOMath.abs(sample - Vpref) <= RVOMath.abs(Vnew - Vpref))
                    valid.Add(sample);
            }

            return valid;
        }*/
        
        private List<Vector2> FilterVelocities(Vector2 Vpref, Vector2 Vnew)
        {
            var valid = new List<Vector2>();

            foreach (var sample in velocityLut.Samples)
            {
                bool closerToPref = RVOMath.abs(sample - Vpref) <= RVOMath.abs(Vnew - Vpref);
                bool satisfiesGsd = SatisfiesGsd(sample, Vpref);

                if (closerToPref && satisfiesGsd)
                    valid.Add(sample);
            }
            return valid;
        }
        private bool SatisfiesGsd(Vector2 velocity, Vector2 goalDirection, float minDotThreshold = 0.7f)
        {
            if (RVOMath.absSq(velocity) < 0.0001f)
                return false;

            Vector2 normalizedVelocity = RVOMath.normalize(velocity);
            Vector2 normalizedGoal = RVOMath.normalize(goalDirection);

            float dot = Vector2.Dot(normalizedVelocity, normalizedGoal);
            return dot >= minDotThreshold;
        }

        private Vector2 ResolveDeadLock(Vector2 goalVector)
        {
            float angle = (float) _mRandom.NextDouble()*2.0f*(float) Math.PI;
            float dist = (float) _mRandom.NextDouble()*0.0001f;
            goalVector += dist * new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle));
            return goalVector;
        }
        
        private void UpdateAStarPath()
        {
            // AssignNewPath();
          
            /*
            if (_aStarIndex >= _aStarPath.Count - 1)
                return;
            
            if (Vector3.Distance(transform.position, _lastTargetPos) < GameMainManager.ignoreAmountOfNewPath)
            {
                _aStarIndex++;
                _lastTargetPos = _aStarPath[_aStarIndex].WorldPosition;
            }
            */
            
            // _lastTargetPos = GameMainManager.targetPosition.transform.position;
        }

        private void SetPosition()
        {
            Vector2 pos = Simulator.Instance.getAgentPosition(id);
            Vector2 vel = Simulator.Instance.getAgentPrefVelocity(id);
            
            transform.position = new Vector3(pos.x(), transform.position.y, pos.y());
            
            if (Math.Abs(vel.x()) > 0.01f && Math.Abs(vel.y()) > 0.01f)
                transform.forward = new Vector3(vel.x(), 0, vel.y()).normalized;
        }

        /*public void AssignNewPath()
        {
            _aStarPath = GameMainManager.PathFinder.FindTargetPath(
                GetNodeFromPosition(transform.position),
                GetNodeFromPosition(targetTransform.position));
            if (_aStarPath != null && _aStarPath.Count != 0)
            {
                _lastTargetPos = _aStarPath[0].WorldPosition;
            }
        }*/
        
        public void OnDrawGizmos()
        {
            velocityLut.DrawSamples(transform);
            
            if(_aStarPath == null) return;

            foreach (var node in _aStarPath)
            {
                if (node == null) continue;
                
                Gizmos.color = Color.red;
                Gizmos.DrawSphere(node.WorldPosition, 0.5f);
            }
        }

        public Node GetNodeFromPosition(Vector3 position) => GameMainManager.OccupancyGrid.GetNodeFromPosition(position);

        public GameMainManager GameMainManager => GameMainManager.Instance;
    }
}