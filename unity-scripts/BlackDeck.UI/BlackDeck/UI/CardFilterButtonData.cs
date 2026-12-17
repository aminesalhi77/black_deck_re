using System;
using UnityEngine;

namespace BlackDeck.UI;

[Serializable]
public class CardFilterButtonData
{
	[SerializeField]
	private ConfigEnums.CardTypes cardType;

	[SerializeField]
	private SwapStateButton button;

	public ConfigEnums.CardTypes CardType => ConfigEnums.CardTypes.Unit;

	public SwapStateButton Button => null;
}
