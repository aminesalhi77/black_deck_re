using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class BattleDebugMoveInfoItem : MonoBehaviour
{
	[SerializeField]
	private Image _background;

	[Space]
	[SerializeField]
	private TextMeshProUGUI _attackCardName;

	[SerializeField]
	private TextMeshProUGUI _attackCardBalance;

	[SerializeField]
	[Space]
	private TextMeshProUGUI _targetCardName;

	[SerializeField]
	private TextMeshProUGUI _targetCardBalance;

	[Space]
	[SerializeField]
	private TextMeshProUGUI _result;

	public void Setup(IBattleMoveResult moveResult, int index)
	{
	}
}
