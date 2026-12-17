using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class EquipmentLootItem : PoolElement
{
	[SerializeField]
	private DownloadImage icon;

	[SerializeField]
	private Image border;

	[SerializeField]
	private Image background;

	[SerializeField]
	private RectTransform customIconRect;

	private IDataModelEquipment _equipment;

	public void Setup(IDataModelEquipment equipment)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnButtonClick()
	{
	}
}
