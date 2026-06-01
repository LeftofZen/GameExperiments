using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended; // <--- Critical extension hook injection
using System;

namespace Merlin.FieldInscriptionEngine.Components
{
	// Chords handle Direction, Vectors, and Target Filters
	public class ChordComponent : InscriptionComponent
	{
		public Vector2 Start => Vector2.Zero;
		public Vector2 End { get; set; }

		public ChordComponent(Vector2 end)
			: this(Vector2.Zero, end)
		{ }

		public ChordComponent(Vector2 start, Vector2 end)
		{
			End = end;
			EfficiencyDelta = 0.01f;
			MinimumRadius = end.Length();
		}

		public override float GetRequiredRadius()
		{
			var requiredRadius = End.Length();

			foreach (var child in Children)
			{
				requiredRadius = Math.Max(requiredRadius, End.Length() + child.GetRequiredRadius());
			}

			return requiredRadius;
		}

		public override void AddComponent(InscriptionComponent component)
			=> AddChild(component);

		public override void ApplyModifier(SpellManifestation spell, Matrix parentTransform)
		{
			var chordTransform = CreateLocalTransform() * parentTransform;

			// Compute the vector direction based on the geometric chord alignment
			var direction = Vector2.TransformNormal(End, chordTransform);
			if (direction != Vector2.Zero)
			{
				direction.Normalize();
				spell.DirectionalVectors.Add(direction);
			}
			spell.Slippage += EfficiencyDelta;

			foreach (var child in Children)
			{
				child.ApplyModifier(spell, CreateEndTransform() * chordTransform);
			}
		}

		public override void Render(SpriteBatch spriteBatch, Matrix parentTransform, float pixelScale)
		{
			var chordTransform = CreateLocalTransform() * parentTransform;
			var worldStart = Vector2.Transform(Vector2.Zero, chordTransform);
			var worldEnd = Vector2.Transform(End, chordTransform);

			// MonoGame.Extended native draw line call
			// Signature: DrawLine(start, end, color, thickness)
			spriteBatch.DrawLine(worldStart, worldEnd, Color.LightSteelBlue * 0.7f, 1.5f);

			foreach (var child in Children)
			{
				child.Render(spriteBatch, CreateEndTransform() * chordTransform, pixelScale);
			}
		}

		private Matrix CreateEndTransform()
			=> Matrix.CreateTranslation(End.X, End.Y, 0.0f);
	}
}
