using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

[RequireComponent(typeof(Graphic))]
public class FadeAnimation : MonoBehaviour
{
	[SerializeField]
	private float minAlpha;

	[SerializeField]
	private float maxAlpha;

	[Space]
	[SerializeField]
	private float time;

	private Tween _scaleTween;

	private Graphic _graphic;

	private Color _startColor;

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
