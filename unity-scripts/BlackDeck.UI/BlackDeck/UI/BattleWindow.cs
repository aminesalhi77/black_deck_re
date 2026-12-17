using UnityEngine;

namespace BlackDeck.UI;

[RequireComponent(typeof(BattleWindowFields))]
public class BattleWindow : BaseWindow, IBattleWindow
{
	private BattleWindowFields _fields;

	private BattleWindowAsset _asset;

	private BattleWindowAnimation _animation;

	private BattleWindowFX _fx;

	private BattleWindowLogic _logic;

	private BattleWindowUtils _utils;

	private IFeatureBattle _featureBattle;

	private IFeatureGuildWar _featureGuildWar;

	private IFeatureLogin _featureLogin;

	private IFeatureApplication _featureApplication;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public IBattleWindowFields Fields => null;

	public IBattleWindowAsset Asset => null;

	public IBattleWindowAnimation Animation => null;

	public IBattleWindowFX FX => null;

	public IBattleWindowLogic Logic => null;

	public IBattleWindowUtils Utils => null;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	public override void OnBack()
	{
	}

	protected override void ResetWindow()
	{
	}

	public void OnLeaveButtonClick()
	{
	}

	public void OnAutoplayButtonClick()
	{
	}

	public void OnXSpeedButtonClick()
	{
	}

	public void ForceReset()
	{
	}

	private void SetupEnemyInfo()
	{
	}
}
