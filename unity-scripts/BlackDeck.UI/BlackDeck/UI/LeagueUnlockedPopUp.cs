using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class LeagueUnlockedPopUp : BaseWindow
{
	[Space]
	[SerializeField]
	private CanvasGroup bg;

	[SerializeField]
	private CanvasGroup content;

	[Space]
	[SerializeField]
	private CanvasGroup league;

	[SerializeField]
	private RectTransform leagueRect;

	[Space]
	[SerializeField]
	private CanvasGroup fx;

	[SerializeField]
	private ParticlePlay particlePlay;

	[SerializeField]
	[Space]
	private TMP_Text cupsText;

	[SerializeField]
	private ArenaLeagueIcon leagueIcon;

	[SerializeField]
	private ArenaLeagueInfo arenaLeagueInfo;

	[SerializeField]
	private float leagueIconPositionY;

	private readonly List<Tween> _tweens;

	private Action _buttonAction;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public void Setup(DataTypes.Leagues leagueType, Action buttonAction = null)
	{
	}

	protected override void ResetWindow()
	{
	}

	protected override void OnClose()
	{
	}

	private void StartAnimation()
	{
	}

	private void Stage_1()
	{
	}

	private void Stage_2()
	{
	}

	private void Stage_3()
	{
	}

	private void Stage_4()
	{
	}

	private void Stage_5()
	{
	}
}
