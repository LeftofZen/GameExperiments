using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace Merlin.FieldInscriptionEngine.Components
{
	// Base class for any geometric modifier inside the circle
	public abstract class InscriptionComponent
	{
		protected readonly List<InscriptionComponent> Children = [];

		public string Name { get; set; }
		public float EfficiencyDelta { get; protected set; } // Affects overall "Slippage"
		public InscriptionComponent Parent { get; private set; }
		public Vector2 LocalPosition { get; internal set; }
		public float LocalRotation { get; set; }
		public virtual float MinimumRadius { get; protected set; }
		public bool HasChildren => Children.Count > 0;

		public virtual IEnumerable<InscriptionComponent> GetChildren()
			=> Children;

		public virtual float GetRequiredRadius()
			=> MinimumRadius;

		public virtual void AddComponent(InscriptionComponent component)
			=> throw new InvalidOperationException($"{GetType().Name} cannot contain child inscription components.");

		protected void AddChild(InscriptionComponent component)
		{
			if (component == this)
			{
				throw new InvalidOperationException("An inscription component cannot contain itself.");
			}

			component.Parent?.RemoveChild(component);
			component.Parent = this;
			component.LocalPosition = Vector2.Zero;
			Children.Add(component);
		}

		protected virtual void RemoveChild(InscriptionComponent component)
			=> Children.Remove(component);

		public void ApplyModifier(SpellManifestation spell)
			=> ApplyModifier(spell, Matrix.Identity);

		public abstract void ApplyModifier(SpellManifestation spell, Matrix parentTransform);

		public void Render(SpriteBatch spriteBatch, Vector2 origin, float pixelScale)
		{
			var rootTransform = Matrix.CreateScale(pixelScale, pixelScale, 1.0f)
				* Matrix.CreateTranslation(origin.X, origin.Y, 0.0f);

			Render(spriteBatch, rootTransform, pixelScale);
		}

		public abstract void Render(SpriteBatch spriteBatch, Matrix parentTransform, float pixelScale);

		protected Matrix CreateLocalTransform()
			=> Matrix.CreateRotationZ(LocalRotation)
				* Matrix.CreateTranslation(LocalPosition.X, LocalPosition.Y, 0.0f);
	}
}
