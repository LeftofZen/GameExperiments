using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;
using System;
using System.Collections.Generic;

namespace Merlin.FieldInscriptionEngine.Components
{
	public class RingComponent : InscriptionComponent
	{
		private readonly float _qualityOffset;

		public float Radius;
		public bool IsOuterBoundary;
		public float EffectiveRadius => GetRequiredRadius();

		public RingComponent(float radius, bool isOuter, float qualityOffset)
		{
			Radius = radius;
			IsOuterBoundary = isOuter;
			_qualityOffset = qualityOffset;
			RefreshEfficiencyDelta();
		}

		public override void AddComponent(InscriptionComponent component)
			=> AddChild(component);

		public override float GetRequiredRadius()
		{
			if (!HasChildren)
			{
				return Radius;
			}

			return GetContainedChildRadius();
		}

		public override void ApplyModifier(SpellManifestation spell, Matrix parentTransform)
		{
			var ringTransform = CreateLocalTransform() * parentTransform;
			RefreshEfficiencyDelta();

			if (IsOuterBoundary)
			{
				spell.AreaOfEffect = EffectiveRadius * 10.0f; // Scale factor to game units
			}
			else
			{
				// Inner rings act as capacitors, increasing duration
				spell.Duration += 1.5f;
			}
			//spell.Slippage += EfficiencyDelta;

			for (var i = 0; i < Children.Count; i++)
			{
				Children[i].ApplyModifier(spell, CreateChildSlotTransform(i) * ringTransform);
			}
		}

		public override void Render(SpriteBatch spriteBatch, Matrix parentTransform, float pixelScale)
		{
			var ringTransform = CreateLocalTransform() * parentTransform;
			var ringOrigin = Vector2.Transform(Vector2.Zero, ringTransform);
			var renderedRadius = EffectiveRadius * pixelScale;
			var ringColor = IsOuterBoundary ? Color.Gold * 0.8f : Color.Cyan * 0.6f;
			var thickness = IsOuterBoundary ? 3.0f : 1.5f;

			// MonoGame.Extended native draw circle call
			// Signature: DrawCircle(center, radius, sides, color, thickness)
			spriteBatch.DrawCircle(ringOrigin, renderedRadius, 64, ringColor, thickness);

			for (var i = 0; i < Children.Count; i++)
			{
				Children[i].Render(spriteBatch, CreateChildSlotTransform(i) * ringTransform, pixelScale);
			}
		}

		private float GetContainedChildRadius()
		{
			if (Children.Count == 0)
			{
				return 0.0f;
			}

			var maxChildRadius = 0.0f;
			foreach (var child in Children)
			{
				maxChildRadius = Math.Max(maxChildRadius, child.GetRequiredRadius());
			}

			return maxChildRadius;
		}

		private void RefreshEfficiencyDelta()
		{
			//EfficiencyDelta = IsOuterBoundary ? (EffectiveRadius * 0.05f) + _qualityOffset : 0.02f;
		}
	}
}
