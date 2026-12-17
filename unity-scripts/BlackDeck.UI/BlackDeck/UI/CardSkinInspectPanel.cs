using UnityEngine;

namespace BlackDeck.UI;

public sealed class CardSkinInspectPanel : PoolElement
{
	[SerializeField]
	private CardSkinInspectStatsPanel inspectStatsPanel;

	[Space]
	[SerializeField]
	private GameObject highlightState;

	private IFeatureCardSkins _featureCardSkins;

	public override void OnCreate()
	{
	}

	public override void ResetElement()
	{
	}

	public void SetupDefaultSkinPanel(IDeckCard deckCard, ConfigEnums.CardSkinState skinState)
	{
	}

	public void SetupSkinPanel(IDeckCard deckCard, IConfigCardSkin skinConfig, ConfigEnums.CardSkinState skinState)
	{
	}

	public void SetupSimpleSkinState(IDeckCard deckCard, NetworkPlayerDeckCardSkin playerDeckCardSkin)
	{
	}
}
