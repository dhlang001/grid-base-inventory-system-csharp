using Godot;
using QFramework;

namespace GridBaseInventorySystem;

/// <summary>
/// 向背包添加一份物品副本。
/// </summary>
public class AddItemCommand : AbstractCommand<bool>
{
	private readonly string _invName;
	private readonly ItemDataResource _itemData;

	public AddItemCommand(string invName, ItemDataResource itemData)
	{
		_invName = invName;
		_itemData = itemData;
	}

	protected override bool OnExecute()
	{
		return this.GetSystem<InventorySystem>().AddItem(_invName, _itemData);
	}
}

/// <summary>
/// 从背包格子拿起物品，进入拖拽状态。
/// </summary>
public class PickUpItemCommand : AbstractCommand<bool>
{
	private readonly string _invName;
	private readonly Vector2I _gridId;
	private readonly Vector2I _offset;
	private readonly int _baseSize;

	public PickUpItemCommand(string invName, Vector2I gridId, Vector2I offset, int baseSize)
	{
		_invName = invName;
		_gridId = gridId;
		_offset = offset;
		_baseSize = baseSize;
	}

	protected override bool OnExecute()
	{
		return this.GetSystem<InventorySystem>().PickUpItem(_invName, _gridId, _offset, _baseSize);
	}
}

/// <summary>
/// 把当前拖着的物品放到背包指定格子。
/// </summary>
public class PlaceMovingItemCommand : AbstractCommand<bool>
{
	private readonly string _invName;
	private readonly Vector2I _gridId;

	public PlaceMovingItemCommand(string invName, Vector2I gridId)
	{
		_invName = invName;
		_gridId = gridId;
	}

	protected override bool OnExecute()
	{
		return this.GetSystem<InventorySystem>().PlaceMovingItem(_invName, _gridId);
	}
}

/// <summary>
/// 把拖着的堆叠物品并入点击格上的同名堆。
/// </summary>
public class StackMovingItemCommand : AbstractCommand<bool>
{
	private readonly string _invName;
	private readonly Vector2I _gridId;

	public StackMovingItemCommand(string invName, Vector2I gridId)
	{
		_invName = invName;
		_gridId = gridId;
	}

	protected override bool OnExecute()
	{
		return this.GetSystem<InventorySystem>().StackMovingItem(_invName, _gridId);
	}
}

/// <summary>
/// 分割背包格子上的一堆物品，并把新分出的一堆放上鼠标。
/// </summary>
public class SplitItemCommand : AbstractCommand<ItemDataResource>
{
	private readonly string _invName;
	private readonly Vector2I _gridId;
	private readonly Vector2I _offset;
	private readonly int _baseSize;

	public SplitItemCommand(string invName, Vector2I gridId, Vector2I offset, int baseSize)
	{
		_invName = invName;
		_gridId = gridId;
		_offset = offset;
		_baseSize = baseSize;
	}

	protected override ItemDataResource OnExecute()
	{
		return this.GetSystem<InventorySystem>().SplitItem(_invName, _gridId, _offset, _baseSize);
	}
}

/// <summary>
/// 把背包格子上的物品快速移动到已打开且有快速移动关系的背包。
/// </summary>
public class QuickMoveCommand : AbstractCommand
{
	private readonly string _invName;
	private readonly Vector2I _gridId;

	public QuickMoveCommand(string invName, Vector2I gridId)
	{
		_invName = invName;
		_gridId = gridId;
	}

	protected override void OnExecute()
	{
		this.GetSystem<InventorySystem>().QuickMove(_invName, _gridId);
	}
}

/// <summary>
/// 使用背包格子上的物品（装备或消耗品）。
/// </summary>
public class UseItemCommand : AbstractCommand<bool>
{
	private readonly string _invName;
	private readonly Vector2I _gridId;

	public UseItemCommand(string invName, Vector2I gridId)
	{
		_invName = invName;
		_gridId = gridId;
	}

	protected override bool OnExecute()
	{
		return this.GetSystem<InventorySystem>().UseItem(_invName, _gridId);
	}
}

/// <summary>
/// 把当前拖着的物品丢到丢弃区。
/// </summary>
public class DropMovingItemCommand : AbstractCommand<bool>
{
	protected override bool OnExecute()
	{
		return this.GetSystem<MovingItemSystem>().DropMovingItem();
	}
}
