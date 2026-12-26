using Godot;
using QFramework;

namespace GridBaseInventorySystem;

/// <summary>
/// GBIS 的存档入口与全局刷新入口。具体容器/装备规则在各自的 System 中。
/// 存档写到 user:// 而不是 res://，导出后的游戏才能正常保存。
/// </summary>
public partial class GBIS_System : AbstractSystem
{

	#region QFramework基本

	protected override void OnInit()
	{

	}

	#endregion

	/// <summary>
	/// 保存所有容器和装备槽。返回两份文件是否都保存成功。
	/// </summary>
	public bool SaveData()
	{
		var gbisModel = this.GetModel<GBIS_Model>();
		var saveFolder = gbisModel.CurrentSavePath;
		var errDir = DirAccess.MakeDirRecursiveAbsolute(ProjectSettings.GlobalizePath(saveFolder));
		if (errDir != Error.Ok && errDir != Error.AlreadyExists)
		{
			GD.PushError($"GBIS: 无法创建存档目录 [{saveFolder}]，错误码 {errDir}");
			return false;
		}

		var containerPath = saveFolder + GBIS_Const.Prefix_ContainerData + gbisModel.CurrentSaveName;
		var equipmentPath = saveFolder + GBIS_Const.Prefix_EquipmentSlotData + gbisModel.CurrentSaveName;
		var errContainer = ResourceSaver.Save(this.GetModel<ContainerModel>().SaveData, containerPath);
		if (errContainer != Error.Ok)
			GD.PushError($"GBIS: 保存容器数据失败 [{containerPath}]，错误码 {errContainer}");
		var errEquipment = ResourceSaver.Save(this.GetModel<EquipmentModel>().SaveData, equipmentPath);
		if (errEquipment != Error.Ok)
			GD.PushError($"GBIS: 保存装备槽数据失败 [{equipmentPath}]，错误码 {errEquipment}");
		return errContainer == Error.Ok && errEquipment == Error.Ok;
	}

	/// <summary>
	/// 读取容器和装备槽数据并用深复制替换当前内存数据。
	/// 两份文件至少读到一份就返回 true；之后清掉拖拽/焦点并广播刷新事件。
	/// 容器与装备仍是两个独立文件，因此允许只存在其中一份。
	/// </summary>
	public bool LoadData()
	{
		var gbisModel = this.GetModel<GBIS_Model>();
		var containerPath = gbisModel.CurrentSavePath + GBIS_Const.Prefix_ContainerData + gbisModel.CurrentSaveName;
		var equipmentPath = gbisModel.CurrentSavePath + GBIS_Const.Prefix_EquipmentSlotData + gbisModel.CurrentSaveName;

		var savedContainers = ResourceLoader.Load<ContainerSaveDataResource>(containerPath, default, ResourceLoader.CacheMode.Ignore);
		var savedEquipment = ResourceLoader.Load<EquipmentSaveDataResource>(equipmentPath, default, ResourceLoader.CacheMode.Ignore);
		bool loadedAny = false;

		if (savedContainers != null && savedContainers.DuplicateDeep() is ContainerSaveDataResource containerCopy)
		{
			this.GetModel<ContainerModel>().ReplaceSaveData(containerCopy);
			loadedAny = true;
		}

		if (savedEquipment != null && savedEquipment.DuplicateDeep() is EquipmentSaveDataResource equipmentCopy)
		{
			var equipmentModel = this.GetModel<EquipmentModel>();
			// 先把旧存档里穿戴中的装备的加成/表现卸掉，再换成新数据。
			foreach (var slot in equipmentModel.SaveData.SlotDataMap.Values)
			{
				if (slot?.EquippedItem is EquipmentDataResource oldEquipment)
					oldEquipment.Unequipped(slot.SlotName);
			}
			equipmentModel.ReplaceSaveData(equipmentCopy);
			// 新读入的装备是深复制出的新实例，重新调用 Equipped 让装备的加成/表现跟着读档恢复。
			foreach (var slot in equipmentModel.SaveData.SlotDataMap.Values)
			{
				if (slot?.EquippedItem is EquipmentDataResource newEquipment)
					newEquipment.Equipped(slot.SlotName);
			}
			loadedAny = true;
		}

		if (!loadedAny)
			return false;

		this.GetSystem<MovingItemSystem>().ClearMovingItem();
		this.GetSystem<ItemFocusSystem>().ItemLoseFocus();
		SendAllRefreshEvents();
		return true;
	}

	/// <summary>
	/// 通知所有已注册的背包、商店、装备槽表现层从当前数据重建显示。
	/// </summary>
	public void SendAllRefreshEvents()
	{
		this.SendEvent<SigInvRefreshEvent>();
		this.SendEvent<SigShopRefreshEvent>();
		this.SendEvent<SigSlotRefreshEvent>();
	}
}
