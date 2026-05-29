using System;
using System.Collections.Generic;
using UnityEngine;
using Vector3 = UnityEngine.Vector3;

namespace OccupancyGridMapping.Scripts.Extensions
{
    public static class BresenhamLine
    { 
        public static List<(int,int)> DrawLine(int x0, int y0, int x1, int y1)
        {
            int dx = Math.Abs(x1 - x0);
            int dy = Math.Abs(y1 - y0);
            int sx = (x0 < x1) ? 1 : -1;
            int sy = (y0 < y1) ? 1 : -1;
            int err = dx - dy;

            var list = new List<(int, int)>();
            while (true)
            {

                list.Add((x0,y0));

                if (x0 == x1 && y0 == y1)
                {
                    break;
                }

                int e2 = 2 * err;

                if (e2 > -dy)
                {
                    err -= dy;
                    x0 += sx;
                }

                if (e2 < dx)
                {
                    err += dx;
                    y0 += sy;
                }
            }

            return list;
        }

        public static List<Vector3> DrawLineVector2(Vector3 start, Vector3 end, float sizeOfBox)
        {
            var points = new List<Vector3>();

            float difX = end.x - start.x;
            float difZ = end.z - start.z; 
            float dist = Mathf.Abs(difX) + Mathf.Abs(difZ);

            if (dist == 0)
            {
                points.Add(new Vector3(Mathf.Round(start.x), 0, Mathf.Round(start.z)));
                return points;
            }

            float dx = difX / dist;
            float dz = difZ / dist;

            float size = Mathf.CeilToInt(dist / sizeOfBox);
            
            for (int i = 0; i < size; i++)
            {
                float x = Mathf.Round((start.x + dx * i * sizeOfBox) / sizeOfBox) * sizeOfBox;
                float z = Mathf.Round((start.z + dz * i * sizeOfBox) / sizeOfBox) * sizeOfBox;
                points.Add(new Vector3(x, 0, z));
            }
            return points;
        }        
        
    }
}
  