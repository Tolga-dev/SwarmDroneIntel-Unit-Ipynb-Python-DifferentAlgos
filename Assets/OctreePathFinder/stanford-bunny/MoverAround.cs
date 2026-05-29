using System.Collections;
using System.Collections.Generic;
using OctreeLearning;
using UnityEngine;

namespace OctreePathFinder.stanford_bunny
{
    public class MoverAround : MonoBehaviour
    {
        public float moveSpeed = 2f;
        private Queue<Vector3> _pathPositions = new Queue<Vector3>();
        private bool _isMoving = false;

        public void SetPath(List<OcTreeNode> path)
        {
            _pathPositions.Clear();
            StopAllCoroutines();
            
            foreach (var node in path)
            {
                _pathPositions.Enqueue(node.Bounds.center);
            }

            if (_pathPositions.Count > 0 && !_isMoving)
            {
                StartCoroutine(MoveAlongPath());
            }
        }

        public void SetPath(List<Vector3> path)
        {
            _pathPositions.Clear();
            StopAllCoroutines();
            
            foreach (var pos in path)
            {
                _pathPositions.Enqueue(pos);
            }

            if (_pathPositions.Count > 0 && !_isMoving)
            {
                StartCoroutine(MoveAlongPath());
            }
        }

        private IEnumerator MoveAlongPath()
        {
            _isMoving = true;

            while (_pathPositions.Count > 0)
            {
                Vector3 targetPos = _pathPositions.Dequeue();

                Vector3 direction = (targetPos - transform.position).normalized;
                if (direction != Vector3.zero)
                {
                    Quaternion targetRotation = Quaternion.LookRotation(direction);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 0.2f); // smooth
                }

                while (Vector3.Distance(transform.position, targetPos) > 0.05f)
                {
                    transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);

                    direction = (targetPos - transform.position).normalized;
                    if (direction != Vector3.zero)
                    {
                        Quaternion targetRotation = Quaternion.LookRotation(direction);
                        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10f * Time.deltaTime);
                    }

                    yield return null;
                }

                transform.position = targetPos;
            }

            _isMoving = false;
            Debug.Log("Path completed.");
        }

    }
}