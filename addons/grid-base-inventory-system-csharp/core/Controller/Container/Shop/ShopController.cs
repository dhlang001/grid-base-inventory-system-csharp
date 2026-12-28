using Godot;
using Godot.Collections;
using QFramework;

namespace GridBaseInventorySystem;

/// <summary>
/// 商店背包视图，控制背包的绘制
/// </summary>
#if TOOLS
[Tool]
#endif
public partial class ShopController : BaseContainerController
{
	[Export] public Array<ItemDataResource> Goods { get; set; } = new();

	/// <summary>
	/// 格子高亮
	/// </summary>
	/// <param name="gridId"></param>
	public override void GridHover(Vector2I gridId)
	{
		var movingState = this.SendQuery(new GetMovingItemStateQuery());
		if (!movingState.IsMoving)
		{
			var data = this.SendQuery(new FindItemDataByGridQuery(ContainerName, gridId));
			if (data != null)
				this.SendCommand(new FocusItemCommand(data, ContainerName));
			return;
		}

		RequestMovingItemDisplaySettings(true);
	}

	/// <summary>
	/// 格子失去高亮
	/// </summary>
	/// <param name="gridId"></param>
	public override void GridLoseHover(Vector2I gridId)
	{
		this.SendCommand(new LoseItemFocusCommand());
	}

	public override void _Ready()
	{
		if (Engine.IsEditorHint())
		{
			CallDeferred(MethodName.RecalculateSize);
			return;
		}

		if (string.IsNullOrEmpty(ContainerName))
		{
			GD.PushError("Shop must have a name.");
			return;
		}

		var ret = this.SendCommand(new RegisterShopCommand(ContainerName, ContainerColumns, ContainerRows, null, Goods));

		if (Visible)
		{
			this.SendCommand(new SetContainerOpenedCommand(ContainerName, true));
		}

		ContainerColumns = ret.Columns;
		ContainerRows = ret.Rows;

		MouseFilter = MouseFilterEnum.Pass;
		InitGridContainer();
		InitItemContainer();
		InitGrids();

		// 和原版 shop_view 一样：每次 _Ready 登记商店时都会 clear 后按 Goods 重铺初始货物；
		// 购买/出售本身不改商店库存，所以重进场景看到的仍是原版的初始货架。
		this.RegisterEvent<SigInvItemAddedEvent>(HandleItemAdded).UnRegisterWhenNodeExitTree(this);
		this.RegisterEvent<SigInvItemRemovedEvent>(HandleItemRemoved).UnRegisterWhenNodeExitTree(this);
		this.RegisterEvent<SigInvItemUpdatedEvent>(HandleItemUpdated).UnRegisterWhenNodeExitTree(this);
		this.RegisterEvent<SigInvRefreshEvent>(e => Refresh()).UnRegisterWhenNodeExitTree(this);
		this.RegisterEvent<SigShopRefreshEvent>(e => Refresh()).UnRegisterWhenNodeExitTree(this);

		VisibilityChanged += OnVisibleChanged;

		if (StackNumFont == null)
			StackNumFont = GetThemeFont("font");

		CallDeferred(MethodName.Refresh);
	}

	/// <summary>
	/// 初始化格子View
	/// </summary>
	private void InitGrids()
	{
		for (int row = 0; row < ContainerRows; row++)
		{
			for (int col = 0; col < ContainerColumns; col++)
			{
				var gridId = new Vector2I(col, row);
				var grid = new ShopGridController(this, gridId, BaseSize, GridBorderSize, GridBorderColor,
					GirdBackgroundColorEmpty, GirdBackgroundColorTaken, GirdBackgroundColorConflict, GridBackgroundColorAvilable);
				_gridContainer.AddChild(grid);
				_gridMap[gridId] = grid;
			}
		}
	}
}
