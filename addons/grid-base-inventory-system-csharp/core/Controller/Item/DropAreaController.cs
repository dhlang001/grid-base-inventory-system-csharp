using Godot;
using QFramework;

namespace GridBaseInventorySystem;

/// <summary>
/// 丢弃物品视图，加到场景中即可，会自动全屏并移到最底层
/// </summary>
#if TOOLS
[Tool]
#endif
public partial class DropAreaController : Control, IController
{

	#region QFramework基本

	public IArchitecture GetArchitecture()
	{
		return GameArchitecture.Interface;
	}

	#endregion

	public override void _Ready()
	{
		if (!Engine.IsEditorHint())
		{
			// 丢弃区平时隐藏、不接收输入；只有真正拿起物品时才出现。
			this.RegisterEvent<SigMovingItemStartedEvent>(e => Show()).UnRegisterWhenNodeExitTree(this);
			this.RegisterEvent<SigMovingItemEndedEvent>(e => Hide()).UnRegisterWhenNodeExitTree(this);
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
		var input = this.SendQuery(new GetInputSettingsQuery());
		if (@event.IsActionPressed(input.Click))
		{
			// CanDrop 的判断、调用 Drop、结束拖拽都在 System 里完成。
			this.SendCommand(new DropMovingItemCommand());
		}
	}
}
