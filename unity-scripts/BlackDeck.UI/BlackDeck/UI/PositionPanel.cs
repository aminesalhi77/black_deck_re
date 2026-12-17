using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class PositionPanel : BaseElement
{
	[SerializeField]
	private GameObject normalState;

	[SerializeField]
	private GameObject emptyState;

	[SerializeField]
	private TMP_Text positionText;

	private IFeatureGuildWar _featureGuildWar;

	private ConfigEnums.GuildWarPosition _position;

	public ConfigEnums.GuildWarPosition Position => ConfigEnums.GuildWarPosition.None;

	public override void OnCreate()
	{
	}

	public void Setup(int deckIndex, NetworkGuildWarChampion champion = null)
	{
	}
}
