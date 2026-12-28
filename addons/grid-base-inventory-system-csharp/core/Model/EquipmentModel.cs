using QFramework;

namespace GridBaseInventorySystem;

/// <summary>
/// 装备槽数据的持有者。只存数据，不实现装备规则。
/// </summary>
public class EquipmentModel : AbstractModel
{
	/// <summary>
	/// 可序列化的装备槽存档数据。
	/// </summary>
	public EquipmentSaveDataResource SaveData { get; private set; } = new();

	#region QFramework基本

	protected override void OnInit()
	{
		SaveData ??= new EquipmentSaveDataResource();
	}

	#endregion

	public EquipmentSlotDataResource GetSlot(string slotName)
	{
		if (SaveData.SlotDataMap.TryGetValue(slotName, out var data))
		{
			return data;
		}
		else
		{
			return null;
		}
	}

	public void SetSlot(string slotName, EquipmentSlotDataResource slot)
	{
		SaveData.SlotDataMap[slotName] = slot;
	}

	/// <summary>
	/// 用读档得到的整份数据替换当前数据。
	/// </summary>
	public bool ReplaceSaveData(EquipmentSaveDataResource data)
	{
		if (data == null)
		{
			return false;
		}

		SaveData = data;
		return true;
	}
}
