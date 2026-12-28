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
	/// 注册商店，并按原版 GBIS 商店视图的 _ready 行为重新铺货：
	/// 每次登记都先清空该商店，再把 goods 深复制后放进去。
	/// 因此重新进入同一个商店场景会恢复成初始货物，买卖不会消耗货架上的商品。
	/// </summary>
	public ContainerDataResource RegisterShop(string shopName, int columns, int rows, Array<string> avilableTypes, Array<ItemDataResource> goods)
	{
		var container = RegisterContainer(shopName, columns, rows, true, avilableTypes);
		container.Clear();
		if (goods != null)
		{
			foreach (var good in goods)
			{
				if (good == null)
				{
					continue;
				}
				var goodCopy = good.Duplicate(true) as ItemDataResource;
				if (goodCopy != null)
				{
					container.AddItem(goodCopy);
				}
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
				{
					continue;
				}
				var goodCopy = good.Duplicate(true) as ItemDataResource;
				if (goodCopy != null)
				{
					container.AddItem(goodCopy);
				}
			}
		}
	}

	/// <summary>
	/// 购买商店某个格子上的物品，对应原版 ItemData.buy()：
	/// 先确认 CanBuy，再按背包注册顺序尝试放入副本（InventorySystem.AddItem 内部会复制）；
	/// 有任意一个背包成功放入后向物品扣除资源并返回 true。
	/// 原版商店买货不消耗货架上的商品，所以这里不移除商店里的物品，也不发移除事件。
	/// </summary>
	public bool Buy(string shopName, Vector2I gridId)
	{
		var shop = GetContainer(shopName);
		if (shop == null)
		{
			return false;
		}
		var item = shop.FindItemDataByGrid(gridId);
		if (item == null || !item.CanBuy())
		{
			return false;
		}

		var inventorySystem = this.GetSystem<InventorySystem>();
		var inventoryNames = this.GetModel<GBIS_Model>().InventoryNames;
		foreach (var targetInv in inventoryNames)
		{
			if (!inventorySystem.AddItem(targetInv, item))
			{
				continue;
			}
			item.Cost();
			return true;
		}
		return false;
	}

	/// <summary>
	/// 把当前拖着的物品卖给商店，对应原版 ShopService.sell()：
	/// 物品允许出售时调用 Sold() 并清空拖拽状态；原版不会把卖掉的物品放进商店货架。
	/// 不允许出售时物品保持拖拽状态。
	/// </summary>
	public bool Sell(string shopName)
	{
		var movingSystem = this.GetSystem<MovingItemSystem>();
		var movingItem = this.GetModel<MovingItemModel>().Item;
		if (movingItem == null)
		{
			return false;
		}
		var shop = GetContainer(shopName);
		if (shop == null)
		{
			return false;
		}
		if (!movingItem.CanSell())
		{
			return false;
		}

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
		{
			return this.GetModel<ContainerModel>().GetContainer(containerName);
		}
		return null;
	}

}
