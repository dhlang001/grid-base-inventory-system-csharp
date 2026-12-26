using Godot;
using Godot.Collections;
using QFramework;

namespace GridBaseInventorySystem;

/// <summary>
/// 背包和商店共用的容器规则。只管容器与格子，不负责存档、显示或输入。
/// </summary>
public partial class BaseContainerSystem : AbstractSystem
{

	#region QFramework基本

	protected override void OnInit()
	{

	}

	#endregion

	/// <summary>
	/// 注册一个容器。重名时返回已存在的容器，不会覆盖玩家已有物品。
	/// </summary>
	protected ContainerDataResource RegisterContainer(string containerName, int columns, int rows, bool isShop, Array<string> avilableTypes = null)
	{
		var gbisModel = this.GetModel<GBIS_Model>();
		if (isShop)
		{
			if (!gbisModel.ShopNames.Contains(containerName))
				gbisModel.ShopNames.Add(containerName);
		}
		else
		{
			if (!gbisModel.InventoryNames.Contains(containerName))
				gbisModel.InventoryNames.Add(containerName);
		}

		var containerModel = this.GetModel<ContainerModel>();
		var existing = containerModel.GetContainer(containerName);
		if (existing != null)
			return existing;

		var container = new ContainerDataResource();
		container.Init(containerName, columns, rows, avilableTypes ?? new Array<string> { "ANY" });
		containerModel.SetContainer(containerName, container);
		return container;
	}

	/// <summary>
	/// 通过物品名称找容器内所有同名物品实例。
	/// </summary>
	public Array<ItemDataResource> FindItemDataByItemName(string containerName, string itemName)
	{
		var container = this.GetModel<ContainerModel>().GetContainer(containerName);
		return container != null ? container.FindItemDataByItemName(itemName) : new Array<ItemDataResource>();
	}

	/// <summary>
	/// 通过格子找物品，容器不存在时安全返回 null。
	/// </summary>
	public ItemDataResource FindItemDataByGrid(string containerName, Vector2I gridId)
	{
		return this.GetModel<ContainerModel>().GetContainer(containerName)?.FindItemDataByGrid(gridId);
	}

	/// <summary>
	/// 把物品放到指定格子上（格子是鼠标下的格子，需减去拖拽偏移得到左上角）。
	/// </summary>
	protected bool PlaceTo(string containerName, ItemDataResource itemData, Vector2I gridId)
	{
		if (itemData == null)
			return false;
		var container = this.GetModel<ContainerModel>().GetContainer(containerName);
		if (container == null)
			return false;
		var origin = gridId - this.GetModel<MovingItemModel>().Offset;
		var grids = container.TryAddToGrid(itemData, origin);
		if (grids.Count == 0)
			return false;
		this.SendEvent(new SigInvItemAddedEvent() { invName = containerName, itemData = itemData, grids = grids });
		return true;
	}
}
