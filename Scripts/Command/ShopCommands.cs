using Godot;
using Godot.Collections;
using QFramework;

namespace GridBaseInventorySystem;

/// <summary>注册商店；首次注册时用货物铺货，之后重名返回已有库存。</summary>
public sealed class RegisterShopCommand : AbstractCommand<ContainerDataResource>
{
	private readonly string _shopName;
	private readonly int _columns;
	private readonly int _rows;
	private readonly Array<string> _avilableTypes;
	private readonly Array<ItemDataResource> _goods;

	public RegisterShopCommand(string shopName, int columns, int rows, Array<string> avilableTypes, Array<ItemDataResource> goods)
	{
		_shopName = shopName;
		_columns = columns;
		_rows = rows;
		_avilableTypes = avilableTypes;
		_goods = goods;
	}

	protected override ContainerDataResource OnExecute()
	{
		return this.GetSystem<ShopSystem>().RegisterShop(_shopName, _columns, _rows, _avilableTypes, _goods);
	}
}

/// <summary>购买商店某格上的物品。</summary>
public sealed class BuyItemCommand : AbstractCommand<bool>
{
	private readonly string _shopName;
	private readonly Vector2I _gridId;

	public BuyItemCommand(string shopName, Vector2I gridId)
	{
		_shopName = shopName;
		_gridId = gridId;
	}

	protected override bool OnExecute()
	{
		return this.GetSystem<ShopSystem>().Buy(_shopName, _gridId);
	}
}

/// <summary>把当前拖着的物品卖给商店。</summary>
public sealed class SellMovingItemCommand : AbstractCommand<bool>
{
	private readonly string _shopName;

	public SellMovingItemCommand(string shopName)
	{
		_shopName = shopName;
	}

	protected override bool OnExecute()
	{
		return this.GetSystem<ShopSystem>().Sell(_shopName);
	}
}
