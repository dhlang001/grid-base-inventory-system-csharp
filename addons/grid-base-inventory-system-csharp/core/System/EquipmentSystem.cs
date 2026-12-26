using Godot;
using Godot.Collections;
using QFramework;

namespace GridBaseInventorySystem;

/// <summary>
/// 装备槽规则：注册槽、穿戴、脱下、拿着装备拖动。
/// 槽本身的 EquippedItem 仍在 EquipmentSlotDataResource 里，但何时允许修改由这里决定。
/// </summary>
public partial class EquipmentSystem : AbstractSystem
{

	#region QFramework基本

	protected override void OnInit()
	{

	}

	#endregion

	/// <summary>
	/// 获取指定名称的装备槽。
	/// </summary>
	public EquipmentSlotDataResource GetSlot(string slotName)
	{
		return this.GetModel<EquipmentModel>().GetSlot(slotName);
	}

	/// <summary>
	/// 注册装备槽。重名时只检查类型配置是否与已存在的完全一致（含顺序）。
	/// </summary>
	public bool RegisterSlot(string slotName, Array<string> avilableTypes)
	{
		avilableTypes ??= new Array<string> { "ANY" };
		var model = this.GetModel<EquipmentModel>();
		var existing = model.GetSlot(slotName);
		if (existing != null)
		{
			if (avilableTypes.Count != existing.AvilableTypes.Count)
				return false;
			for (int i = 0; i < avilableTypes.Count; i++)
			{
				if (avilableTypes[i] != existing.AvilableTypes[i])
					return false;
			}
			return true;
		}
		var newSlot = new EquipmentSlotDataResource();
		newSlot.Init(slotName, avilableTypes);
		model.SetSlot(slotName, newSlot);
		return true;
	}

	/// <summary>
	/// 这个槽当前能否装备这个物品：槽必须存在且为空，物品必须是 EquipmentDataResource，
	/// 槽的类型配置允许，并且物品自己的 TestNeed 通过。
	/// </summary>
	public bool IsItemAvilable(EquipmentSlotDataResource slot, ItemDataResource itemData)
	{
		if (slot == null || slot.EquippedItem != null)
			return false;
		if (itemData is not EquipmentDataResource equipment)
			return false;
		if (!slot.AvilableTypes.Contains("ANY") && !slot.AvilableTypes.Contains(itemData.Type))
			return false;
		return equipment.TestNeed(slot.SlotName);
	}

	/// <summary>
	/// 尝试把物品穿到第一个已打开、且能装备它的空槽。
	/// </summary>
	public bool TryEquip(ItemDataResource itemData)
	{
		if (itemData is not EquipmentDataResource)
			return false;
		var openedSlots = this.GetModel<GBIS_Model>().OpenedEquipmentSlots;
		foreach (var slotName in new Array<string>(openedSlots))
		{
			if (EquipTo(slotName, itemData))
				return true;
		}
		return false;
	}

	/// <summary>
	/// 把物品穿到指定装备槽，成功后发 SigSlotItemEquippedEvent 并调用物品的 Equipped 钩子。
	/// </summary>
	public bool EquipTo(string slotName, ItemDataResource itemData)
	{
		var slot = GetSlot(slotName);
		if (!IsItemAvilable(slot, itemData))
			return false;
		slot.EquippedItem = itemData;
		((EquipmentDataResource)itemData).Equipped(slot.SlotName);
		this.SendEvent(new SigSlotItemEquippedEvent() { slotName = slotName, itemData = itemData });
		return true;
	}

	/// <summary>
	/// 把当前拖着的物品穿到指定装备槽，成功后结束拖拽。
	/// </summary>
	public bool EquipMovingItem(string slotName)
	{
		var movingItem = this.GetModel<MovingItemModel>().Item;
		if (movingItem == null)
			return false;
		if (!EquipTo(slotName, movingItem))
			return false;
		this.GetSystem<MovingItemSystem>().ClearMovingItem();
		return true;
	}

	/// <summary>
	/// 脱掉装备：按已打开容器的逆序找第一个能放下的背包；都放不下就保持穿戴。
	/// </summary>
	public ItemDataResource Unequip(string slotName)
	{
		var slot = GetSlot(slotName);
		var itemData = slot?.EquippedItem;
		if (itemData == null || itemData is not EquipmentDataResource equipment)
			return null;

		var inventorySystem = this.GetSystem<InventorySystem>();
		var openedContainers = new Array<string>(this.GetModel<GBIS_Model>().OpenedContainers);
		// 原来的 GDScript 用 reverse() 弹出最后一个，这里等价为从最后一个往前走。
		for (int i = openedContainers.Count - 1; i >= 0; i--)
		{
			var currentInventory = openedContainers[i];
			if (!this.GetModel<GBIS_Model>().InventoryNames.Contains(currentInventory))
				continue;
			if (!inventorySystem.AddItem(currentInventory, itemData))
				continue;
			equipment.Unequipped(slotName);
			slot.EquippedItem = null;
			this.SendEvent(new SigSlotItemUnequippedEvent() { slotName = slotName, itemData = itemData });
			return itemData;
		}
		return null;
	}

	/// <summary>
	/// 从装备槽把装备拿起来拖动（不经过背包，可直接放别的槽/背包/商店/丢弃区）。
	/// </summary>
	public bool MoveItem(string slotName, int baseSize)
	{
		var movingSystem = this.GetSystem<MovingItemSystem>();
		if (movingSystem.IsMoving())
		{
			GD.PushError("Already had moving item.");
			return false;
		}
		var slot = GetSlot(slotName);
		var itemData = slot?.EquippedItem;
		if (itemData == null || itemData is not EquipmentDataResource equipment)
			return false;

		equipment.Unequipped(slotName);
		slot.EquippedItem = null;
		if (!movingSystem.BeginMoving(itemData, Vector2I.Zero, baseSize))
			return false;
		this.SendEvent(new SigSlotItemUnequippedEvent() { slotName = slotName, itemData = itemData });
		return true;
	}
}
