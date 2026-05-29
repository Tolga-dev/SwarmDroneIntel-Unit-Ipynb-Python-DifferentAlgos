using quadtree.Scripts.QuadTree.Interfaces;

namespace quadtree.Scripts.QuadTree
{
	struct Point : IHasRect, IHasID
	{
		public Rectangle Rect { get; }
		public int ID { get; }
		public Point(Rectangle rectangle, int id)
		{
			Rect = rectangle;
			ID = id;
		}
	}
}
