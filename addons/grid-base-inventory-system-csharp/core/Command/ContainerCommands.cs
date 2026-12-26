using Godot.Collections;
using QFramework;

namespace GridBaseInventorySystem;

/// <summary>
/// 注册普通背包容器，重名时返回已有容器。
/// </summary>
public class RegisterContainerCommand : AbstractCommand<ContainerDataResource>
{
	private readonly string _containerName;
	private readonly int _columns;
	private readonly int _rows;
	private readonly Array<string> _avilableTypes;

	public RegisterContainerCommand(string containerName, int columns, int rows, Array<string> avilableTypes = null)
	{
		_containerName = containerName;
		_columns = columns;
		_rows = rows;
		_avilableTypes = avilableTypes;
	}

	protected override ContainerDataResource OnExecute()
	{
		return this.GetSystem<InventorySystem>().RegisterInventory(_containerName, _columns, _rows, _avilableTypes);
	}
}

/// <summary>
/// 把容器标记为已打开或已关闭；关闭时清掉该容器内的物品焦点。
/// </summary>
public class SetContainerOpenedCommand : AbstractCommand
{
	private readonly string _containerName;
	private readonly bool _opened;

	public SetContainerOpenedCommand(string containerName, bool opened)
	{
		_containerName = containerName;
		_opened = opened;
	}

	protected override void OnExecute()
	{
		var openedList = this.GetModel<GBIS_Model>().OpenedContainers;
		if (_opened)
		{
			if (!openedList.Contains(_containerName))
				openedList.Add(_containerName);
			return;
		}
		openedList.Remove(_containerName);
		this.GetSystem<ItemFocusSystem>().LostByContainerClose(_containerName);
	}
}

/// <summary>
/// 增加背包间的快速移动关系。
/// </summary>
public class AddQuickMoveRelationCommand : AbstractCommand
{
	private readonly string _invName;
	private readonly string _targetInvName;

	public AddQuickMoveRelationCommand(string invName, string targetInvName)
	{
		_invName = invName;
		_targetInvName = targetInvName;
	}

	protected override void OnExecute()
	{
		this.GetSystem<InventorySystem>().AddQuickMoveRelation(_invName, _targetInvName);
	}
}

/// <summary>
/// 移除背包间的快速移动关系。
/// </summary>
public class RemoveQuickMoveRelationCommand : AbstractCommand
{
	private readonly string _invName;
	private readonly string _targetInvName;

	public RemoveQuickMoveRelationCommand(string invName, string targetInvName)
	{
		_invName = invName;
		_targetInvName = targetInvName;
	}

	protected override void OnExecute()
	{
		this.GetSystem<InventorySystem>().RemoveQuickMoveRelation(_invName, _targetInvName);
	}
}

/// <summary>
/// 请求所有背包、商店、装备槽表现层各自从 Model 重建显示。
/// </summary>
public class RefreshAllCommand : AbstractCommand
{
	protected override void OnExecute()
	{
		this.GetSystem<GBIS_System>().SendAllRefreshEvents();
	}
}
