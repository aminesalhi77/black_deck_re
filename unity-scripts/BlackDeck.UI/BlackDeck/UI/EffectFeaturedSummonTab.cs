using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class EffectFeaturedSummonTab : MonoBehaviour
{
	[SerializeField]
	private float duration;

	[SerializeField]
	private Image border;

	private Sequence _tween;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}
}
