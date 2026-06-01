using Merlin.FieldInscriptionEngine.Fields;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;

namespace Merlin.FieldInscriptionEngine.Components
{
	// Nodes contain the active Field type and the Catalyst ingredient
	public class NodeComponent : InscriptionComponent
	{
		public AxiomaticField TargetField { get; set; }
		public Catalyst InsertedCatalyst { get; set; }
		public float Radius
		{
			get => MinimumRadius;
			set => MinimumRadius = MathHelper.Max(0.05f, value);
		}

		public NodeComponent(AxiomaticField field, Catalyst catalyst)
		{
			TargetField = field;
			InsertedCatalyst = catalyst;
			EfficiencyDelta = 0.005f; // Small baseline node overhead
			MinimumRadius = 0.35f;
		}

		public override void ApplyModifier(SpellManifestation spell, Matrix parentTransform)
		{
			spell.ActiveFields.Add(TargetField);
			// Energy density of catalyst multiplies total raw potential
			spell.RawPotential += InsertedCatalyst.EnergyDensity;
			spell.TargetFilters.Add(InsertedCatalyst.PurityModifier);
			spell.Slippage += EfficiencyDelta;
		}

		public override void Render(SpriteBatch spriteBatch, Matrix parentTransform, float pixelScale)
		{
			// For example's sake, assuming node renders at layout origin
			var nodeTransform = CreateLocalTransform() * parentTransform;
			var nodeCenter = Vector2.Transform(Vector2.Zero, nodeTransform);

			var fieldColor = TargetField switch
			{
				AxiomaticField.Kinetic => Color.Red * 0.9f,
				AxiomaticField.Cohesive => Color.Green * 0.9f,
				AxiomaticField.Spatial => Color.Violet * 0.9f,
				AxiomaticField.Entropy => Color.Orange * 0.9f,
				_ => Color.White
			};

			// Draw solid filled inner indicator or thick node point ring
			spriteBatch.DrawCircle(nodeCenter, MinimumRadius * pixelScale, 16, fieldColor, 2.5f);
		}
	}
}
