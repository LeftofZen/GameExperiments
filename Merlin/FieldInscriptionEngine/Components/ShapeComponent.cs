using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;
using System;

namespace Merlin.FieldInscriptionEngine.Components
{
	public class ShapeComponent : InscriptionComponent
	{
		public int Sides;
		public float Rotation
		{
			get => LocalRotation;
			set => LocalRotation = value;
		}
		public float Radius;

		public ShapeComponent(float radius, int sides, float rotation = 0.0f)
		{
			Radius = radius;
			Sides = sides;
			Rotation = rotation;
			EfficiencyDelta = 0.01f;
			MinimumRadius = radius;
		}

		public override float GetRequiredRadius()
			=> Radius;

		public override void ApplyModifier(SpellManifestation spell, Matrix parentTransform)
			=> spell.Slippage += EfficiencyDelta;

		public override void Render(SpriteBatch spriteBatch, Matrix parentTransform, float pixelScale)
		{
			var shapeTransform = CreateLocalTransform() * parentTransform;
			var vertices = CreateCircle(Radius, Sides, 0.0f);
			for (var i = 0; i < vertices.Length; i++)
			{
				vertices[i] = Vector2.Transform(vertices[i], shapeTransform);
			}

			spriteBatch.DrawPolygon(Vector2.Zero, vertices, Color.Green, 3.0f);
		}

		// take from Monogame.Extended's internal circle point generator for accurate vertex placement if we want to do custom rendering later
		private static Vector2[] CreateCircle(double radius, int sides, float rotation)
		{
			var array = new Vector2[sides];
			var angleDelta = MathF.PI * 2.0f / sides;
			var angle = rotation - MathF.PI / 2f; // the angle starts at the "3 o'clock" position as per maths so we rotate it to start at "12 o'clock" for more intuitive orientation

			for (var i = 0; i < sides; i++)
			{
				array[i] = new Vector2(
					(float)(radius * Math.Cos(angle)),
					(float)(radius * Math.Sin(angle)));

				angle += angleDelta;
			}

			return array;
		}
	}
}
