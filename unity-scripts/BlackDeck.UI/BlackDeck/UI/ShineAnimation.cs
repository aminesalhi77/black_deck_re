using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class ShineAnimation : MonoBehaviour
{
	[SerializeField]
	private RectTransform shineMaskRect;

	[SerializeField]
	private RectTransform shineRect;

	[SerializeField]
	private List<Image> shineImages;

	private Sequence _sequence;

	private Sequence _shineSequence;

	private float _shineSpeed;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Shine()
	{
	}
}
