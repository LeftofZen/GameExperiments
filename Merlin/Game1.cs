using ImGuiNET;
using Merlin.FieldInscriptionEngine;
using Merlin.FieldInscriptionEngine.Components;
using Merlin.FieldInscriptionEngine.Fields;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Merlin
{
	public class Game1 : ImGuiGame
	{
		private Vector2 _screenCenter;
		private float _visualScalingFactor = 40.0f;

		// Core Systems
		//private FieldGrid _fieldGrid;
		//private FieldSimulationManager _simManager;
		private List<SpellManifestation> _activeSpells = [];
		private InscriptionBlueprint _activeBlueprint;

		public Game1()
		{
			Graphics.GraphicsProfile = GraphicsProfile.HiDef;
			Graphics.PreferredBackBufferWidth = 1920;
			Graphics.PreferredBackBufferHeight = 1080;

			Content.RootDirectory = "Content";
			IsMouseVisible = true;

			//_fieldGrid = new FieldGrid(width: 48, height: 27, cellSize: 40.0f); // 1920x1080 world with 40px cells
			//_simManager = new FieldSimulationManager(_fieldGrid);
		}

		protected override void Initialize()
		{
			// TODO: Add your initialization logic here

			base.Initialize();

			_screenCenter = new Vector2(GraphicsDevice.Viewport.Width / 2f, GraphicsDevice.Viewport.Height / 2f);

			// EXAMPLE: Constructing the "Chilled Blast" engine procedurally
			var blueprint = new InscriptionBlueprint();

			// 1. Establish scope (Outer Ring)
			var outerRing = new RingComponent(radius: 5.0f, isOuter: true, qualityOffset: 0.01f);
			blueprint.AddComponent(outerRing);

			// 2. Add an inner capacitance ring to slow the energy dump loop
			var capacitanceRing = new RingComponent(radius: 1.5f, isOuter: false, qualityOffset: 0.0f);
			outerRing.AddComponent(capacitanceRing);

			// 3. Define the Field engine and catalyst fuel (Kinetic Field targeting Air)
			var atmosphericGas = new Catalyst { Name = "Compressed Nitrogen", EnergyDensity = 50.0f, PurityModifier = "Gas" };
			capacitanceRing.AddComponent(new NodeComponent(AxiomaticField.Kinetic, atmosphericGas));

			outerRing.AddComponent(new ShapeComponent(radius: 3.0f, sides: 5));

			// 4. Inscribe directional vector paths
			var directionalPath = new ChordComponent(new Vector2(0.0f, -2.25f));
			outerRing.AddComponent(directionalPath);

			var terminalRing = new RingComponent(radius: 0.75f, isOuter: false, qualityOffset: 0.0f);
			directionalPath.AddComponent(terminalRing);
			terminalRing.AddComponent(new ShapeComponent(radius: 0.45f, sides: 3));

			// Compile the spell at the player's world location
			//var playerLocation = new Vector2(400, 300);
			//_activeSpells.Add(blueprint.Compile(playerLocation));

			_activeBlueprint = blueprint; // temp hack
		}

		protected override void LoadContent()
		{ }

		protected override void Update(GameTime gameTime)
		{
			if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
			{
				Exit();
			}

			// Process active background field configurations
			for (var i = _activeSpells.Count - 1; i >= 0; i--)
			{
				_activeSpells[i].Update(gameTime);

				if (_activeSpells[i].IsExpired)
				{
					_activeSpells.RemoveAt(i);
				}
			}

			//_simManager.Update(gameTime);

			base.Update(gameTime);
		}

		protected override void Draw(GameTime gameTime)
		{
			GraphicsDevice.Clear(Color.CornflowerBlue);

			DrawSpells();
			//DrawFields(gameTime);

			base.Draw(gameTime);
		}

		private void DrawSpells()
		{
			SpriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.LinearClamp);

			// Execute blueprint layout iterations cleanly
			foreach (var component in _activeBlueprint.GetRootComponents())
			{
				component.Render(SpriteBatch, _screenCenter, _visualScalingFactor);
			}

			SpriteBatch.End();
		}

		//void DrawFields(GameTime gameTime)
		//{
		//	// Dark background canvas
		//	//Graphics.Clear(new Color(15, 15, 18));

		//	// Use basic AlphaBlending to overlay field maps
		//	SpriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Opaque);

		//	// OPTIONAL: Debug Field Grid Overlay
		//	// Loop through every single cell in the physics grid
		//	for (var x = 0; x < _fieldGrid.Width; x++)
		//	{
		//		for (var y = 0; y < _fieldGrid.Height; y++)
		//		{
		//			var cellRect = new Rectangle(
		//				(int)(x * _fieldGrid.CellSize),
		//				(int)(y * _fieldGrid.CellSize),
		//				(int)_fieldGrid.CellSize,
		//				(int)_fieldGrid.CellSize
		//			);

		//			SpriteBatch.DrawRectangle(cellRect, Color.Black);

		//			var k = _fieldGrid.KineticField[x, y];
		//			if (k > 1.0f)
		//			{

		//				// Calculate a glowing heat map color based on intensity
		//				var alpha = MathHelper.Clamp(k / 100f, 0.1f, 0.7f);
		//				var heatColor = Color.Red * alpha;
		//				SpriteBatch.FillRectangle(cellRect, heatColor);
		//			}
		//		}
		//	}

		//	SpriteBatch.End();
		//	base.Draw(gameTime);
		//}

		protected override void DrawImGui(GameTime gameTime)
		{
			if (ImGui.Begin("Inscription Blueprint"))
			{
				ImGui.Text("Root Components:");
				ImGui.Separator();

				// Per-type root-level add buttons
				DrawAddComponentRow(null, isRoot: true);

				ImGui.SameLine();
				if (ImGui.Button("Clear Blueprint"))
				{
					// Snapshot the list to avoid modifying during enumeration
					foreach (var comp in _activeBlueprint.GetRootComponents().ToList())
					{
						_activeBlueprint.RemoveComponent(comp);
					}
				}

				ImGui.Separator();

				var count = 0;
				// Snapshot to avoid collection modification during removal
				foreach (var component in _activeBlueprint.GetRootComponents().ToList())
				{
					DrawComponentControls(component, 0, ref count);
				}

				ImGui.End();
			}
		}

		private void AddNewComponent(InscriptionComponent parent, InscriptionComponent newComponent)
		{
			if (parent != null)
			{
				parent.AddComponent(newComponent);
			}
			else
			{
				_activeBlueprint.AddComponent(newComponent);
			}
		}

		private void DrawAddComponentRow(InscriptionComponent parent, bool isRoot)
		{
			var label = isRoot ? "Root" : "Child";
			ImGui.Text($"Add {label}:");
			ImGui.SameLine();

			if (ImGui.SmallButton("Ring##" + label))
			{
				AddNewComponent(parent, new RingComponent(radius: 2.0f, isOuter: isRoot, qualityOffset: 0.0f) { Name = "New Ring" });
			}

			ImGui.SameLine();
			if (ImGui.SmallButton("Node##" + label))
			{
				AddNewComponent(parent, new NodeComponent(AxiomaticField.Kinetic, new Catalyst { Name = "Generic Catalyst", EnergyDensity = 25.0f, PurityModifier = "Neutral" }) { Name = "New Node" });
			}

			ImGui.SameLine();
			if (ImGui.SmallButton("Chord##" + label))
			{
				AddNewComponent(parent, new ChordComponent(new Vector2(0.0f, -2.0f)) { Name = "New Chord" });
			}

			ImGui.SameLine();
			if (ImGui.SmallButton("Shape##" + label))
			{
				AddNewComponent(parent, new ShapeComponent(radius: 1.0f, sides: 4) { Name = "New Shape" });
			}
		}

		private void DrawComponentControls(InscriptionComponent component, int depth, ref int count)
		{
			ImGui.PushID(count++);
			ImGui.Indent(depth * 18.0f);
			var sizeMode = component.HasChildren ? "Derived" : "Manual";
			ImGui.Text($"{component.GetType().Name}: {component.Name}, Size: {sizeMode}, Radius: {component.GetRequiredRadius():F2}");

			// Local rotation slider
			var localRotation = component.LocalRotation;
			if (ImGui.SliderAngle("Rot", ref localRotation, -180, 180))
			{
				component.LocalRotation = localRotation;
			}

			// Remove button (appears first as inline with the header)
			ImGui.SameLine();
			if (ImGui.SmallButton("Remove##" + count))
			{
				if (component.Parent != null)
				{
					component.RemoveFromParent();
				}
				else
				{
					_activeBlueprint.RemoveComponent(component);
				}
			}

			// Optionally display more detailed info about each component type
			switch (component)
			{
				case RingComponent ring:
					if (ring.HasChildren)
					{
						ImGui.Text($"Derived Radius: {ring.EffectiveRadius:F2}");
					}
					else
					{
						ImGui.SliderFloat("Radius", ref ring.Radius, 0.1f, 10.0f);
					}

					ImGui.Checkbox("Outer Boundary", ref ring.IsOuterBoundary);
					break;
				case NodeComponent node:
					var nodeRadius = node.Radius;
					if (ImGui.SliderFloat("Radius", ref nodeRadius, 0.05f, 2.0f))
					{
						node.Radius = nodeRadius;
					}

					var currItem = (int)node.TargetField;
					string[] items = ["Kinetic", "Cohesive", "Spatial", "Entropy"];
					ImGui.Combo("Target Field", ref currItem, items, 4);
					node.TargetField = Enum.TryParse<AxiomaticField>(items[currItem], out var result)
						? result
						: node.TargetField;
					ImGui.Text($"Catalyst: {node.InsertedCatalyst.Name}");
					break;
				case ChordComponent chord:
					if (chord.HasChildren)
					{
						ImGui.Text($"Derived Length: {chord.GetRequiredRadius():F2}");
					}
					else
					{
						var length = chord.End.Length();
						if (ImGui.SliderFloat("Length", ref length, 0.05f, 10.0f))
						{
							var direction = chord.End == Vector2.Zero ? -Vector2.UnitY : Vector2.Normalize(chord.End);
							chord.End = direction * length;
						}
					}

					ImGui.Text($"End: {chord.End:F2}");
					break;
				case ShapeComponent shape:
					ImGui.SliderFloat("Radius", ref shape.Radius, 0.05f, 10.0f);
					ImGui.SliderInt("Sides", ref shape.Sides, 3, 12);
					break;
			}

			// Add child component buttons for parent-capable components
			if (component is RingComponent or ChordComponent)
			{
				ImGui.Separator();
				DrawAddComponentRow(component, isRoot: false);
			}

			// Snapshot children to avoid collection modification when removing
			foreach (var child in component.GetChildren().ToList())
			{
				DrawComponentControls(child, depth + 1, ref count);
			}

			ImGui.Unindent(depth * 18.0f);
			ImGui.PopID();
		}
	}

}
