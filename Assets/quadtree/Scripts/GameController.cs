using System.Collections.Generic;
using quadtree.Scripts.QuadTree;
using UnityEngine;
using UnityEngine.Serialization;

namespace quadtree.Scripts
{
    public class GameController : MonoBehaviour
    {
        // debugging stuff
        public GameObject prefab;
        public float prefabRadius;
        public Transform parent;
        private int _totalPrefabsCount = 0;
        
        // tree stuff
        private QuadTree<Point> _quadTree;
        [SerializeField] private float quadTreeRadius;
        [SerializeField] int maxNumberOfNodes;
        public bool showBoundry;
        public float searchingRadius;

        private readonly Dictionary<int, SpriteRenderer> _points = new();
        void Start()
        {
            _quadTree = new QuadTree<Point>(new Rectangle(0, 0, quadTreeRadius), maxNumberOfNodes);
        }
        
        void Update()
        {
            ClickToAddPoint();
            _quadTree.ShowBoundries();

            if(showBoundry)
            {  
                Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                ShowBound(mousePosition.x, mousePosition.y, searchingRadius);

                List<int> pointIDs = _quadTree.Query(new Rectangle(mousePosition.x, mousePosition.y, searchingRadius));

                if(pointIDs != null)
                {
                    foreach (var key in _points.Keys)
                    {
                        _points[key].color = pointIDs.Contains(key) ? Color.red : Color.white;
                    }
                }
            }
        }

        void ClickToAddPoint()
        {
            if(Input.GetMouseButtonDown(0))
            {  
                Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                mousePosition.z = 0;
                GameObject newObj = Instantiate(prefab, mousePosition, Quaternion.identity);
                newObj.transform.SetParent(parent);
                _points.Add(_totalPrefabsCount, newObj.GetComponent<SpriteRenderer>());

                InsertInQuadTree(new Point(new Rectangle(mousePosition.x, mousePosition.y, prefabRadius), _totalPrefabsCount));
                _totalPrefabsCount++;
            }
        }   
        void ShowBound(float x, float y, float radius) 
        {
            Vector2 bottomLeftPoint = new Vector2(x - radius, y - radius);
            Vector2 bottomRightPoint = new Vector2(x + radius, y - radius);
            Vector2 topRightPoint = new Vector2(x + radius, y + radius);
            Vector2 topLeftPoint = new Vector2(x - radius, y + radius);

            Debug.DrawLine(bottomLeftPoint, bottomRightPoint, Color.blue);	//bottomLine
            Debug.DrawLine(bottomLeftPoint, topLeftPoint,  Color.blue);		//leftLine
            Debug.DrawLine(bottomRightPoint, topRightPoint,  Color.blue);	//rightLine
            Debug.DrawLine(topLeftPoint, topRightPoint,  Color.blue);		//topLine
        }   
        
        void InsertInQuadTree(Point point)
        {
            _quadTree.Insert(point);
        }
    }
}
