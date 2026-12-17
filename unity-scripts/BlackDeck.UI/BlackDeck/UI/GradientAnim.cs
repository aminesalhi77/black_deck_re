using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class GradientAnim : MonoBehaviour
{
	[SerializeField]
	private Gradient gradient;

	[Space]
	[SerializeField]
	private float time;

	private Tween _gradientTween;

	private Image _image;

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
