using Godot;
using Godot.Collections;
using QFramework;

namespace GridBaseInventorySystem;

public partial class ShopSystem : BaseContainerSystem
{
	/// <summary>
	/// 加载货物
	/// </summary>
	/// <param name="shopName"></param>
	/// <param name="goods"></param>
	public void LoadGoods(string shopName, Array<ItemDataResource> goods)
	{
		foreach (var good in goods)
		{
			this.GetModel<ContainerModel>().GetContainer(shopName).AddItem((ItemDataResource)good.Duplicate());
		}
	}

	/// <summary>
	/// 购买物品
	/// </summary>
	/// <param name="shopName"></param>
	/// <param name="item"></param>
	/// <returns></returns>
	public bool Buy(string shopName, ItemDataResource item)
	{
		return item.Buy();
	}

	/// <summary>
	/// 出售物品
	/// </summary>
	/// <param name="item"></param>
	/// <returns></returns>
	public bool Sell(ItemDataResource item)
	{
		if (item.CanSell())
		{
			item.Sold();
			this.GetSystem<MovingItemSystem>().ClearMovingItem();
			return true;
		}
		return false;
	}

	/// <summary>
	/// 根据商店名称获取商店
	/// </summary>
	/// <param name="containerName"></param>
	/// <returns></returns>
	public ContainerDataResource GetContainer(string containerName)
	{
		if (this.GetModel<GBIS_Model>().ShopNames.Contains(containerName))
			return this.GetModel<ContainerModel>().GetContainer(containerName);
		return null;
	}
}
