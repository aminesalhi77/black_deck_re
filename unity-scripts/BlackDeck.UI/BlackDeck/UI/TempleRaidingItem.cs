using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class TempleRaidingItem : PoolElement
{
	public enum ItemState
	{
		Invisible = 0,
		Visible = 1,
		Collected = 2
	}

	[SerializeField]
	private Image shadow;

	[SerializeField]
	private RectTransform shadowRect;

	[SerializeField]
	private Vector2 shadowOffset;

	[SerializeField]
	private Vector2Int size;

	private RectInt _itemRect;

	private ItemState _state;

	public TempleRaidingDoorSlot Slot { get; set; }

	public Vector2Int Size => default;

	public RectInt ItemRect => default;

	public ItemState State => ItemState.Invisible;

	public void Setup(Vector2Int position)
	{
	}

	public void SetState(ItemState value)
	{
	}

	public Tween MoveToSlot()
	{
		return null;
	}
}
