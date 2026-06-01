using Microsoft.Xna.Framework;
using System;

namespace Merlin.FieldInscriptionEngine.Fields
{
	public class FieldSimulationManager
	{
		private FieldGrid _grid;

		// Simulation Constants (Tweak these to change your world's physics)
		public float KineticDiffusionRate { get; set; } = 0.12f; // Fast bleed (heat spreads)
		public float CohesiveDiffusionRate { get; set; } = 0.04f; // Slow bleed (matter resists change)
		public float FieldDecay { get; set; } = 0.95f; // Energy dissipation factor per second

		public FieldSimulationManager(FieldGrid grid)
		{
			_grid = grid;
		}

		public void Update(GameTime gameTime)
		{
			var dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

			// Step 1: Run Physics Diffusion Algorithms
			DiffuseField(_grid.KineticField, _grid._kineticBuffer, KineticDiffusionRate, dt);
			DiffuseField(_grid.CohesiveField, _grid._cohesiveBuffer, CohesiveDiffusionRate, dt);
			// (Repeat DiffuseField for Spatial and Entropy as needed)

			// Step 2: Handle Multi-Field Interference & Inter-Field Logic
			ProcessFieldInteractions(dt);
		}

		/// <summary>
		/// Standard 4-way cellular diffusion simulation pass.
		/// </summary>
		private void DiffuseField(float[,] currentGrid, float[,] bufferGrid, float diffusionRate, float dt)
		{
			var w = _grid.Width;
			var h = _grid.Height;

			for (var x = 1; x < w - 1; x++)
			{
				for (var y = 1; y < h - 1; y++)
				{
					// Look at the 4 cardinal directions
					var neighbors = currentGrid[x + 1, y] +
									  currentGrid[x - 1, y] +
									  currentGrid[x, y + 1] +
									  currentGrid[x, y - 1];

					// Calculate the change based on concentration differences
					var currentVal = currentGrid[x, y];
					var delta = (neighbors - (4.0f * currentVal)) * diffusionRate;

					// Write to buffer, applying baseline natural decay over time
					bufferGrid[x, y] = (currentVal + delta) * (1.0f - (FieldDecay * dt));
				}
			}

			// Copy buffer results back to the primary layer safely
			Array.Copy(bufferGrid, currentGrid, currentGrid.Length);
		}

		/// <summary>
		/// This is the heart of the modular magic system. 
		/// When different field tensors intersect in the same cell, they create unique physical manifestations.
		/// </summary>
		private void ProcessFieldInteractions(float dt)
		{
			for (var x = 0; x < _grid.Width; x++)
			{
				for (var y = 0; y < _grid.Height; y++)
				{
					var k = _grid.KineticField[x, y];
					var c = _grid.CohesiveField[x, y];
					var s = _grid.SpatialField[x, y];

					// RULE 1: High Kinetic + High Cohesive = Thermodynamic Phase Change Shockwave
					// If you highly energize structurally locked particles, they burst outward violently.
					if (k > 15.0f && c > 10.0f)
					{
						// Create a kinetic explosion vector by pushing potential out to neighboring cells
						_grid.KineticField[Math.Max(0, x - 1), y] += k * 0.2f;
						_grid.KineticField[Math.Min(_grid.Width - 1, x + 1), y] += k * 0.2f;

						// Break down structural density (vaporization)
						_grid.CohesiveField[x, y] -= 5.0f * dt;
					}

					// RULE 2: High Spatial Field Manipulation = Gravitational Instability Vector
					// Aligns the local velocity vectors towards a single localized micro-singularity
					if (s > 25.0f)
					{
						// Gravity pulls surrounding kinetic forces inward
						_grid.KineticField[x, y] += 2.0f * dt;
					}

					// Enforce hard clamps to ensure math equations don't destabilize or overflow
					_grid.KineticField[x, y] = MathHelper.Clamp(_grid.KineticField[x, y], 0f, 500f);
					_grid.CohesiveField[x, y] = MathHelper.Clamp(_grid.CohesiveField[x, y], 0f, 500f);
				}
			}
		}
	}
}
