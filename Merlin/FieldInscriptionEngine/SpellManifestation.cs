using Merlin.FieldInscriptionEngine.Fields;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace Merlin.FieldInscriptionEngine
{
	public class SpellManifestation
	{
		// Evaluated attributes from the geometry
		public float AreaOfEffect { get; set; } = 1.0f;
		public float Duration { get; set; } = 0.0f; // 0 = Instantaneous dump
		public float RawPotential { get; set; } = 0.0f;
		public float Slippage { get; set; } = 0.0f; // % of energy lost to bleed

		public List<AxiomaticField> ActiveFields { get; set; } = [];
		public List<Vector2> DirectionalVectors { get; set; } = [];
		public List<string> TargetFilters { get; set; } = [];

		// Execution runtime state
		public Vector2 OriginWorldPosition { get; private set; }
		private float _timeRemaining;
		public bool IsExpired => _timeRemaining <= 0;

		public void Initialize(Vector2 origin)
		{
			OriginWorldPosition = origin;
			_timeRemaining = Duration;

			// Enforce minimum base slippage rules (e.g. baseline 5% loss)
			Slippage = MathHelper.Clamp(Slippage, 0.05f, 1.0f);
		}

		public void Update(GameTime gameTime)
		{
			if (Duration > 0)
			{
				_timeRemaining -= (float)gameTime.ElapsedGameTime.TotalSeconds;
			}

			// Handle active field logic here (e.g., applying forces, particle systems)
			HandleFieldBleedEffects();
		}

		private void HandleFieldBleedEffects()
		{
			if (Slippage > 0.15f)
			{
				// High slippage triggers environmental anomalies locally!
				// Trigger localized heat, static sparks, or gravitational drift
			}
		}

		public void InjectIntoSimulation(FieldGrid grid)
		{
			// Map pixel coordinates to cell grid metrics
			var center = grid.WorldToGrid(OriginWorldPosition);
			var cellRadius = (int)(AreaOfEffect / grid.CellSize);

			// Bounds protection check loop
			var minX = Math.Max(0, center.X - cellRadius);
			var maxX = Math.Min(grid.Width - 1, center.X + cellRadius);
			var minY = Math.Max(0, center.Y - cellRadius);
			var maxY = Math.Min(grid.Height - 1, center.Y + cellRadius);

			for (var x = minX; x <= maxX; x++)
			{
				for (var y = minY; y <= maxY; y++)
				{
					// Check if cell falls within circular bounds loop configuration
					if (Vector2.Distance(new Vector2(x, y), new Vector2(center.X, center.Y)) <= cellRadius)
					{
						// Distribute raw spell power down across selected grid layers
						foreach (var field in ActiveFields)
						{
							switch (field)
							{
								case AxiomaticField.Kinetic:
									grid.KineticField[x, y] += RawPotential;
									break;
								case AxiomaticField.Cohesive:
									grid.CohesiveField[x, y] += RawPotential;
									break;
								case AxiomaticField.Spatial:
									grid.SpatialField[x, y] += RawPotential;
									break;
								case AxiomaticField.Entropy:
									grid.EntropyField[x, y] += RawPotential;
									break;
							}
						}
					}
				}
			}
		}
	}
}
