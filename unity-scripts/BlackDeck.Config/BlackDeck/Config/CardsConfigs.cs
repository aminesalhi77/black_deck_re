using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "CardsConfigs", menuName = "ScriptableObject/CardsConfigs", order = 22)]
public class CardsConfigs : BaseConfig, IConfigCards, IAutoConfigurable
{
	[SerializeField]
	[Header("Cards")]
	private List<CardConfig> cardsConfigs;

	public IReadOnlyList<IConfigCard> GetCardsConfigs => null;

	public void UpdateConfig(bool strict)
	{
	}
}
