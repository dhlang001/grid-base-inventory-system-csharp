using Godot;
using GridBaseInventorySystem;
using QFramework;
using System;

public partial class ItemInfoController : ColorRect, IController
{

	[Export] public Label item_name_label { get; set; }

	#region QFramework基本

	public IArchitecture GetArchitecture()
	{
		return GameArchitecture.Interface;
	}

	#endregion

	public override void _Ready()
	{
		base._Ready();
		this.Hide();
		this.RegisterEvent<SigItemFocusedEvent>(SigItemFocused).UnRegisterWhenNodeExitTree(this);
		this.RegisterEvent<SigItemFocusLostEvent>(SigItemFocusLost).UnRegisterWhenNodeExitTree(this);
	}

	public override void _PhysicsProcess(double delta)
	{
		base._PhysicsProcess(delta);
		Position = this.GetGlobalMousePosition() + (Vector2.One * 5);
	}

	private void SigItemFocused(SigItemFocusedEvent e)
	{
		this.Show();
		var isShop = this.SendQuery(new IsShopContainerQuery(e.containerName));
		item_name_label.Text = isShop ? $"[Shop] {e.itemData.ItemName}" : e.itemData.ItemName;
	}

	private void SigItemFocusLost(SigItemFocusLostEvent e)
	{
		this.Hide();
	}
}
