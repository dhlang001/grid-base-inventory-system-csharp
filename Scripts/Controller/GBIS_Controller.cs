using Godot;
using QFramework;
using System;

namespace GridBaseInventorySystem;

/// <summary>
/// 网格背包系统全局入口，需挂载到全局
/// 可使用已拥有的全局Node替代
/// </summary>
[GlobalClass]
public partial class GBIS_Controller : Node, IController
{
	public IArchitecture GetArchitecture()
	{
		return GameArchitecture.Interface;
	}

	public override void _Ready()
	{
		base._Ready();
		// 拖拽跟随物品的显示归 Controller 管。由全局入口统一挂一份，
		// 使用 GBIS 的场景（包括演示场景）不需要各自再摆节点。
		AddChild(new MovingItemController { Name = nameof(MovingItemController) });
	}
}
