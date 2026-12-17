using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class BattlePassWidget : BaseElement
{
	[SerializeField]
	private GameObject state;

	[Space]
	[SerializeField]
	private GameObject seasonState;

	[SerializeField]
	private Slider progressBar;

	[SerializeField]
	private TMP_Text levelText;

	[Space]
	[SerializeField]
	private GameObject tournamentState;

	[SerializeField]
	private PositionIcon positionIcon;

	private IFeatureBattlePass _featureBattlePass;

	private IFeatureLiveOps _featureLiveOps;

	private bool _lockedByLevel;

	public override void OnCreate()
	{
	}

	public void Setup()
	{
	}

	public override void ResetElement()
	{
	}

	public void ShowBattlePassWindow()
	{
	}

	public void UpdateState()
	{
	}

	private void FeatureBattlePassOnExpReceived(IEventBase eventBase)
	{
	}

	private void FeatureBattlePassOnExpReceived(string id)
	{
	}

	private void UpdateTournamentState()
	{
	}
}
