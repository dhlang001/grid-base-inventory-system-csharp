using Godot;
using Godot.Collections;
using System;

namespace GridBaseInventorySystem;

/// <summary>
/// 占位
/// </summary>
public sealed class GBIS_Events { }

#region 背包相关事件结构体
/// <summary>
/// 物品已添加事件
/// </summary>
public struct SigInvItemAddedEvent
{
	public string invName;
	public ItemDataResource itemData;
	public Array<Vector2I> grids;
}

/// <summary>
/// 物品已移除事件
/// </summary>
public struct SigInvItemRemovedEvent
{
	public string invName;
	public ItemDataResource itemData;
}

/// <summary>
/// 物品已更新事件
/// </summary>
public struct SigInvItemUpdatedEvent
{
	public string invName;
	public Vector2I gridId;
}

/// <summary>
/// 刷新所有背包事件
/// </summary>
public struct SigInvRefreshEvent
{

}
#endregion

#region 商店/装备槽相关事件结构体
/// <summary>
/// 刷新所有商店事件
/// </summary>
public struct SigShopRefreshEvent
{

}

/// <summary>
/// 刷新所有装备槽事件
/// </summary>
public struct SigSlotRefreshEvent
{

}

/// <summary>
/// 物品已装备事件
/// </summary>
public struct SigSlotItemEquippedEvent
{
	public string slotName;
	public ItemDataResource itemData;
}

/// <summary>
/// 物品已脱下事件
/// </summary>
public struct SigSlotItemUnequippedEvent
{
	public string slotName;
	public ItemDataResource itemData;
}
#endregion

#region 物品焦点相关事件结构体

/// <summary>
/// 物品获得焦点事件
/// </summary>
public struct SigItemFocusedEvent
{
	public ItemDataResource itemData;
	public string containerName;
}

/// <summary>
/// 物品丢失焦点事件
/// </summary>
public struct SigItemFocusLostEvent
{
	public ItemDataResource itemData;
}
#endregion

#region 拖拽物品相关事件结构体

/// <summary>
/// 开始拖拽物品（由 MovingItemSystem 在状态写入后广播，表现层据此创建跟随鼠标的视图）。
/// </summary>
public struct SigMovingItemStartedEvent
{
	public ItemDataResource itemData;
	public Vector2I offset;
	public int baseSize;
}

/// <summary>
/// 拖拽结束（放置成功、堆叠完、穿戴成功、出售、丢弃或读档清空）。
/// </summary>
public struct SigMovingItemEndedEvent
{
	public ItemDataResource itemData;
}

/// <summary>
/// Controller 悬停在某个容器/装备槽上时，请求把跟随鼠标的物品视图改成目标处的格子大小与堆叠数字样式。
/// 纯表现层事件；只由 Controller 发送，由 MovingItemController 接收。
/// </summary>
public struct SigMovingItemDisplaySettingsEvent
{
	public int baseSize;
	public bool includeStackSettings;
	public Font stackNumFont;
	public int stackNumFontSize;
	public int stackNumMargin;
	public Color stackNumColor;
}
#endregion
