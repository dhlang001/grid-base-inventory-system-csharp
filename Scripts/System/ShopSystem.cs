using Godot;
using Godot.Collections;
using QFramework;

namespace GridBaseInventorySystem;

/// <summary>
/// 商店规则：铺货、购买、出售。购买/出售的背包搬运与扣费在这里编排，不再由物品 DataResource 反向调用。
/// </summary>
public partial class ShopSystem : BaseContainerSystem
{
	/// <summary>
	/// 注册商店。只有本次真正新建容器时才把 goods 深复制后铺进去；
	/// 再次显示同一个商店（或读档后重新打开场景）不会清空玩家已经买卖过的结果。
	/// </summary>
	public ContainerDataResource RegisterShop(string shopName, int columns, int rows, Array<string> avilableTypes, Array<ItemDataResource> goods)
	{
		bool alreadyExists = this.GetModel<ContainerModel>().GetContainer(shopName) != null;
		var container = RegisterContainer(shopName, columns, rows, true, avilableTypes);
		if (!alreadyExists && goods != null)
		{
			foreach (var good in goods)
			{
				if (good == null)
					continue;
				var goodCopy = good.Duplicate(true) as ItemDataResource;
				if (goodCopy != null)
					container.AddItem(goodCopy);
			}
		}
		return container;
	}

	/// <summary>
	/// 用一份新的货物替换商店当前库存（明确的“重置商店”操作用）。
	/// </summary>
	public void ReplaceGoods(string shopName, Array<ItemDataResource> goods)
	{
		var container = GetContainer(shopName);
		if (container == null)
			return;
		container.Clear();
		this.SendEvent(new SigShopRefreshEvent());
		if (goods != null)
		{
			foreach (var good in goods)
			{
				if (good == null)
					continue;
				var goodCopy = good.Duplicate(true) as ItemDataResource;
				if (goodCopy != null)
					container.AddItem(goodCopy);
			}
		}
	}

	/// <summary>
	/// 购买商店某个格子上的物品：先确认 CanBuy，再按背包注册顺序尝试放入；
	/// 有任意一个背包成功放入后，才从商店移除并向物品扣除资源。
	/// </summary>
	public bool Buy(string shopName, Vector2I gridId)
	{
		var shop = GetContainer(shopName);
		if (shop == null)
			return false;
		var item = shop.FindItemDataByGrid(gridId);
		if (item == null || !item.CanBuy())
			return false;

		var inventorySystem = this.GetSystem<InventorySystem>();
		var inventoryNames = this.GetModel<GBIS_Model>().InventoryNames;
		foreach (var targetInv in inventoryNames)
		{
			if (!inventorySystem.AddItem(targetInv, item))
				continue;
			if (shop.RemoveItem(item))
			{
				this.SendEvent(new SigInvItemRemovedEvent() { invName = shopName, itemData = item });
			}
			item.Cost();
			return true;
		}
		return false;
	}

	/// <summary>
	/// 把当前拖着的物品卖给商店。背包放不下或物品不允许出售时，物品保持拖拽状态。
	/// </summary>
	public bool Sell(string shopName)
	{
		var movingSystem = this.GetSystem<MovingItemSystem>();
		var movingItem = this.GetModel<MovingItemModel>().Item;
		if (movingItem == null)
			return false;
		var shop = GetContainer(shopName);
		if (shop == null)
			return false;
		if (!movingItem.CanSell())
			return false;

		var grids = shop.AddItem(movingItem);
		if (grids.Count == 0)
			return false;
		this.SendEvent(new SigInvItemAddedEvent() { invName = shopName, itemData = movingItem, grids = grids });
		movingItem.Sold();
		movingSystem.ClearMovingItem();
		return true;
	}

	/// <summary>
	/// 只返回商店容器（不含普通背包）。
	/// </summary>
	public ContainerDataResource GetContainer(string containerName)
	{
		if (this.GetModel<GBIS_Model>().ShopNames.Contains(containerName))
			return this.GetModel<ContainerModel>().GetContainer(containerName);
		return null;
	}
}
