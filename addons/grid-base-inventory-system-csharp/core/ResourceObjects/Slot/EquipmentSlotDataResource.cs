using Godot;
using Godot.Collections;

namespace GridBaseInventorySystem;

/// <summary>
/// 装备槽数据类，管理穿脱装备
/// </summary>
public partial class EquipmentSlotDataResource : Resource
{
	/// <summary>
	/// 已装备的物品，未装备时null，可用于检测是否有装备
	/// </summary>
	[Export] public ItemDataResource EquippedItem { get; set; }
	/// <summary>
	/// 允许装备的物品类型，对应ItemDataResource.type
	/// </summary>
	[Export] public Array<string> AvilableTypes { get; set; } = new();
	/// <summary>
	/// 装备槽的名字
	/// </summary>
	[Export] public string SlotName { get; set; }

	public EquipmentSlotDataResource() { }

	/// <summary>
	/// 构造函数
	/// </summary>
	/// <param name="slotName"></param>
	/// <param name="avilableTypes"></param>
	public void Init(string slotName, Array<string> avilableTypes)
	{
		SlotName = slotName;
		AvilableTypes = avilableTypes == null ? new Array<string>() : new Array<string>(avilableTypes);
	}
}
