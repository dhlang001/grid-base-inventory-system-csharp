using Godot;
using QFramework;

namespace GridBaseInventorySystem;

/// <summary>
/// 按名字读取容器数据（背包、商店都适用），只读，不改变打开状态。
/// </summary>
public sealed class GetContainerQuery : AbstractQuery<ContainerDataResource>
{
	private readonly string _containerName;

	public GetContainerQuery(string containerName)
	{
		_containerName = containerName;
	}

	protected override ContainerDataResource OnDo()
	{
		return this.GetModel<ContainerModel>().GetContainer(_containerName);
	}
}

/// <summary>
/// 读取一个容器某个格子上的物品（只有格子，不判断容器是背包还是商店）。
/// </summary>
public sealed class FindItemDataByGridQuery : AbstractQuery<ItemDataResource>
{
	private readonly string _containerName;
	private readonly Vector2I _gridId;

	public FindItemDataByGridQuery(string containerName, Vector2I gridId)
	{
		_containerName = containerName;
		_gridId = gridId;
	}

	protected override ItemDataResource OnDo()
	{
		var container = this.GetModel<ContainerModel>().GetContainer(_containerName);
		return container?.FindItemDataByGrid(_gridId);
	}
}

/// <summary>
/// 读取装备槽数据。
/// </summary>
public sealed class GetEquipmentSlotQuery : AbstractQuery<EquipmentSlotDataResource>
{
	private readonly string _slotName;

	public GetEquipmentSlotQuery(string slotName)
	{
		_slotName = slotName;
	}

	protected override EquipmentSlotDataResource OnDo()
	{
		return this.GetModel<EquipmentModel>().GetSlot(_slotName);
	}
}
