using Godot;
using QFramework;

namespace GridBaseInventorySystem;

/// <summary>
/// 丢弃物品视图，加到场景中即可，会自动全屏并移到最底层
/// </summary>
[Tool]
public partial class DropAreaController : Control, IController
{

	public IArchitecture GetArchitecture()
	{
		return GameArchitecture.Interface;
	}

	public override void _Ready()
	{
		if (!Engine.IsEditorHint())
		{
			this.GetSystem<MovingItemSystem>().DropAreaController = this;
		}
		MouseFilter = Control.MouseFilterEnum.Stop;
		CallDeferred(MethodName.Resize);
		Hide();
	}

	/// <summary>
	/// 防呆，自动移到最底层，防止挡住背包导致无法放置
	/// </summary>
	public void Resize()
	{
		if (IsInsideTree())
		{
			Size = GetTree().Root.Size;
			GetParent().MoveChild(this, 0);
		}
	}

	public override void _GuiInput(InputEvent @event)
	{
		if (@event.IsActionPressed(this.GetModel<GBIS_Model>().InputClick))
		{
			if (this.GetSystem<GBIS_System>().HasMovingItem() && this.GetSystem<MovingItemSystem>().MovingItem.CanDrop())
			{
				this.GetSystem<MovingItemSystem>().MovingItem.Drop();
				this.GetSystem<MovingItemSystem>().ClearMovingItem();
			}
		}
	}
}
