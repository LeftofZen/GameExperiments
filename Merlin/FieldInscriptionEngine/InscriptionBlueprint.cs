using Merlin.FieldInscriptionEngine.Components;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace Merlin.FieldInscriptionEngine
{
	public class InscriptionBlueprint
	{
		private readonly List<InscriptionComponent> _rootComponents = [];

		public RingComponent RootRing { get; private set; }

		public void AddComponent(InscriptionComponent component)
		{
			if (component is RingComponent ring && (ring.IsOuterBoundary || RootRing == null))
			{
				RootRing = ring;
				_rootComponents.Add(component);
				return;
			}

			if (RootRing != null)
			{
				RootRing.AddComponent(component);
				return;
			}

			_rootComponents.Add(component);
		}

		public IEnumerable<InscriptionComponent> GetComponents() 
		{
			foreach (var component in _rootComponents)
			{
				foreach (var descendant in EnumerateComponentTree(component))
				{
					yield return descendant;
				}
			}
		}

		public IEnumerable<InscriptionComponent> GetRootComponents()
			=> _rootComponents;

		public void RemoveComponent(InscriptionComponent component)
			=> _rootComponents.Remove(component);

		// Compiles the geometric diagram into a live physical spell
		public SpellManifestation Compile(Vector2 worldPosition)
		{
			var liveSpell = new SpellManifestation();

			// Run through every geometric constraint and evaluate its attributes
			foreach (var component in _rootComponents)
			{
				component.ApplyModifier(liveSpell);
			}

			liveSpell.Initialize(worldPosition);
			return liveSpell;
		}

		private static IEnumerable<InscriptionComponent> EnumerateComponentTree(InscriptionComponent component)
		{
			yield return component;

			foreach (var child in component.GetChildren())
			{
				foreach (var descendant in EnumerateComponentTree(child))
				{
					yield return descendant;
				}
			}
		}
	}
}
