using QFramework;

namespace GridBaseInventorySystem;

/// <summary>
/// 当前鼠标焦点所在的物品（用于物品信息提示）。只存状态，焦点切换规则在 ItemFocusSystem。
/// </summary>
public partial class ItemFocusModel : AbstractModel
{
	public ItemDataResource Item { get; private set; }

	public string ContainerName { get; private set; }

	public void Set(ItemDataResource item, string containerName)
	{
		Item = item;
		ContainerName = containerName;
	}

	public void Clear()
	{
		Item = null;
		ContainerName = null;
	}

	#region QFramework基本

	protected override void OnInit()
	{

	}

	#endregion
}
