using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class DungeonFactionsButton : BaseElement
{
	[SerializeField]
	private TimerBarUI timer;

	[SerializeField]
	private GameObject activeState;

	[SerializeField]
	private GameObject disabledState;

	[SerializeField]
	private TMP_Text lockText;

	private IFeatureDungeons _featureDungeons;

	private IFeaturePreBattleWindows _featurePreBattleWindows;

	private IFeatureTimer _featureTimer;

	private IFeatureRank _featureRank;

	private bool _isLockFeature;

	private bool _isLockRank;

	private int _lockRank;

	public override void OnCreate()
	{
	}

	public void Setup()
	{
	}

	public override void ResetElement()
	{
	}

	public void OnTap()
	{
	}

	private void OnTimerUpdated()
	{
	}
}
