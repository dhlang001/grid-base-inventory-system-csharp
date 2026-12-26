using Godot;
using QFramework;

namespace GridBaseInventorySystem;

/// <summary>
/// 格子视图，用于绘制格子
/// </summary>
public partial class InventoryGridController : BaseGridController
{
	public InventoryGridController() { }

	public InventoryGridController(BaseContainerController containerView, Vector2I gridId, int size, int borderSize, Color borderColor, Color emptyColor, Color takenColor, Color conflictColor, Color avilableColor)
		: base(containerView, gridId, size, borderSize, borderColor, emptyColor, takenColor, conflictColor, avilableColor) { }

	public override void _GuiInput(InputEvent @event)
	{
		base._GuiInput(@event);
		if (!@event.IsPressed())
			return;

		this.SendCommand(new LoseItemFocusCommand());
		var input = this.SendQuery(new GetInputSettingsQuery());
		var containerName = _containerView.ContainerName;

		// 处理点击动作
		if (@event.IsActionPressed(input.Click))
		{
			if (HasTaken)
			{
				var movingState = this.SendQuery(new GetMovingItemStateQuery());
				if (!movingState.IsMoving)
				{
					this.SendCommand(new PickUpItemCommand(containerName, GridId, Offset, _size));
				}
				else if (movingState.Item is StackableDataResource)
				{
					this.SendCommand(new StackMovingItemCommand(containerName, GridId));
				}
				_containerView.GridHover(GridId);
			}
			else
			{
				this.SendCommand(new PlaceMovingItemCommand(containerName, GridId));
			}
			return;
		}

		// 如果不是点击动作且格子没有物品，直接返回
		if (!HasTaken)
			return;

		if (@event.IsActionPressed(input.QuickMove))
		{
			this.SendCommand(new QuickMoveCommand(containerName, GridId));
		}
		else if (@event.IsActionPressed(input.Use))
		{
			this.SendCommand(new UseItemCommand(containerName, GridId));
		}
		else if (@event.IsActionPressed(input.Split) && !this.SendQuery(new GetMovingItemStateQuery()).IsMoving)
		{
			this.SendCommand(new SplitItemCommand(containerName, GridId, Offset, _size));
		}
	}
}
