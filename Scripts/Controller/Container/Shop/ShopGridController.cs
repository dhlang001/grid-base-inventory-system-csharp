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
		var input = this.SendQuery(new GetInputSettingsQuery());
		if (@event.IsActionPressed(input.Click))
		{
			if (HasTaken)
			{
				if (!this.SendQuery(new GetMovingItemStateQuery()).IsMoving)
					this.SendCommand(new BuyItemCommand(_containerView.ContainerName, GridId));
			}
			else if (this.SendQuery(new GetMovingItemStateQuery()).IsMoving)
			{
				this.SendCommand(new SellMovingItemCommand(_containerView.ContainerName));
			}
		}
	}
}
