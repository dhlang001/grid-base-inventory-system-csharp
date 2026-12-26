using QFramework;

namespace GridBaseInventorySystem;

/// <summary>
/// 保存容器和装备槽。
/// </summary>
public class SaveDataCommand : AbstractCommand<bool>
{
	protected override bool OnExecute()
	{
		return this.GetSystem<GBIS_System>().SaveData();
	}
}

/// <summary>
/// 读取容器和装备槽，替换内存数据并刷新表现层。
/// </summary>
public class LoadDataCommand : AbstractCommand<bool>
{
	protected override bool OnExecute()
	{
		return this.GetSystem<GBIS_System>().LoadData();
	}
}
