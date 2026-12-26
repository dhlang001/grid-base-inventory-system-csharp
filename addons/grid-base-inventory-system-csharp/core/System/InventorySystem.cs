using Godot;
using Godot.Collections;
using QFramework;
using System;
using System.Collections.Generic;

namespace GridBaseInventorySystem;

/// <summary>
/// 背包规则：加入、堆叠、拾取、放置、使用、分割、快速移动。
/// 只修改 Model / DataResource，结果通过 QFramework Event 通知表现层。
/// </summary>
public partial class InventorySystem : BaseContainerSystem
{

	/// <summary>
	/// 注册普通背包容器（Command 的入口）。
	/// </summary>
	public ContainerDataResource RegisterInventory(string containerName, int columns, int rows, Array<string> avilableTypes = null)
	{
		return RegisterContainer(containerName, columns, rows, false, avilableTypes);
	}

	/// <summary>
	/// 向背包添加一个物品的副本。
	/// 可堆叠物品先并入同名且未满的堆，剩余部分再找空位。
	/// 只有整份物品都能放下时才提交修改；否则不改动并返回 false。
	/// </summary>
	public bool AddItem(string invName, ItemDataResource itemData)
	{
		if (itemData == null)
			return false;
		var container = GetContainer(invName);
		if (container == null)
			return false;

		var newItem = itemData.Duplicate(true) as ItemDataResource;
		if (newItem == null)
			return false;

		if (newItem is StackableDataResource stackableNew)
		{
			if (stackableNew.StackSize <= 0 || stackableNew.CurrentAmount <= 0)
				return false;
			if (stackableNew.CurrentAmount > stackableNew.StackSize)
				stackableNew.CurrentAmount = stackableNew.StackSize;

			// 第一阶段：只计算合并计划，不修改任何已有堆。
			int remaining = stackableNew.CurrentAmount;
			var plan = new List<(StackableDataResource Target, int Amount)>();
			foreach (var existing in container.Items)
			{
				if (remaining <= 0)
					break;
				if (existing is not StackableDataResource target)
					continue;
				if (target.ItemName != stackableNew.ItemName || target.IsFull())
					continue;
				int room = target.StackSize - target.CurrentAmount;
				if (room <= 0)
					continue;
				int take = Math.Min(room, remaining);
				plan.Add((target, take));
				remaining -= take;
			}

			// 剩余部分需要占一个新位置，先确认放得下，避免“合并了一半但返回失败”。
			if (remaining > 0)
			{
				stackableNew.CurrentAmount = remaining;
				if (!container.HasSpaceFor(stackableNew))
					return false;
			}

			// 第二阶段：预检通过后才真正写入。
			foreach (var (target, amount) in plan)
			{
				target.AddAmount(amount);
				target.NotifyChanged();
				var targetGrids = container.FindGridsByItemData(target);
				if (targetGrids.Count > 0)
				{
					this.SendEvent(new SigInvItemUpdatedEvent() { invName = invName, gridId = targetGrids[0] });
				}
			}

			if (remaining > 0)
			{
				stackableNew.CurrentAmount = remaining;
				var grids = container.AddItem(stackableNew);
				if (grids.Count == 0)
					return false; // 预检后理论上不会到这里；保留防御避免静默丢失。
				this.SendEvent(new SigInvItemAddedEvent() { invName = invName, itemData = stackableNew, grids = grids });
			}
			return true;
		}

		var addedGrids = container.AddItem(newItem);
		if (addedGrids.Count == 0)
			return false;
		this.SendEvent(new SigInvItemAddedEvent() { invName = invName, itemData = newItem, grids = addedGrids });
		return true;
	}

	/// <summary>
	/// 把正在拖动的堆叠物品并入目标格子上的同名堆。返回是否发生了合并。
	/// </summary>
	public bool StackMovingItem(string invName, Vector2I gridId)
	{
		var movingModel = this.GetModel<MovingItemModel>();
		if (movingModel.Item is not StackableDataResource movingStack)
			return false;
		var container = GetContainer(invName);
		if (container == null)
			return false;
		if (container.FindItemDataByGrid(gridId) is not StackableDataResource target)
			return false;
		if (target.ItemName != movingStack.ItemName || target.IsFull())
			return false;

		int amountLeft = target.AddAmount(movingStack.CurrentAmount);
		target.NotifyChanged();
		this.SendEvent(new SigInvItemUpdatedEvent() { invName = invName, gridId = gridId });

		if (amountLeft > 0)
		{
			movingStack.CurrentAmount = amountLeft;
			movingStack.NotifyChanged();
		}
		else
		{
			this.GetSystem<MovingItemSystem>().ClearMovingItem();
		}
		return true;
	}

	/// <summary>
	/// 把正在拖动的物品放到指定格子。
	/// </summary>
	public bool PlaceMovingItem(string invName, Vector2I gridId)
	{
		var movingItem = this.GetModel<MovingItemModel>().Item;
		if (movingItem == null)
			return false;
		if (!PlaceTo(invName, movingItem, gridId))
			return false;
		this.GetSystem<MovingItemSystem>().ClearMovingItem();
		return true;
	}

	/// <summary>
	/// 从背包格子拿起物品（从原格移除，进入拖拽状态）。
	/// </summary>
	public bool PickUpItem(string invName, Vector2I gridId, Vector2I offset, int baseSize)
	{
		var movingSystem = this.GetSystem<MovingItemSystem>();
		if (movingSystem.IsMoving())
			return false;
		var container = GetContainer(invName);
		var itemData = container?.FindItemDataByGrid(gridId);
		if (itemData == null)
			return false;
		if (!movingSystem.BeginMoving(itemData, offset, baseSize))
			return false;
		RemoveItemByData(invName, itemData);
		return true;
	}

	/// <summary>
	/// 使用物品：装备类尝试穿戴到打开的装备槽，消耗品调用其 Consume。
	/// </summary>
	public bool UseItem(string invName, Vector2I gridId)
	{
		var itemData = FindItemDataByGrid(invName, gridId);
		if (itemData == null)
			return false;

		if (itemData is EquipmentDataResource)
		{
			if (this.GetSystem<EquipmentSystem>().TryEquip(itemData))
			{
				RemoveItemByData(invName, itemData);
				return true;
			}
		}
		else if (itemData is ConsumableDataResource consumable)
		{
			if (consumable.Use())
			{
				RemoveItemByData(invName, itemData);
			}
			else
			{
				consumable.NotifyChanged();
				this.SendEvent(new SigInvItemUpdatedEvent() { invName = invName, gridId = gridId });
			}
			return true;
		}
		return false;
	}

	/// <summary>
	/// 分割一堆物品：原堆留下 floor(一半)，另一半由鼠标拖着。
	/// 已经拿着东西时不能再分割。
	/// </summary>
	public ItemDataResource SplitItem(string invName, Vector2I gridId, Vector2I offset, int baseSize)
	{
		var movingSystem = this.GetSystem<MovingItemSystem>();
		if (movingSystem.IsMoving())
			return null;
		var container = GetContainer(invName);
		if (container == null)
			return null;
		var itemData = container.FindItemDataByGrid(gridId);
		if (itemData is not StackableDataResource stackable || stackable.StackSize <= 1 || stackable.CurrentAmount <= 1)
			return null;

		int originAmount = stackable.CurrentAmount;
		int remainAmount = originAmount / 2;
		int movedAmount = originAmount - remainAmount;
		stackable.CurrentAmount = remainAmount;
		stackable.NotifyChanged();
		this.SendEvent(new SigInvItemUpdatedEvent() { invName = invName, gridId = gridId });

		var newItem = (StackableDataResource)stackable.Duplicate(true);
		newItem.CurrentAmount = movedAmount;
		if (!movingSystem.BeginMoving(newItem, offset, baseSize))
			return null;
		return newItem;
	}

	/// <summary>
	/// 快速移动：按注册的关系找第一个已打开、且放得下的目标背包。
	/// </summary>
	public void QuickMove(string invName, Vector2I gridId)
	{
		var container = GetContainer(invName);
		var itemToMove = container?.FindItemDataByGrid(gridId);
		if (itemToMove == null)
			return;
		var relations = this.GetModel<ContainerModel>().GetQuickMoveRelations(invName);
		var openedContainers = this.GetModel<GBIS_Model>().OpenedContainers;
		foreach (var targetContainer in relations)
		{
			if (!openedContainers.Contains(targetContainer))
				continue;
			if (AddItem(targetContainer, itemToMove))
			{
				RemoveItemByData(invName, itemToMove);
				break;
			}
			if (itemToMove is StackableDataResource)
			{
				// 原来的表现是对着该格重绘一次，不改变数据。
				this.SendEvent(new SigInvItemUpdatedEvent() { invName = invName, gridId = gridId });
			}
		}
	}

	/// <summary>
	/// 增加快速移动关系（去重）。
	/// </summary>
	public void AddQuickMoveRelation(string invName, string targetInvName)
	{
		if (string.IsNullOrEmpty(invName) || string.IsNullOrEmpty(targetInvName))
			return;
		var saveData = this.GetModel<ContainerModel>().SaveData;
		if (!saveData.QuickMoveRelationsMap.TryGetValue(invName, out var relations))
		{
			relations = new Array<string>();
			saveData.QuickMoveRelationsMap[invName] = relations;
		}
		if (!relations.Contains(targetInvName))
			relations.Add(targetInvName);
	}

	/// <summary>
	/// 删除快速移动关系。
	/// </summary>
	public void RemoveQuickMoveRelation(string invName, string targetInvName)
	{
		var saveData = this.GetModel<ContainerModel>().SaveData;
		if (saveData.QuickMoveRelationsMap.TryGetValue(invName, out var relations))
			relations.Remove(targetInvName);
	}

	/// <summary>
	/// 删除背包中的物品实例，成功后通知表现层。
	/// </summary>
	public bool RemoveItemByData(string invName, ItemDataResource itemData)
	{
		if (itemData == null)
			return false;
		var container = GetContainer(invName);
		if (container == null || !container.RemoveItem(itemData))
			return false;
		this.SendEvent(new SigInvItemRemovedEvent() { invName = invName, itemData = itemData });
		return true;
	}

	/// <summary>
	/// 只返回背包（不含商店）。
	/// </summary>
	public ContainerDataResource GetContainer(string containerName)
	{
		if (this.GetModel<GBIS_Model>().InventoryNames.Contains(containerName))
			return this.GetModel<ContainerModel>().GetContainer(containerName);
		return null;
	}

}
