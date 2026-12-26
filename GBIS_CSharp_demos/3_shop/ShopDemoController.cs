using Godot;
using Godot.Collections;
using GridBaseInventorySystem;
using QFramework;

/// <summary>
/// 商店演示的页面控制器：只处理按钮和面板，买卖规则交给 System。
/// </summary>
public partial class ShopDemoController : Control, IController
{
	[Export] public Array<ItemDataResource> Items { get; set; } = new();
	[Export] public ColorRect Inventory { get; set; }
	[Export] public ColorRect Shop { get; set; }

	#region QFramework基本

	public IArchitecture GetArchitecture()
	{
		return GameArchitecture.Interface;
	}

	#endregion

	public void _on_button_close_inventory_pressed()
	{
		Inventory.Hide();
	}

	public void _on_button_close_shop_pressed()
	{
		Shop.Hide();
	}

	public void _on_button_toggle_inventory_pressed()
	{
		Inventory.Visible = !Inventory.Visible;
	}

	public void _on_button_toggle_shop_pressed()
	{
		Shop.Visible = !Shop.Visible;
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
			this.SendCommand(new AddItemCommand("demo3_inventory", itemToAdd));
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
}
