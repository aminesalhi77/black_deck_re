using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class TowerFirstFloor : PoolElement
{
	[SerializeField]
	private DownloadImage backgroundImage;

	[SerializeField]
	private RectTransform rectTransform;

	[SerializeField]
	private LayoutElement layoutElement;

	[Space]
	[SerializeField]
	private List<TowerFloor> towerFloors;

	public IReadOnlyList<TowerFloor> GetTowerFloors => null;

	public void Setup(bool isIgnoreLayoutElement)
	{
	}

	public override void ResetElement()
	{
	}
}
