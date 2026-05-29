using System;
using System.Collections.Generic;
using OctreeLearning;
using OctreePath.Scripts;
using OctreePathFinder.stanford_bunny;
using UnityEngine;
using UnityEngine.UI;

namespace OctreePathFinder
{
    public class AStarPathFinder : MonoBehaviour
    {
        public OcTreeGenerator octreeGenerator;
        public Button findNewRandomPath;
        
        public Button toggleShowLeaves;
        public Button toggleShowPath;
        public Button toggleShowEdge;

        private Graph _graph;
        public List<OcTreeNode> Path = new List<OcTreeNode>();
        public OcTreeNode startNode;
        public OcTreeNode endNode;

        public MoverAround moverAround;
        
        private void Start()
        {
            findNewRandomPath.onClick.AddListener(FindNewRandomPath);
            toggleShowLeaves.onClick.AddListener(() => { octreeGenerator.showLeaves = !octreeGenerator.showLeaves; });
            toggleShowPath.onClick.AddListener(() => { octreeGenerator.showEdge = !octreeGenerator.showEdge; });
            toggleShowEdge.onClick.AddListener(() => { octreeGenerator.showPath = !octreeGenerator.showPath; });
        }

        private void FindNewRandomPath()
        {
            _graph.FindAPath();
            var path = Path;
            path.Insert(0,startNode);
            path.Add(endNode);
            moverAround.SetPath(path);
        }

        private void Update()
        {
            GenerateGraph();
        }

        public void GenerateGraph()
        {
            if(octreeGenerator.Tree == null) return;
            
            _graph = new Graph(octreeGenerator,this);
        }
        
        private void OnDrawGizmos()
        {
            _graph?.OnDrawGizmos();
        }
    }
}