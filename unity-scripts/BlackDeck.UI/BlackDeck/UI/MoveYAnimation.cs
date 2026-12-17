using DG.Tweening;
using UnityEngine;

namespace BlackDeck.UI;

public class MoveYAnimation : MonoBehaviour
{
	[SerializeField]
	private float _deltaYUp;

	[SerializeField]
	[Space]
	private float _time;

	[SerializeField]
	private float _idleTime;

	private RectTransform _rect;

	private Sequence _moveYAnimation;

	private Vector2 _baseAnchoredPosition;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
	}
}
