using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class ProgressChest : PoolElement
{
	[SerializeField]
	private TMP_Text countText;

	[SerializeField]
	private DownloadImage chestIcon;

	[SerializeField]
	private GameObject lightState;

	[SerializeField]
	private DefaultButton button;

	private IFeaturePackage _featurePackage;

	private string _chest;

	private bool _isCountTextNotNull;

	private bool _isChestIconNotNull;

	private bool _isLightNotNull;

	private bool _isButtonNotNull;

	public string Chest => null;

	public override void OnCreate()
	{
	}

	public void Setup(string chest, string text = "", bool isButton = true)
	{
	}

	public override void ResetElement()
	{
	}

	public void SetLightState(bool isLightState)
	{
	}

	public void OnChestTap()
	{
	}
}
