using System;
using System.Runtime.CompilerServices;

namespace BlackDeck.UI;

[PoolIgnore]
public class CardHeroPreBattleUI : CardHeroUI
{
	[CompilerGenerated]
	private static Action<CardUI> m_OnCardPreBattleTap;

	private bool _isArenaPreBattle;

	public static event Action<CardUI> OnCardPreBattleTap
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public override void Setup(ICardBase cardBaseData = null, bool isCollection = false, bool isUnitTypeState = false)
	{
	}

	public void CardPreBattleTap()
	{
	}
}
