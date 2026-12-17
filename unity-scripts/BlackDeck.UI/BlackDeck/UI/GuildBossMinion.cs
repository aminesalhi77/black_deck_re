using UnityEngine;

namespace BlackDeck.UI;

public class GuildBossMinion : BattleCardUI
{
	[SerializeField]
	private DownloadImage imageWithMask;

	[SerializeField]
	private GameObject maskState;

	private string _cardID;

	protected override void SetupImage(string cardID)
	{
	}

	public override void ResetElement()
	{
	}

	private void UpdateImageStates()
	{
	}
}
