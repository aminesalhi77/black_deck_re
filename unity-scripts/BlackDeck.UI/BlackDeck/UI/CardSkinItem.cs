using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public sealed class CardSkinItem : PoolElement
{
	[SerializeField]
	private DefaultButton button;

	[Space]
	[SerializeField]
	private DownloadImage skinImage;

	[SerializeField]
	[Space]
	private GameObject gemAlertState;

	[SerializeField]
	private Image borderRarityImage;

	[SerializeField]
	private Image hangerImage;

	[SerializeField]
	private Image glowImage;

	[Space]
	[SerializeField]
	private TMP_Text levelText;

	private Action? _buttonAction;

	private IFeatureCardSkins _featureCardSkins;

	public override void OnCreate()
	{
	}

	public void SetupDefaultState(IDeckCard deckCard, bool isCodexReward, Action buttonAction = null)
	{
	}

	public void SetupSkinState(IConfigCardSkin skinConfig, bool isGlowEnabled, Action buttonAction = null)
	{
	}

	public void UpdateLevel(int level)
	{
	}

	public void CleanLevel()
	{
	}

	public void OnButtonTap()
	{
	}

	public override void ResetElement()
	{
	}

	private void SetupButton(Action buttonAction = null)
	{
	}

	private void SetupSkinSprite(string spriteId)
	{
	}

	private void SetupColor(ConfigEnums.RarityType rarityType, bool isGlowEnabled)
	{
	}
}
