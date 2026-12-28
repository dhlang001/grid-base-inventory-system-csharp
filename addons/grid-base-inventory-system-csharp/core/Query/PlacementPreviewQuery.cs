using Godot;
using Godot.Collections;
using QFramework;

namespace GridBaseInventorySystem;

/// <summary>
/// 计算拖拽时的放置预览：物品左上角位置、覆盖的格子、能否空放/堆叠。
/// clickedGridId 是鼠标下的格子，减去拿起时的点击偏移才是物品左上角。
/// </summary>
public class GetPlacementPreviewQuery : AbstractQuery<PlacementPreview>
{
	private readonly string _containerName;
	private readonly Vector2I _clickedGridId;

	public GetPlacementPreviewQuery(string containerName, Vector2I clickedGridId)
	{
		_containerName = containerName;
		_clickedGridId = clickedGridId;
	}

	protected override PlacementPreview OnDo()
	{
		var movingModel = this.GetModel<MovingItemModel>();
		var itemData = movingModel.Item;
		if (itemData == null)
			return new PlacementPreview();
		var container = this.GetModel<ContainerModel>().GetContainer(_containerName);
		if (container == null)
			return new PlacementPreview();

		var origin = _clickedGridId - movingModel.Offset;
		bool typeAllowed = container.IsItemAvilable(itemData);
		var cells = container.GetGridsInShape(origin, itemData.GetShape());
		bool canFreePlace = typeAllowed && container.CanPlaceAt(itemData, origin);
		bool canStack = false;

		if (typeAllowed && itemData is StackableDataResource movingStack)
		{
			var target = container.FindItemDataByGrid(_clickedGridId);
			canStack = target is StackableDataResource targetStack
				&& targetStack.ItemName == movingStack.ItemName
				&& !targetStack.IsFull();
		}

		return new PlacementPreview
		{
			Origin = origin,
			Cells = cells,
			IsFreePlacement = canFreePlace,
			CanStack = canStack,
		};
	}
}

/// <summary>
/// 把拖着的物品悬停到背包某个格子时，给 Controller 画高亮用的结果。
/// 规则（能否放下、能否堆叠）在 Query 内根据当前 Model 计算，Controller 只负责涂颜色。
/// </summary>
public class PlacementPreview
{

	/// <summary>
	/// 物品左上角应落在哪个格子。
	/// </summary>
	public Vector2I Origin { get; init; }
	/// <summary>
	/// 物品形状覆盖到、且容器真实存在的格子，用于画高亮。
	/// </summary>
	public Array<Vector2I> Cells { get; init; } = new();
	/// <summary>
	/// 整件物品可以直接放到这个空位。
	/// </summary>
	public bool IsFreePlacement { get; init; }
	/// <summary>
	/// 点击的格子上有同名且未满的堆，可以堆叠。
	/// </summary>
	public bool CanStack { get; init; }
	/// <summary>
	/// 悬停显示绿色（否则红色）。
	/// </summary>
	public bool IsValid => IsFreePlacement || CanStack;

}
