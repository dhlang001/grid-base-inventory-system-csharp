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

		this.GetSystem<ItemFocusSystem>().ItemLoseFocus();

		// 处理点击动作
		if (@event.IsActionPressed(this.GetModel<GBIS_Model>().InputClick))
		{
			if (HasTaken)
			{
				if (this.GetSystem<MovingItemSystem>().MovingItem == null)
				{
					this.GetSystem<MovingItemSystem>().MoveItemByGrid(_containerView.ContainerName, GridId, Offset, _size);
				}
				else if (this.GetSystem<MovingItemSystem>().MovingItem is StackableDataResource)
				{
					this.GetSystem<InventorySystem>().StackMovingItem(_containerView.ContainerName, GridId);
				}
				_containerView.GridHover(GridId);
			}
			else
			{
				this.GetSystem<InventorySystem>().PlaceMovingItem(_containerView.ContainerName, GridId);
			}
			return;
		}

		// 如果不是点击动作且格子没有物品，直接返回
		if (!HasTaken)
			return;

		if (@event.IsActionPressed(this.GetModel<GBIS_Model>().InputQuickMove))
		{
			this.GetSystem<InventorySystem>().QuickMove(_containerView.ContainerName, GridId);
		}
		else if (@event.IsActionPressed(this.GetModel<GBIS_Model>().InputUse))
		{
			this.GetSystem<InventorySystem>().UseItem(_containerView.ContainerName, GridId);
		}
		else if (@event.IsActionPressed(this.GetModel<GBIS_Model>().InputSplit) && this.GetSystem<MovingItemSystem>().MovingItem == null)
		{
			this.GetSystem<InventorySystem>().SplitItem(_containerView.ContainerName, GridId, Offset, _size);
		}
	}
}
