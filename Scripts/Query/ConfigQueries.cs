using Godot;
using QFramework;

namespace GridBaseInventorySystem;

/// <summary>
/// 输入映射名称的一份只读快照。
/// </summary>
public sealed class InputSettings
{
	public string Click { get; init; }
	public string QuickMove { get; init; }
	public string Use { get; init; }
	public string Split { get; init; }
}

/// <summary>
/// 读取 GBIS_Model 中配置的输入动作名（演示工程默认 inv_click 等）。
/// </summary>
public sealed class GetInputSettingsQuery : AbstractQuery<InputSettings>
{
	protected override InputSettings OnDo()
	{
		var model = this.GetModel<GBIS_Model>();
		return new InputSettings
		{
			Click = model.InputClick,
			QuickMove = model.InputQuickMove,
			Use = model.InputUse,
			Split = model.InputSplit,
		};
	}
}

/// <summary>
/// 这个容器名字是否已注册为商店（用于物品信息提示加“[Shop]”前缀）。
/// </summary>
public sealed class IsShopContainerQuery : AbstractQuery<bool>
{
	private readonly string _containerName;

	public IsShopContainerQuery(string containerName)
	{
		_containerName = containerName;
	}

	protected override bool OnDo()
	{
		return this.GetModel<GBIS_Model>().ShopNames.Contains(_containerName);
	}
}

/// <summary>
/// 读取全局物品默认 ShaderMaterial。
/// </summary>
public sealed class GetDefaultItemMaterialQuery : AbstractQuery<ShaderMaterial>
{
	protected override ShaderMaterial OnDo()
	{
		return this.GetModel<GBIS_Model>().ItemMaterial;
	}
}
