using System.Collections.Generic;
using quadtree.Scripts.QuadTree.Interfaces;
using UnityEngine;

namespace quadtree.Scripts.QuadTree
{
	class QuadTree<T> where T : IHasRect, IHasID
	{
		private readonly Rectangle _bound;
		private QuadTree<T> _northEast, _northWest, _southEast, _southWest;

		T[] nodes;
		bool root = false;
		bool divided = false;
		int numberOfNodesInserted = 0;
		int maxSize;
		public QuadTree(Rectangle bound, int size) 
		{
			nodes = new T[size];
			maxSize = size;
			_bound = bound;
		}	
	
		#region Methods
		/// <summary>Insert a node in the Quad-Tree</summary>
		public bool Insert(T node) 
		{
			if(node.Rect.radius == 0)
				Debug.LogError("Radius of the inserted boundry cannot be zero.");
		
			if(!_bound.Contains(node.Rect.x, node.Rect.y)) return false;
			
			if(numberOfNodesInserted < maxSize && !root) 
			{
				nodes[numberOfNodesInserted] = node;
				numberOfNodesInserted++;
				return true;
			}

			if(root)
			{
				if(_northEast.Insert(node)) return true;			
				if(_northWest.Insert(node)) return true;		
				if(_southEast.Insert(node)) return true;
				if(_southWest.Insert(node)) return true;	
			}
			else if(!root && numberOfNodesInserted == maxSize)
			{
				root = true;
				numberOfNodesInserted = 0;
            
				if(!divided)
					SubDivide();

				//Moving current nodes to subnodes
				for (int i = 0; i < maxSize; i++)
				{
					if(!_northEast.Insert(nodes[i]))			
						if(!_northWest.Insert(nodes[i]))		
							if(!_southEast.Insert(nodes[i]))
								if(!_southWest.Insert(nodes[i])) { Debug.LogError("It should not reach here"); }
				}

				if(!_northEast.Insert(node))			
					if(!_northWest.Insert(node))		
						if(!_southEast.Insert(node))
							if(!_southWest.Insert(node)) { Debug.LogError("It should not reach here"); }
				return true;
			}
			return false;
		}

		/// <summary>Query through QuadTree with a give rectangle and return ID's of all nodes inside the searching area.</summary>
		public List<int> Query(Rectangle searchingArea)
		{
			List<int> foundedPoints = new List<int>();
			if(numberOfNodesInserted == 0 && !root) return foundedPoints;
			if(!_bound.Overlaps(searchingArea)) return foundedPoints;

			if(!root && numberOfNodesInserted != 0)
			{
				for (int i = 0; i < numberOfNodesInserted; i++)
				{
					if(searchingArea.Overlaps(nodes[i].Rect)) 
						foundedPoints.Add(nodes[i].ID);	
				}
			}
			else if(root && numberOfNodesInserted == 0)
			{ 
				foundedPoints.AddRange(_northEast.Query(searchingArea));
				foundedPoints.AddRange(_northWest.Query(searchingArea));
				foundedPoints.AddRange(_southEast.Query(searchingArea));
				foundedPoints.AddRange(_southWest.Query(searchingArea));
			}
			return foundedPoints;
		}
		#endregion
	
		#region HelperMethods

		/// <summary>Divide the Quadtree into 4 equal parts and set it's boundries, NorthEast, NorthWest, SouthEast and SouthWest.</summary>
		private void SubDivide() 
		{
			if(_northEast == null) 
			{	
				float x = _bound.x;
				float y = _bound.y;
				float radius = _bound.radius / 2;
	
				_northEast = new QuadTree<T>(new Rectangle(x + radius, y + radius, radius), maxSize);
				_northWest = new QuadTree<T>(new Rectangle(x - radius, y + radius, radius), maxSize);
				_southEast = new QuadTree<T>(new Rectangle(x + radius, y - radius, radius), maxSize);
				_southWest = new QuadTree<T>(new Rectangle(x - radius, y - radius, radius), maxSize);
			} 
			divided = true; 
		} 
	
		public void ShowBoundries()
		{ 
			float r = _bound.radius;
			float x = _bound.x;
			float y = _bound.y;

			Vector2 bottomLeftPoint = new Vector2(x - r, y - r);
			Vector2 bottomRightPoint = new Vector2(x + r, y - r);
			Vector2 topRightPoint = new Vector2(x + r, y + r);
			Vector2 topLeftPoint = new Vector2(x - r, y + r);
		
			Debug.DrawLine(bottomLeftPoint, bottomRightPoint, Color.red);	//bottomLine
			Debug.DrawLine(bottomLeftPoint, topLeftPoint, Color.red);		//leftLine
			Debug.DrawLine(bottomRightPoint, topRightPoint, Color.red);		//rightLine
			Debug.DrawLine(topLeftPoint, topRightPoint, Color.red);			//topLine

			if(divided)
			{
				_northEast.ShowBoundries();
				_northWest.ShowBoundries();
				_southEast.ShowBoundries();
				_southWest.ShowBoundries();
			}
		}
		#endregion
	}
}
