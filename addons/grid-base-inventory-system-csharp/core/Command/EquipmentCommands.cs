using Godot.Collections;
using QFramework;

namespace GridBaseInventorySystem;

/// <summary>
/// 注册装备槽；重名时检查类型配置是否完全一致。
/// </summary>
public class RegisterSlotCommand : AbstractCommand<bool>
{
	private readonly string _slotName;
	private readonly Array<string> _avilableTypes;

	public RegisterSlotCommand(string slotName, Array<string> avilableTypes)
	{
		_slotName = slotName;
		_avilableTypes = avilableTypes;
	}

	protected override bool OnExecute()
	{
		return this.GetSystem<EquipmentSystem>().RegisterSlot(_slotName, _avilableTypes);
	}
}

/// <summary>
/// 把装备槽标记为已打开或已关闭。
/// </summary>
public class SetSlotOpenedCommand : AbstractCommand
{
	private readonly string _slotName;
	private readonly bool _opened;

	public SetSlotOpenedCommand(string slotName, bool opened)
	{
		_slotName = slotName;
		_opened = opened;
	}

	protected override void OnExecute()
	{
		var openedList = this.GetModel<GBIS_Model>().OpenedEquipmentSlots;
		if (_opened)
		{
			if (!openedList.Contains(_slotName))
				openedList.Add(_slotName);
			return;
		}
		openedList.Remove(_slotName);
		this.GetSystem<ItemFocusSystem>().LostByContainerClose(_slotName);
	}
}

/// <summary>
/// 把当前拖着的物品穿到指定装备槽。
/// </summary>
public class EquipMovingItemCommand : AbstractCommand<bool>
{
	private readonly string _slotName;

	public EquipMovingItemCommand(string slotName)
	{
		_slotName = slotName;
	}

	protected override bool OnExecute()
	{
		return this.GetSystem<EquipmentSystem>().EquipMovingItem(_slotName);
	}
}

/// <summary>
/// 脱掉指定装备槽内的装备，返回被放回背包的物品（失败返回 null）。
/// </summary>
public class UnequipSlotCommand : AbstractCommand<ItemDataResource>
{
	private readonly string _slotName;

	public UnequipSlotCommand(string slotName)
	{
		_slotName = slotName;
	}

	protected override ItemDataResource OnExecute()
	{
		return this.GetSystem<EquipmentSystem>().Unequip(_slotName);
	}
}

/// <summary>
/// 把装备槽里的装备拿起来拖动。
/// </summary>
public class PickUpEquippedItemCommand : AbstractCommand<bool>
{
	private readonly string _slotName;
	private readonly int _baseSize;

	public PickUpEquippedItemCommand(string slotName, int baseSize)
	{
		_slotName = slotName;
		_baseSize = baseSize;
	}

	protected override bool OnExecute()
	{
		return this.GetSystem<EquipmentSystem>().MoveItem(_slotName, _baseSize);
	}
}
