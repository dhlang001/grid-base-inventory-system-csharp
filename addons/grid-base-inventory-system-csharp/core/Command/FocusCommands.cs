using QFramework;

namespace GridBaseInventorySystem;

/// <summary>
/// 设置当前焦点物品并通知物品信息提示。
/// </summary>
public class FocusItemCommand : AbstractCommand
{
	private readonly ItemDataResource _itemData;
	private readonly string _containerName;

	public FocusItemCommand(ItemDataResource itemData, string containerName)
	{
		_itemData = itemData;
		_containerName = containerName;
	}

	protected override void OnExecute()
	{
		this.GetSystem<ItemFocusSystem>().FocusItem(_itemData, _containerName);
	}
}

/// <summary>
/// 清掉当前焦点物品。
/// </summary>
public class LoseItemFocusCommand : AbstractCommand
{
	protected override void OnExecute()
	{
		this.GetSystem<ItemFocusSystem>().ItemLoseFocus();
	}
}
