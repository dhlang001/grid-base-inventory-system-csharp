using Godot;
using QFramework;

namespace GridBaseInventorySystem;

/// <summary>
/// 当前正在被鼠标拖动的物品。只保存状态；何时开始、何时清空由 MovingItemSystem 决定。
/// </summary>
public partial class MovingItemModel : AbstractModel
{
	public ItemDataResource Item { get; private set; }

	/// <summary>
	/// 鼠标位置落在物品的哪个格子上（0 起）。
	/// </summary>
	public Vector2I Offset { get; private set; }

	public int BaseSize { get; private set; } = 32;

	public bool IsMoving => Item != null;

	public void Set(ItemDataResource item, Vector2I offset, int baseSize)
	{
		Item = item;
		Offset = offset;
		BaseSize = baseSize;
	}

	public void Clear()
	{
		Item = null;
		Offset = Vector2I.Zero;
		BaseSize = 32;
	}

	#region QFramework基本

	protected override void OnInit()
	{

	}

	#endregion
}
