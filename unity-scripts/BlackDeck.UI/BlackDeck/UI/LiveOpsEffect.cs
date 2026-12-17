using DG.Tweening;
using UnityEngine;

namespace BlackDeck.UI;

public class LiveOpsEffect : MonoBehaviour
{
	[SerializeField]
	private RectTransform lineRect;

	[SerializeField]
	private float shineRepeatTime;

	[SerializeField]
	private float shineSpeed;

	[SerializeField]
	private float shinePosDelta;

	private Sequence _tween;

	public void Setup()
	{
	}

	private void OnDisable()
	{
	}
}
