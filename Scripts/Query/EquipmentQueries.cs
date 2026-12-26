using QFramework;

namespace GridBaseInventorySystem;

/// <summary>
/// 询问指定装备槽当前能否装备这件物品（槽存在、为空、类型匹配、TestNeed 通过）。
/// </summary>
public sealed class CanEquipToSlotQuery : AbstractQuery<bool>
{
	private readonly string _slotName;
	private readonly ItemDataResource _itemData;

	public CanEquipToSlotQuery(string slotName, ItemDataResource itemData)
	{
		_slotName = slotName;
		_itemData = itemData;
	}

	protected override bool OnDo()
	{
		var slot = this.GetModel<EquipmentModel>().GetSlot(_slotName);
		return this.GetSystem<EquipmentSystem>().IsItemAvilable(slot, _itemData);
	}
}
