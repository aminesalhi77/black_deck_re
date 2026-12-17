using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class ArtifactInfoPopUp : InfoPopUp
{
	[SerializeField]
	private ArtifactInfo artifactInfo;

	public void Setup(IDataModelEquipment equipment, RectTransform rect)
	{
	}

	public void Setup(IDataModelEquipment equipment, IDeckCard deckCard, RectTransform rect)
	{
	}

	protected override List<GameObject> GetTapGameObjects()
	{
		return null;
	}
}
