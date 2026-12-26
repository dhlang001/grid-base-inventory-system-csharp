using Godot;
using Godot.Collections;

namespace GridBaseInventorySystem;

/// <summary>
/// 容器数据（纯数据，不依赖 QFramework）。
/// 只维护一张「格子 → 物品」表，物品列表和物品占格都由它派生，避免三张表互相不同步。
/// </summary>
public partial class ContainerDataResource : Resource
{
	[Export] public int Columns { get; set; } = 2;
	[Export] public int Rows { get; set; } = 2;
	[Export] public string ContainerName { get; set; }
	[Export] public Array<string> AvilableTypes { get; set; } = new();
	[Export] public Dictionary<Vector2I, ItemDataResource> GridItemMap { get; set; } = new();

	/// <summary>
	/// 当前容器里所有不同的物品实例（按扫描顺序派生，不单独存储）。
	/// </summary>
	public Array<ItemDataResource> Items
	{
		get
		{
			var ret = new Array<ItemDataResource>();
			foreach (var pair in GridItemMap)
			{
				if (pair.Value == null || ContainsReference(ret, pair.Value))
					continue;
				ret.Add(pair.Value);
			}
			return ret;
		}
	}

	public ContainerDataResource() { }

	/// <summary>
	public void Init(string containerName, int columns, int rows, Array<string> avilableTypes)
	{
		ContainerName = containerName;
		Columns = columns;
		Rows = rows;
		AvilableTypes = avilableTypes == null
			? new Array<string> { "ANY" }
			: new Array<string>(avilableTypes);
		GridItemMap.Clear();
		for (int row = 0; row < rows; row++)
		{
			for (int col = 0; col < columns; col++)
			{
				GridItemMap[new Vector2I(col, row)] = null;
			}
		}
	}

	public void Clear()
	{
		foreach (var grid in GridItemMap.Keys)
		{
			GridItemMap[grid] = null;
		}
	}

	/// <summary>
	/// 深复制容器和里面的物品。None：在同一个容器内用这个方法来截取快照/回滚。
	/// </summary>
	public ContainerDataResource DeepDuplicate()
	{
		var ret = new ContainerDataResource();
		ret.Init(ContainerName, Columns, Rows, AvilableTypes);
		var duplicated = new Dictionary<ItemDataResource, ItemDataResource>();
		foreach (var grid in GridItemMap.Keys)
		{
			var item = GridItemMap[grid];
			if (item == null)
				continue;
			if (!duplicated.TryGetValue(item, out var copy))
			{
				copy = (ItemDataResource)item.Duplicate(true);
				duplicated[item] = copy;
			}
			ret.GridItemMap[grid] = copy;
		}
		return ret;
	}

	public bool IsItemAvilable(ItemDataResource itemData)
	{
		return itemData != null && (AvilableTypes.Contains("ANY") || AvilableTypes.Contains(itemData.Type));
	}

	public bool HasItem(ItemDataResource item)
	{
		return item != null && FindGridsByItemData(item).Count > 0;
	}

	public ItemDataResource FindItemDataByGrid(Vector2I gridId)
	{
		return GridItemMap.TryGetValue(gridId, out var item) ? item : null;
	}

	/// <summary>
	/// 找出一个物品实例占用的全部格子（按行列顺序）。
	/// </summary>
	public Array<Vector2I> FindGridsByItemData(ItemDataResource itemData)
	{
		var ret = new Array<Vector2I>();
		if (itemData == null)
			return ret;
		foreach (var pair in GridItemMap)
		{
			if (ReferenceEquals(pair.Value, itemData))
				ret.Add(pair.Key);
		}
		return ret;
	}

	public Array<ItemDataResource> FindItemDataByItemName(string itemName)
	{
		var ret = new Array<ItemDataResource>();
		foreach (var item in Items)
		{
			if (item.ItemName == itemName)
				ret.Add(item);
		}
		return ret;
	}

	/// <summary>
	/// 按从左上到右下的顺序找第一个可放下整个物品的位置。
	/// </summary>
	public Array<Vector2I> GetFirstAvailableGrids(ItemDataResource itemData)
	{
		var ret = new Array<Vector2I>();
		if (itemData == null || !IsItemAvilable(itemData))
			return ret;
		var shape = itemData.GetShape();
		if (shape.X <= 0 || shape.Y <= 0)
			return ret;
		for (int row = 0; row < Rows; row++)
		{
			for (int col = 0; col < Columns; col++)
			{
				var start = new Vector2I(col, row);
				if (GridItemMap.TryGetValue(start, out var itemAtGrid) && itemAtGrid == null)
				{
					var grids = TryGetEmptyGridsByShape(start, shape);
					if (grids.Count > 0)
						return grids;
				}
			}
		}
		return ret;
	}

	public bool HasSpaceFor(ItemDataResource itemData)
	{
		return GetFirstAvailableGrids(itemData).Count > 0;
	}

	public Array<Vector2I> AddItem(ItemDataResource itemData)
	{
		var grids = GetFirstAvailableGrids(itemData);
		if (grids.Count == 0)
			return new Array<Vector2I>();
		return AddItemToGrids(itemData, grids);
	}

	public Array<Vector2I> TryAddToGrid(ItemDataResource itemData, Vector2I gridId)
	{
		if (itemData == null || !IsItemAvilable(itemData))
			return new Array<Vector2I>();
		var grids = TryGetEmptyGridsByShape(gridId, itemData.GetShape());
		if (grids.Count == 0)
			return new Array<Vector2I>();
		return AddItemToGrids(itemData, grids);
	}

	public bool CanPlaceAt(ItemDataResource itemData, Vector2I gridId)
	{
		if (itemData == null || !IsItemAvilable(itemData))
			return false;
		var shape = itemData.GetShape();
		if (shape.X <= 0 || shape.Y <= 0)
			return false;
		return TryGetEmptyGridsByShape(gridId, shape).Count == shape.X * shape.Y;
	}

	public bool RemoveItem(ItemDataResource item)
	{
		var grids = FindGridsByItemData(item);
		if (grids.Count == 0)
			return false;
		foreach (var grid in grids)
		{
			GridItemMap[grid] = null;
		}
		return true;
	}

	/// <summary>
	/// 返回以 start 为左上角的物品形状内、当前容器里真实存在的格子（用于悬停高亮）。
	/// </summary>
	public Array<Vector2I> GetGridsInShape(Vector2I start, Vector2I shape)
	{
		var ret = new Array<Vector2I>();
		if (shape.X <= 0 || shape.Y <= 0)
			return ret;
		for (int row = 0; row < shape.Y; row++)
		{
			for (int col = 0; col < shape.X; col++)
			{
				var gridId = new Vector2I(start.X + col, start.Y + row);
				if (GridItemMap.ContainsKey(gridId))
					ret.Add(gridId);
			}
		}
		return ret;
	}

	private static bool ContainsReference(Array<ItemDataResource> items, ItemDataResource target)
	{
		foreach (var item in items)
		{
			if (ReferenceEquals(item, target))
				return true;
		}
		return false;
	}

	private Array<Vector2I> AddItemToGrids(ItemDataResource itemData, Array<Vector2I> grids)
	{
		if (itemData == null || grids == null || grids.Count == 0)
			return new Array<Vector2I>();
		foreach (var grid in grids)
		{
			GridItemMap[grid] = itemData;
		}
		return grids;
	}

	private Array<Vector2I> TryGetEmptyGridsByShape(Vector2I start, Vector2I shape)
	{
		var ret = new Array<Vector2I>();
		if (shape.X <= 0 || shape.Y <= 0)
			return ret;
		for (int row = 0; row < shape.Y; row++)
		{
			for (int col = 0; col < shape.X; col++)
			{
				var gridId = new Vector2I(start.X + col, start.Y + row);
				if (!GridItemMap.TryGetValue(gridId, out var occupant) || occupant != null)
					return new Array<Vector2I>();
				ret.Add(gridId);
			}
		}
		return ret;
	}
}
