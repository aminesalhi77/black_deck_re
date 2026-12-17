using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarBastionInfo : BaseElement
{
	[SerializeField]
	private BastionPositionIcon bastionPositionIcon;

	[SerializeField]
	private TMP_Text titleText;

	private IFeatureGuildWar _featureGuildWar;

	public bool IsActive
	{
		set
		{
		}
	}

	public override void OnCreate()
	{
	}

	public void Setup(ConfigEnums.GuildWarPosition position)
	{
	}
}
