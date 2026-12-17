using DG.Tweening;
using UnityEngine;

namespace BlackDeck.UI;

public class RotationAnim : MonoBehaviour
{
	[SerializeField]
	private float time;

	private Tween _scaleTween;

	private RectTransform _rect;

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
