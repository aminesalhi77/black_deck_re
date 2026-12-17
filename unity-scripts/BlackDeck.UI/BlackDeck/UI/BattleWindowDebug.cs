using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class BattleWindowDebug : MonoBehaviour
{
	[Header("Move info")]
	[SerializeField]
	private GameObject _moveInfoDebug;

	[SerializeField]
	private GameObject _powersInfoDebug;

	[SerializeField]
	private BattleDebugMoveInfoItem moveInfoItemOriginal;

	[SerializeField]
	private GameObject _moveResultsRoot;

	[SerializeField]
	private Transform _moveItemsRoot;

	[SerializeField]
	private Button _showMovesBtn;

	[SerializeField]
	private TextMeshProUGUI _powerText;

	[SerializeField]
	private TextMeshProUGUI _totalPowerText;

	[Header("Balance Info")]
	[SerializeField]
	private GameObject _balanceInfoDebug;

	[SerializeField]
	private BattleDebugBalanceInfoItem _balanceInfoItemOriginal;

	[SerializeField]
	private Transform _cardsBalanceRoot;

	[SerializeField]
	private TextMeshProUGUI _cardsbalanceText;

	[Header("Turn Base")]
	[SerializeField]
	private GameObject _turnBaseDebug;

	[SerializeField]
	private Button _continueButton;

	private IFeatureBattle _battleLogic;

	private bool _isSubscribed;

	private void Start()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void ShowMovesClickHandler()
	{
	}

	private void ContinueBattleTurnClickHandler()
	{
	}

	private void BattleTurnStartedHandler()
	{
	}

	private void CheckBattleTurnSubscribe()
	{
	}

	public void SetPowersInfoDebug(bool isPowersInfoDebug)
	{
	}

	private void UpdatePowersInfo()
	{
	}

	public void SetMoveInfoDebug(bool isMoveInfoDebug)
	{
	}

	private void UpdateMoveInfoItems()
	{
	}

	public void ClearMoveInfoDebug()
	{
	}

	public void SetupBalanceInfoDebug()
	{
	}

	private void UpdateBalanceInfoItems()
	{
	}

	public void ClearBalanceInfoDebug()
	{
	}

	public void SetupTurnBaseDebug()
	{
	}

	public void ClearTurnBasedDebug()
	{
	}

	public void Clear()
	{
	}
}
