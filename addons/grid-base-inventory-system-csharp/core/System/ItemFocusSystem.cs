using QFramework;

namespace GridBaseInventorySystem;

/// <summary>
/// 物品焦点规则：同一时间只提示一个物品；拖动中不显示提示；关闭所在容器或加载新存档时清掉提示。
/// </summary>
public partial class ItemFocusSystem : AbstractSystem
{

	#region QFramework基本

	protected override void OnInit()
	{

	}

	#endregion

	public void FocusItem(ItemDataResource itemData, string containerName)
	{
		if (itemData == null)
		{
			ItemLoseFocus();
			return;
		}
		// 拖着东西时不显示物品提示。
		if (this.GetModel<MovingItemModel>().IsMoving)
			return;

		var model = this.GetModel<ItemFocusModel>();
		if (ReferenceEquals(model.Item, itemData) && model.ContainerName == containerName)
			return;

		model.Set(itemData, containerName);
		this.SendEvent(new SigItemFocusedEvent() { itemData = itemData, containerName = containerName });
	}

	public void ItemLoseFocus()
	{
		var model = this.GetModel<ItemFocusModel>();
		if (model.Item == null)
			return;
		var itemData = model.Item;
		model.Clear();
		this.SendEvent(new SigItemFocusLostEvent() { itemData = itemData });
	}

	public void LostByContainerClose(string containerName)
	{
		if (this.GetModel<ItemFocusModel>().ContainerName != containerName)
			return;
		ItemLoseFocus();
	}

}
