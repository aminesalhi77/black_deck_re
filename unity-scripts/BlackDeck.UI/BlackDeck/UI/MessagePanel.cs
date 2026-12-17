using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class MessagePanel : BaseMessagePanel
{
	[SerializeField]
	private UserButton userButton;

	[SerializeField]
	private TMP_Text nameText;

	[SerializeField]
	private TMP_Text messageText;

	[SerializeField]
	private TMP_Text roleText;

	[SerializeField]
	private TMP_Text timeText;

	[SerializeField]
	private VerticalLayoutGroup verticalLayoutGroup;

	[SerializeField]
	private EffectGradientText nameGoldEffect;

	private IFeatureGuilds _featureGuilds;

	private IFeatureArena _featureArena;

	private IFeatureTimer _featureTimer;

	private bool _isNotNullUserButton;

	private IChatMessageText _message;

	public override void OnCreate()
	{
	}

	public override void Setup(IBaseChatMessage chatMessage)
	{
	}

	public override void ResetElement()
	{
	}

	public override float GetHeight(IBaseChatMessage chatMessage)
	{
		return 0f;
	}

	private void OnTimerUpdated()
	{
	}

	private string GetTimeAgoString(TimeSpan passedTime)
	{
		return null;
	}
}
