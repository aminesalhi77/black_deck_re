using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class ArtifactCard : PoolElement
{
	[SerializeField]
	private DownloadImage icon;

	[SerializeField]
	private RarityFrame rarityFrame;

	[SerializeField]
	private StarsPanel starsPanel;

	[SerializeField]
	private DownloadImage setIcon;

	[SerializeField]
	private TMP_Text levelText;

	[SerializeField]
	private CanvasGroup levelState;

	[SerializeField]
	private GameObject disabledState;

	private IFeatureEquipmentCollection _featureEquipmentCollection;

	private bool _isSetStartScale;

	private Vector3 _startScale;

	public override void OnCreate()
	{
	}

	public void Setup(IDataModelEquipment dataEquipment)
	{
	}

	public void Setup(IDataModelEquipment dataEquipment, string customName)
	{
	}

	public override void ResetElement()
	{
	}

	public void SetRarityColor(Color color)
	{
	}

	public void SetScale(Vector3 vector3)
	{
	}

	public void SetDisabledState(bool isDisabledState)
	{
	}
}
