namespace Merlin.FieldInscriptionEngine
{
	public struct Catalyst
	{
		public string Name { get; set; }
		public float EnergyDensity { get; set; } // How much "battery" potential it provides
		public string PurityModifier { get; set; } // e.g., "Iron", "Sulfur"
	}
}
