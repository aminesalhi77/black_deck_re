using DG.Tweening;
using UnityEngine;

namespace BlackDeck.UI;

public class TempleRaidingTutorial : MonoBehaviour
{
	[SerializeField]
	private CanvasGroup canvasGroup;

	[SerializeField]
	private RectTransform pointer;

	[SerializeField]
	private RectTransform topLayer;

	[SerializeField]
	private RectTransform fingerRect;

	private TempleRaidingCell? _cell;

	private Transform _cellParent;

	private Sequence _fingerAnimation;

	public bool IsVisible => false;

	private void Awake()
	{
	}

	public void Setup(TempleRaidingCell cell)
	{
	}

	public void ResetElement()
	{
	}

	private void OnCellClickHandler(TempleRaidingCell cell)
	{
	}

	private void StartTween()
	{
	}
}
