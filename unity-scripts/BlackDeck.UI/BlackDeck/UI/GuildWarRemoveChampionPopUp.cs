using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

namespace BlackDeck.UI;

public class GuildWarRemoveChampionPopUp : GuildWarPositionPopUpBase<GuildWarRemoveChampionPopUpData>
{
	[FormerlySerializedAs("_removeChampionIcon")]
	[Header("Controller")]
	[SerializeField]
	private GameObject removeChampionIcon;

	[SerializeField]
	private GameObject bastions;

	[SerializeField]
	private TMP_Text descriptionText;

	private IFeatureGuilds _featureGuilds;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	private void OnRoleChanged(bool isPromoted)
	{
	}
}
