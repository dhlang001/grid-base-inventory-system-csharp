using Godot;
using QFramework;

namespace GridBaseInventorySystem;

/// <summary>
/// 读取当前拖拽状态快照。
/// </summary>
public class GetMovingItemStateQuery : AbstractQuery<MovingItemState>
{
	protected override MovingItemState OnDo()
	{
		var model = this.GetModel<MovingItemModel>();
		if (!model.IsMoving)
			return MovingItemState.None;
		return new MovingItemState
		{
			Item = model.Item,
			Offset = model.Offset,
			BaseSize = model.BaseSize,
		};
	}
}

/// <summary>
/// 拖拽状态的一份只读快照，发给 Controller 用，避免它们直接拿 Model。
/// </summary>
public class MovingItemState
{
	public ItemDataResource Item { get; init; }
	public Vector2I Offset { get; init; }
	public int BaseSize { get; init; }
	public bool IsMoving => Item != null;

	public static MovingItemState None => new();
}
