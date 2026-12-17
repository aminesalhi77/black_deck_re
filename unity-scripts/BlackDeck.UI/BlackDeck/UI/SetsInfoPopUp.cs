using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class SetsInfoPopUp : InfoPopUp
{
	[SerializeField]
	private Transform setInfosRoot;

	private IFeatureEquipmentCollection _featureEquipmentCollection;

	private IFeatureCardCollection _featureCardCollection;

	private readonly List<SetInfo> _setInfos;

	private IDeckCard _deckCard;

	public void Setup(IDeckCard deckCard, RectTransform rect)
	{
	}

	public void Setup(string setId, RectTransform rect)
	{
	}

	protected override void AfterOpen()
	{
	}

	protected override void AfterClose()
	{
	}

	protected override void ResetWindow()
	{
	}

	protected override List<GameObject> GetTapGameObjects()
	{
		return null;
	}

	private void OnCardDestroyed(string id)
	{
	}
}
