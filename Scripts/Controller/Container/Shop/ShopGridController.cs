using Godot;
using QFramework;

namespace GridBaseInventorySystem;

/// <summary>
/// 商店格子视图，用于绘制格子
/// </summary>
public partial class ShopGridController : BaseGridController
{
	public ShopGridController() { }

	public ShopGridController(BaseContainerController containerView, Vector2I gridId, int size, int borderSize, Color borderColor, Color emptyColor, Color takenColor, Color conflictColor, Color avilableColor)
		: base(containerView, gridId, size, borderSize, borderColor, emptyColor, takenColor, conflictColor, avilableColor) { }

	public override void _GuiInput(InputEvent @event)
	{
		if (@event.IsActionPressed(this.GetModel<GBIS_Model>().InputClick))
		{
			if (HasTaken)
			{
				if (this.GetSystem<MovingItemSystem>().MovingItem == null)
				{
					var item = this.GetSystem<ShopSystem>().FindItemDataByGrid(_containerView.ContainerName, GridId);
					this.GetSystem<ShopSystem>().Buy(_containerView.ContainerName, item);
				}
			}
			else if (this.GetSystem<GBIS_System>().HasMovingItem())
			{
				this.GetSystem<ShopSystem>().Sell(this.GetSystem<MovingItemSystem>().MovingItem);
			}
		}
	}
}
