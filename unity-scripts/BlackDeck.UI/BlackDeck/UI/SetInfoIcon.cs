using UnityEngine;

namespace BlackDeck.UI;

public class SetInfoIcon : PoolElement
{
	[SerializeField]
	private DownloadImage iconImage;

	public void Setup(IConfigSetEquipment configSetEquipment)
	{
	}

	public override void ResetElement()
	{
	}
}
