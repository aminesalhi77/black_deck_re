using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class TowerFloor : PoolElement
{
	[SerializeField]
	private DownloadImage backgroundImage;

	[SerializeField]
	private RectTransform rectTransform;

	[SerializeField]
	private LayoutElement layoutElement;

	[SerializeField]
	[Space]
	private GameObject openedDoors;

	[SerializeField]
	private GameObject closedDoors;

	[Space]
	[SerializeField]
	private RectTransform effectRect;

	public RectTransform EffectRect => null;

	public void SetTowerState(TowerDoorState state, bool ignoreLayout = false)
	{
	}

	public void SetLayoutElement(bool value)
	{
	}

	public void SetAnchor(Vector2 value)
	{
	}

	public override void OnGetInPool()
	{
	}

	public override void ResetElement()
	{
	}
}
