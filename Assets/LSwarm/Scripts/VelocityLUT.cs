using System.Collections.Generic;
using UnityEngine;
using Vector2 = LSwarm.Scripts.RVO.src.Vector2;

namespace LSwarm.Scripts
{
    public class VelocityLut
    {
        public List<Vector2> Samples { get; private set; }

        public VelocityLut(float speed, float angleStep = 10f)
        {
            Samples = new List<Vector2>();

            for (float angle = 0f; angle < 360f; angle += angleStep)
            {
                float rad = angle * Mathf.Deg2Rad;
                UnityEngine.Vector2 dir = new UnityEngine.Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
                dir = dir.normalized * speed;
                Samples.Add(new Vector2(dir.x, dir.y));
            }
        }
        
        public void DrawSamples(Transform origin)
        {
            Gizmos.color = Color.cyan;
            foreach (var sample in Samples)
            {
                Vector3 start = origin.position;
                Vector3 end = start + new Vector3(sample.x(), 0f, sample.y());
                Gizmos.DrawLine(start, end);
                Gizmos.DrawSphere(end, 0.1f);
            }
        }
    }
}