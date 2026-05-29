using BenchMarks;
using UnityEngine;

namespace MathTest
{
    public class MapTerrainSetter : MonoBehaviour
    {
        public float scale = 10f;

        private Terrain _terrain;
        private TerrainData _terrainData;

        private float _heightMultiplier;
        private int _width;
        private int _height;
        private float[,] _heights;

        public TestFunctions.BenchmarkFunction benchmarkFunction;
        public bool canCalculate;

        private void Start()
        {
            _terrain = GetComponent<Terrain>();
            _terrainData = _terrain.terrainData;
        
            _width = _terrainData.heightmapResolution;
            _height = _terrainData.heightmapResolution;
            _heights = new float[_width, _height];
            _heightMultiplier = 1.0f / _terrainData.size.y;

        }

        private void Update()
        {
            if (canCalculate)
                canCalculate = false;
            else
                return;
        
            for (int x = 0; x < _width; x++)
            {
                for (int y = 0; y < _height; y++)
                {
                    float worldX = (x / (float)_width) * scale - scale / 2;
                    float worldY = (y / (float)_height) * scale - scale / 2;
                    float heightValue = FunctionOfMap(worldX, worldY);

                    _heights[x, y] = heightValue * _heightMultiplier;
                }
            }
            _terrainData.SetHeights(0, 0, _heights);
        
        }

        private float FunctionOfMap(float x, float y)
        {
            return (float)TestFunctions.EvaluateFunction(benchmarkFunction, x, y);
        }
    
        public static double CalculateFunction(double x)
        {
            double term1 = System.Math.Sin(x) * System.Math.Sin(x);  // sin(x) * sin(x)
            double term2 = System.Math.Cos(x) * System.Math.Tan(x);  // cos(x) * tan(x)
            double term3 = System.Math.Sin(x) + System.Math.Tan(x);  // sin(x) + tan(x)
            double term4 = System.Math.Cosh(x) - System.Math.Sin(x);  // cosh(x) - sin(x)
        
            double result = (term1 + term2) * (term3 - term4);

            return result;
        }

    }
}
