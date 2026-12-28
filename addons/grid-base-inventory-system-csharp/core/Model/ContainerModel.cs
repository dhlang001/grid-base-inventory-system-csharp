using Godot.Collections;
using QFramework;

namespace GridBaseInventorySystem;

/// <summary>
/// 背包/商店等容器数据的持有者。只存数据，不实现规则。
/// </summary>
public partial class ContainerModel : AbstractModel
{
	/// <summary>
	/// 可序列化的容器存档数据（容器表 + 快速移动关系表）。
	/// </summary>
	public ContainerSaveDataResource SaveData { get; private set; } = new();

	#region QFramework基本

	protected override void OnInit()
	{
		SaveData ??= new ContainerSaveDataResource();
	}

	#endregion

	public ContainerDataResource GetContainer(string containerName)
	{
		return SaveData.ContainerDataMap.TryGetValue(containerName, out var data) ? data : null;
	}

	public void SetContainer(string containerName, ContainerDataResource data)
	{
		SaveData.ContainerDataMap[containerName] = data;
	}

	/// <summary>
	/// 用读档得到的整份数据替换当前数据。
	/// </summary>
	public bool ReplaceSaveData(ContainerSaveDataResource data)
	{
		if (data == null)
		{
			return false;
		}

		SaveData = data;
		return true;
	}

	public Array<string> GetQuickMoveRelations(string containerName)
	{
		if (SaveData.QuickMoveRelationsMap.TryGetValue(containerName, out var relations))
		{
			return relations;
		}
		else
		{
			return new Array<string>();
		}
	}
}
