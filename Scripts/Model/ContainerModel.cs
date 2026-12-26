using Godot;
using Godot.Collections;
using QFramework;
using System;

namespace GridBaseInventorySystem;

public partial class ContainerModel : AbstractModel
{
	/// <summary>
	/// ContainerSaveDataResource 实例
	/// </summary>
	public ContainerSaveDataResource ContainerSaveDataResource { get; set; }

	protected override void OnInit()
	{
		ContainerSaveDataResource ??= new ContainerSaveDataResource();
	}

	/// <summary>
	/// 增加并返回背包，如果已存在，返回已经注册的背包
	/// </summary>
	/// <param name="invName"></param>
	/// <param name="columns"></param>
	/// <param name="rows"></param>
	/// <param name="avilableTypes"></param>
	/// <returns></returns>
	public ContainerDataResource AddContainer(string invName, int columns, int rows, Array<string> avilableTypes)
	{
		var inv = GetContainer(invName);
		if (inv == null)
		{
			var newContainer = new ContainerDataResource();
			newContainer.Init(invName, columns, rows, avilableTypes);
			ContainerSaveDataResource.ContainerDataMap[invName] = newContainer;
			return newContainer;
		}
		return inv;
	}

	/// <summary>
	/// 获取背包数据
	/// </summary>
	/// <param name="invName"></param>
	/// <returns></returns>
	public ContainerDataResource GetContainer(string invName)
	{
		return ContainerSaveDataResource.ContainerDataMap.TryGetValue(invName, out var data) ? data : null;
	}

	/// <summary>
	/// 增加快速移动关系
	/// </summary>
	/// <param name="invName"></param>
	/// <param name="targetInvName"></param>
	public void AddQuickMoveRelation(string invName, string targetInvName)
	{
		if (ContainerSaveDataResource.QuickMoveRelationsMap.ContainsKey(invName))
		{
			ContainerSaveDataResource.QuickMoveRelationsMap[invName].Add(targetInvName);
		}
		else
		{
			ContainerSaveDataResource.QuickMoveRelationsMap[invName] = new Array<string> { targetInvName };
		}
	}

	/// <summary>
	/// 移除快速移动关系
	/// </summary>
	/// <param name="invName"></param>
	/// <param name="targetInvName"></param>
	public void RemoveQuickMoveRelation(string invName, string targetInvName)
	{
		if (ContainerSaveDataResource.QuickMoveRelationsMap.ContainsKey(invName))
		{
			ContainerSaveDataResource.QuickMoveRelationsMap[invName].Remove(targetInvName);
		}
	}

	/// <summary>
	/// 获取指定背包的快速移动关系
	/// </summary>
	/// <param name="invName"></param>
	/// <returns></returns>
	public Array<string> GetQuickMoveRelations(string invName)
	{
		return ContainerSaveDataResource.QuickMoveRelationsMap.TryGetValue(invName, out var relations) ? relations : new Array<string>();
	}
}
