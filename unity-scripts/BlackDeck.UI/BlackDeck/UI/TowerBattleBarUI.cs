using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class TowerBattleBarUI : MonoBehaviour, ITowerBattleBarUI
{
	[SerializeField]
	private RectTransform mainRect;

	[Space]
	[SerializeField]
	private Slider slider1;

	[SerializeField]
	private Slider slider2;

	[Space]
	[SerializeField]
	private RectTransform indexRect;

	[Space]
	[SerializeField]
	private TextMeshProUGUI currentFloorText;

	[SerializeField]
	private TextMeshProUGUI nextFloorText;

	private bool _changeAnimationInProgress;

	private int _destroyedCards;

	private int _counter;

	private int _unitsCount;

	private Tween _changeProgressAnimation;

	public void SetTowerPanel(int currentFloor, int nextFloor, int unitsCount)
	{
	}

	private void ResetFields()
	{
	}

	public void Reset()
	{
	}

	public void OnCardDestroyed()
	{
	}

	private void PlayAnimation(float animTime = 0.25f)
	{
	}

	private void OnAnimationFinished()
	{
	}
}
