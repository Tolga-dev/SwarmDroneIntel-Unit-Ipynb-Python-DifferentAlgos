using System;
using UnityEngine;
using Vector2 = LSwarm.Scripts.RVO.src.Vector2;

namespace Extensions
{
    public static class VectorExtensions
    {
        public static Vector2 ToXZ(this Vector3 v)
        {
            return new Vector2(v.x, v.z);
        }
        public static UnityEngine.Vector2 ToXZ2(this Vector3 v)
        {
            return new UnityEngine.Vector2(v.x, v.z);
        }
        public static Vector3 To3XZ(this Vector2 v)
        {
            return new Vector3(v.x(), v.y());
        }
        
        /// <summary>
        /// Converts a Vector3 to Vector2 using X and Y components.
        /// </summary>
        public static Vector2 ToXY(this Vector3 v)
        {
            return new Vector2(v.x, v.y);
        }

        /// <summary>
        /// Converts a Vector3 to Vector2 using Z and Y components.
        /// </summary>
        public static Vector2 ToZY(this Vector3 v)
        {
            return new Vector2(v.z, v.y);
        }
        public static Vector3Int ToVectorInt(this Vector3 v)
        {
            int x = Mathf.RoundToInt(v.x);
            int y = Mathf.RoundToInt(v.y);
            int z = Mathf.RoundToInt(v.z);
            return new Vector3Int(x, y, z);
        }
        /// <summary>
        /// Projects Vector3 to 2D in specified plane.
        /// </summary>
        public static Vector2 ProjectTo2D(this Vector3 v, AxisPair axisPair)
        {
            return axisPair switch
            {
                AxisPair.XY => new Vector2(v.x, v.y),
                AxisPair.XZ => new Vector2(v.x, v.z),
                AxisPair.ZY => new Vector2(v.z, v.y),
                _ => throw new ArgumentOutOfRangeException()
            };
        }
    }
    public enum AxisPair
    {
        XY,
        XZ,
        ZY
    }
}