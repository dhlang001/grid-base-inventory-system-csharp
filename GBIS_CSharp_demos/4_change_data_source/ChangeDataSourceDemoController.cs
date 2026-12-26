using Godot;
using Godot.Collections;
using GridBaseInventorySystem;
using QFramework;

/// <summary>
/// 切换数据源演示的页面控制器：两个同名背包视图镜像同一个容器。
/// </summary>
public partial class ChangeDataSourceDemoController : Control, IController
{
	[Export] public Array<ItemDataResource> Items { get; set; } = new();
	[Export] public ColorRect Inventory { get; set; }
	[Export] public ColorRect Storage { get; set; }
	[Export] public InventoryController InventoryView { get; set; }

	#region QFramework基本

	public IArchitecture GetArchitecture()
	{
		return GameArchitecture.Interface;
	}

	#endregion

	public override void _Ready()
	{
		base._Ready();

		this.SendCommand(new AddQuickMoveRelationCommand("demo1_inventory", "demo1_storage"));
		this.SendCommand(new AddQuickMoveRelationCommand("demo1_storage", "demo1_inventory"));
	}

	public void _on_button_close_inventory_pressed()
	{
		Inventory.Hide();
	}

	public void _on_button_close_storage_pressed()
	{
		Storage.Hide();
	}

	public void _on_button_toggle_inventory_pressed()
	{
		Inventory.Visible = !Inventory.Visible;
	}

	public void _on_button_toggle_storage_pressed()
	{
		Storage.Visible = !Storage.Visible;
	}

	public void _on_button_add_test_items_pressed()
	{
		foreach (var item in Items)
		{
			if (item == null)
				continue;

			var itemToAdd = item;
			if (GD.RandRange(1, 100) > 50)
			{
				itemToAdd = (ItemDataResource)item.Duplicate();
				itemToAdd.ShaderParams = new Dictionary<string, Variant> { { "enable_enhance", true } };
			}
			this.SendCommand(new AddItemCommand("demo4_inventory", itemToAdd));
		}
	}

	public void _on_button_save_pressed()
	{
		this.SendCommand(new SaveDataCommand());
	}

	public void _on_button_load_pressed()
	{
		this.SendCommand(new LoadDataCommand());
	}

	public void _on_button_change_to_inv_pressed()
	{
		InventoryView.ChangeDataSource("demo4_inventory");
	}

	public void _on_button_change_to_storage_pressed()
	{
		InventoryView.ChangeDataSource("demo4_storage");
	}
}
