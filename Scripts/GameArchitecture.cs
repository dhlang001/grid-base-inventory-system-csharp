using Godot;
using GridBaseInventorySystem;
using QFramework;
using System;

public class GameArchitecture : Architecture<GameArchitecture>
{
	protected override void Init()
	{

		#region 注册 System

		this.RegisterSystem<GBIS_System>(new GBIS_System());
		this.RegisterSystem<InventorySystem>(new InventorySystem());
		this.RegisterSystem<ShopSystem>(new ShopSystem());
		this.RegisterSystem<EquipmentSystem>(new EquipmentSystem());
		this.RegisterSystem<MovingItemSystem>(new MovingItemSystem());
		this.RegisterSystem<ItemFocusSystem>(new ItemFocusSystem());

		#endregion

		#region 注册 Model

		this.RegisterModel<GBIS_Model>(new GBIS_Model());
		this.RegisterModel<ContainerModel>(new ContainerModel());
		this.RegisterModel<EquipmentModel>(new EquipmentModel());
		this.RegisterModel<MovingItemModel>(new MovingItemModel());
		this.RegisterModel<ItemFocusModel>(new ItemFocusModel());

		#endregion

		#region 注册 Utility

		#endregion

	}
}
