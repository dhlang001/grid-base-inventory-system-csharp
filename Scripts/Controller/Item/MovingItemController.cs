using Godot;
using QFramework;

namespace GridBaseInventorySystem;

/// <summary>
/// 负责“跟随鼠标的物品视图”这一个表现职责：收到拖拽开始事件时创建视图，结束时销毁。
/// 业务 System 不再持有任何 Node，也不创建 Controller。
/// </summary>
public partial class MovingItemController : Node, IController
{
	private CanvasLayer _layer;
	private ItemController _view;

	public IArchitecture GetArchitecture()
	{
		return GameArchitecture.Interface;
	}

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
		ClearView();
		base._ExitTree();
	}
}
