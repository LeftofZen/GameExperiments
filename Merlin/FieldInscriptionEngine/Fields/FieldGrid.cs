using Microsoft.Xna.Framework;

namespace Merlin.FieldInscriptionEngine.Fields
{
	public class FieldGrid
	{
		public int Width { get; }
		public int Height { get; }
		public float CellSize { get; }

		// 2D grids for each background field
		public float[,] KineticField;
		public float[,] CohesiveField;
		public float[,] SpatialField;
		public float[,] EntropyField;

		// Buffer grids used during the diffusion calculation step
		public float[,] _kineticBuffer;
		public float[,] _cohesiveBuffer;

		public FieldGrid(int width, int height, float cellSize)
		{
			Width = width;
			Height = height;
			CellSize = cellSize;

			KineticField = new float[width, height];
			CohesiveField = new float[width, height];
			SpatialField = new float[width, height];
			EntropyField = new float[width, height];

			_kineticBuffer = new float[width, height];
			_cohesiveBuffer = new float[width, height];
		}

		// Helper to convert world position (pixels) to grid coordinates
		public Point WorldToGrid(Vector2 worldPos)
		{
			var x = MathHelper.Clamp((int)(worldPos.X / CellSize), 0, Width - 1);
			var y = MathHelper.Clamp((int)(worldPos.Y / CellSize), 0, Height - 1);
			return new Point(x, y);
		}
	}
}
