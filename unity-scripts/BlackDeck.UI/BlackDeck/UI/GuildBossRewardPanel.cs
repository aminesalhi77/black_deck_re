using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildBossRewardPanel : BaseElement
{
	[SerializeField]
	private TMP_Text packageNameText;

	[SerializeField]
	private DownloadImage packageIcon;

	[SerializeField]
	private DownloadImage packageAdditionalIcon;

	[SerializeField]
	private GameObject normalState;

	[SerializeField]
	private GameObject activeState;

	private IFeaturePackage _featurePackage;

	private string _packageId;

	public override void OnCreate()
	{
	}

	public void Setup(string packageId)
	{
	}

	public override void ResetElement()
	{
	}

	public void SetActiveState(bool isActive)
	{
	}

	public void OnInfoTap()
	{
	}
}
