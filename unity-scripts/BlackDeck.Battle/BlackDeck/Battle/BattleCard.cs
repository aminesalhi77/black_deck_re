using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Battle;

public class BattleCard : IBattleCard
{
	private int _battleCardID;

	public IDeckCard DeckCard { get; private set; }

	public IBattleCardState State { get; }

	public IConfigCard Config => null;

	public string BattleCardIDStr { get; private set; }

	public int BattleCardID
	{
		get
		{
			return 0;
		}
		private set
		{
		}
	}

	public int SlotID { get; internal set; }

	public IBattleLogics BattleLogics { get; }

	public BattleCard(IDeckCard deckCard, IBattleLogics battleLogics)
	{
	}

	public void CardTransformation(IBattleCardEffect effect, IConfigAbilityTransformation transformationConfig)
	{
	}

	public bool IsMatchesTag(string targetTag)
	{
		return false;
	}

	public bool IsMatchesTags(IReadOnlyList<IAbilitiesTargetTags> targetTags)
	{
		return false;
	}

	public bool IsMatchesTags(List<string> where, IReadOnlyList<IAbilitiesTargetTags> targetTags)
	{
		return false;
	}

	public void CreateController(RectTransform rectTransform, bool isDefault = true)
	{
	}

	public void DestroyController()
	{
	}

	private List<string> GetEffects()
	{
		return null;
	}

	private IDeckCard CreateTransformationDeckCard(IDeckCard statsDeckCard, IDeckCard skillsDeckCard, string cardName, string? skinId)
	{
		return null;
	}

	public string GetEffectName()
	{
		return null;
	}
}
