using Godot;
using QFramework;

namespace GridBaseInventorySystem;

/// <summary>
/// 负责“跟随鼠标的物品视图”这一个表现职责：收到拖拽开始事件时创建视图，结束时销毁。
/// 业务 System 不再持有任何 Node，也不创建 Controller。
/// 使用 GBIS 的场景需要显式放置一份本节点；需要跨场景常驻时，把它放到常驻 UI 根节点下。
/// </summary>
public partial class MovingItemController : Node, IController
{
	private CanvasLayer _layer;
	private ItemController _view;

	#region QFramework基本

	public IArchitecture GetArchitecture()
	{
		return GameArchitecture.Interface;
	}

	#endregion

	public override void _Ready()
	{
		this.RegisterEvent<SigMovingItemStartedEvent>(OnMovingItemStarted).UnRegisterWhenNodeExitTree(this);
		this.RegisterEvent<SigMovingItemDisplaySettingsEvent>(OnDisplaySettings).UnRegisterWhenNodeExitTree(this);
		this.RegisterEvent<SigMovingItemEndedEvent>(OnMovingItemEnded).UnRegisterWhenNodeExitTree(this);
	}

	private void OnMovingItemStarted(SigMovingItemStartedEvent e)
	{
		ClearView();
		_layer = new CanvasLayer
		{
			Name = "GBIS_MovingItemLayer",
			Layer = 128,
		};
		GetTree().Root.AddChild(_layer);
		_view = new ItemController(e.itemData, e.baseSize);
		_layer.AddChild(_view);
		_view.Move(e.offset);
		var half = e.baseSize / 2f;
		_view.GlobalPosition = _view.GetViewport().GetMousePosition()
			- new Vector2(e.baseSize * e.offset.X, e.baseSize * e.offset.Y)
			- new Vector2(half, half);
	}

	private void OnDisplaySettings(SigMovingItemDisplaySettingsEvent e)
	{
		if (!IsInstanceValid(_view))
			return;
		_view.BaseSize = e.baseSize;
		if (!e.includeStackSettings)
			return;
		_view.StackNumFont = e.stackNumFont;
		_view.StackNumFontSize = e.stackNumFontSize;
		_view.StackNumMargin = e.stackNumMargin;
		_view.StackNumColor = e.stackNumColor;
	}

	private void OnMovingItemEnded(SigMovingItemEndedEvent e)
	{
		ClearView();
	}

	private void ClearView()
	{
		if (IsInstanceValid(_layer))
			_layer.QueueFree();
		_layer = null;
		_view = null;
	}

	public override void _ExitTree()
	{
		// 本节点离开场景树后，不再有跟随鼠标的显示节点。
		// 若此时还拿着物品，先按正常丢弃流程处理；丢弃被业务拒绝时，
		// 也必须清掉全局拖拽状态，避免下一个场景一开始就处于“手里有东西”。
		if (this.SendQuery(new GetMovingItemStateQuery()).IsMoving)
		{
			this.SendCommand(new DropMovingItemCommand());
			if (this.SendQuery(new GetMovingItemStateQuery()).IsMoving)
				this.GetArchitecture().GetSystem<MovingItemSystem>().ClearMovingItem();
		}
		ClearView();
		base._ExitTree();
	}
}
