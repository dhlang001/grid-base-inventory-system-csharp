using Godot;
using QFramework;

namespace GridBaseInventorySystem;

/// <summary>
/// 正在拖动的物品的状态规则。不创建节点、不管 CanvasLayer 或鼠标跟随，那属于 MovingItemController。
/// </summary>
public partial class MovingItemSystem : AbstractSystem
{

	#region QFramework基本

	protected override void OnInit()
	{

	}

	#endregion

	public bool IsMoving()
	{
		return this.GetModel<MovingItemModel>().IsMoving;
	}

	/// <summary>
	/// 开始拖动一个物品。会先清掉物品焦点，再记录状态并发 SigMovingItemStartedEvent。
	/// </summary>
	public bool BeginMoving(ItemDataResource itemData, Vector2I offset, int baseSize)
	{
		var model = this.GetModel<MovingItemModel>();
		if (itemData == null || model.IsMoving)
			return false;

		this.GetSystem<ItemFocusSystem>().ItemLoseFocus();
		model.Set(itemData, offset, baseSize);
		this.SendEvent(new SigMovingItemStartedEvent() { itemData = itemData, offset = offset, baseSize = baseSize });
		return true;
	}

	/// <summary>
	/// 结束拖动。空闲时调用安全无操作。
	/// </summary>
	public void ClearMovingItem()
	{
		var model = this.GetModel<MovingItemModel>();
		if (!model.IsMoving)
			return;
		var itemData = model.Item;
		model.Clear();
		this.SendEvent(new SigMovingItemEndedEvent() { itemData = itemData });
	}

	/// <summary>
	/// 把当前拖着的物品丢到丢弃区：先问 CanDrop，再调用 Drop，最后清空拖拽状态。
	/// </summary>
	public bool DropMovingItem()
	{
		var model = this.GetModel<MovingItemModel>();
		var itemData = model.Item;
		if (itemData == null || !itemData.CanDrop())
			return false;
		itemData.Drop();
		ClearMovingItem();
		return true;
	}
}
