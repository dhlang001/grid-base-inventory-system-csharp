using Godot;
using Godot.Collections;
using QFramework;

namespace GridBaseInventorySystem;

/// <summary>
/// 背包视图，控制背包的绘制
/// </summary>
#if TOOLS
[Tool]
#endif
public partial class InventoryController : BaseContainerController
{
	/// <summary>
	/// 允许存放的物品类型，如果背包名字重复，可存放的物品类型需要一样
	/// </summary>
	[Export] public Array<string> AvilableTypes { get; set; } = new Array<string>() { "ANY" };

	/// <summary>
	/// 上一次悬停预览涂过的格子，下一次悬停或拖拽结束时要恢复它们。
	/// </summary>
	private readonly Array<Vector2I> _previewCells = new();

	public override void GridHover(Vector2I gridId)
	{
		HandleGridHover(gridId, true);
	}

	public override void GridLoseHover(Vector2I gridId)
	{
		HandleGridHover(gridId, false);
	}

	private void HandleGridHover(Vector2I gridId, bool isHover)
	{
		ClearPreview();
		var movingState = this.SendQuery(new GetMovingItemStateQuery());
		if (!movingState.IsMoving)
		{
			var data = this.SendQuery(new FindItemDataByGridQuery(this.ContainerName, gridId));
			if (data != null)
			{
				if (isHover)
					this.SendCommand(new FocusItemCommand(data, this.ContainerName));
				else
					this.SendCommand(new LoseItemFocusCommand());
			}
			return;
		}

		// 拖拽中：悬停时先请求把跟随视图改成这里的格子大小与堆叠样式。
		if (!isHover)
		{
			return;
		}

		RequestMovingItemDisplaySettings(true);

		// 能不能空放、能不能堆叠由 Query 按当前 Model 计算；Controller 只负责涂颜色。
		var preview = this.SendQuery(new GetPlacementPreviewQuery(this.ContainerName, gridId));
		foreach (var grid in preview.Cells)
		{
			if (!_gridMap.TryGetValue(grid, out var gridView))
				continue;
			gridView.State = preview.IsValid ? GridState.Avilable : GridState.Conflict;
			_previewCells.Add(grid);
		}
	}

	/// <summary>
	/// 把上一次悬停涂过的格子恢复成“占用/空置”。
	/// </summary>
	private void ClearPreview()
	{
		foreach (var grid in _previewCells)
		{
			if (_gridMap.TryGetValue(grid, out var gridView))
				gridView.State = gridView.HasTaken ? GridState.Taken : GridState.Empty;
		}
		_previewCells.Clear();
	}

	public void ChangeDataSource(string newContainerName)
	{
		bool wasVisible = IsVisibleInTree();

		if (wasVisible)
		{
			this.SendCommand(new SetContainerOpenedCommand(ContainerName, false));
		}

		ClearPreview();
		foreach (var child in GetChildren())
		{
			child.QueueFree();
		}
		_items.Clear();
		_itemGridsMap.Clear();
		_gridItemMap.Clear();
		_gridMap.Clear();
		var ret = this.SendCommand(new RegisterContainerCommand(newContainerName, this.ContainerColumns, this.ContainerRows, this.AvilableTypes));
		this.ContainerName = newContainerName;
		this.AvilableTypes = ret.AvilableTypes;
		this.ContainerColumns = ret.Columns;
		this.ContainerRows = ret.Rows;

		if (wasVisible)
		{
			this.SendCommand(new SetContainerOpenedCommand(newContainerName, true));
		}

		this.InitGridContainer();
		this.InitItemContainer();
		this.InitGrids();
		this.CallDeferred(MethodName.Refresh);
	}

	public override void _Ready()
	{
		if (Engine.IsEditorHint())
		{
			this.CallDeferred(MethodName.RecalculateSize);
			return;
		}

		if (string.IsNullOrEmpty(this.ContainerName))
		{
			GD.PushError("Inventory must have a name.");
			return;
		}

		var ret = this.SendCommand(new RegisterContainerCommand(this.ContainerName, this.ContainerColumns, this.ContainerRows, this.AvilableTypes));

		if (this.Visible)
		{
			this.SendCommand(new SetContainerOpenedCommand(this.ContainerName, true));
		}

		// 使用已注册的信息覆盖View设置
		this.AvilableTypes = ret.AvilableTypes;
		this.ContainerColumns = ret.Columns;
		this.ContainerRows = ret.Rows;

		this.MouseFilter = MouseFilterEnum.Pass;
		this.InitGridContainer();
		this.InitItemContainer();
		this.InitGrids();
		this.RegisterEvent<SigInvItemAddedEvent>(HandleItemAdded).UnRegisterWhenNodeExitTree(this);
		this.RegisterEvent<SigInvItemRemovedEvent>(HandleItemRemoved).UnRegisterWhenNodeExitTree(this);
		this.RegisterEvent<SigInvItemUpdatedEvent>(HandleItemUpdated).UnRegisterWhenNodeExitTree(this);
		this.RegisterEvent<SigInvRefreshEvent>(e => Refresh()).UnRegisterWhenNodeExitTree(this);
		this.RegisterEvent<SigMovingItemEndedEvent>(e => ClearPreview()).UnRegisterWhenNodeExitTree(this);

		this.VisibilityChanged += OnVisibleChanged;

		if (this.StackNumFont == null)
		{
			this.StackNumFont = GetThemeFont("font");
		}

		CallDeferred(MethodName.Refresh);
	}

	/// <summary>
	/// 绘制物品
	/// </summary>
	/// <param name="itemData"></param>
	/// <param name="firstGrid"></param>
	/// <returns></returns>
	protected override ItemController DrawItem(ItemDataResource itemData, Vector2I firstGrid)
	{
		var item = new ItemController(itemData, this.BaseSize, this.StackNumFont, this.StackNumFontSize, this.StackNumMargin, this.StackNumColor);
		this._itemContainer.AddChild(item);
		item.GlobalPosition = this._gridMap[firstGrid].GlobalPosition;
		return item;
	}

	/// <summary>
	/// 初始化格子View
	/// </summary>
	private void InitGrids()
	{
		this._gridMap.Clear();
		for (int row = 0; row < this.ContainerRows; row++)
		{
			for (int col = 0; col < this.ContainerColumns; col++)
			{
				var gridId = new Vector2I(col, row);
				var grid = new InventoryGridController(this, gridId, this.BaseSize, this.GridBorderSize, this.GridBorderColor, this.GirdBackgroundColorEmpty, this.GirdBackgroundColorTaken, this.GirdBackgroundColorConflict, this.GridBackgroundColorAvilable);
				this._gridContainer.AddChild(grid);
				this._gridMap[gridId] = grid;
			}
		}
	}
}
