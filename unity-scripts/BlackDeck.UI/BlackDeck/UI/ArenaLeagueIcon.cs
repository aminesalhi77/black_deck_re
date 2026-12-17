using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class ArenaLeagueIcon : BaseElement
{
	[SerializeField]
	private TMP_Text positionLabel;

	[SerializeField]
	private DownloadImage main;

	[SerializeField]
	private DownloadImage number;

	private bool _isShowCurrentLeague;

	private void OnEnable()
	{
	}

	public void SetupLeagueIcon(DataTypes.Leagues leagues, int position = -1, bool isShowCurrentLeague = true)
	{
	}

	private void UpdateSprite(DataTypes.Leagues league, int position)
	{
	}

	public override void ResetElement()
	{
	}
}
