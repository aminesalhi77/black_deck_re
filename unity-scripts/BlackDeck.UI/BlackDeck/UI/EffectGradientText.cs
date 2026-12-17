using DG.Tweening;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class EffectGradientText : MonoBehaviour
{
	[SerializeField]
	private TMP_Text label;

	[SerializeField]
	private int affectedLines;

	[Space]
	[SerializeField]
	private bool useConfig;

	[SerializeField]
	private EffectGradientTextConfig config;

	[Space]
	[SerializeField]
	private Gradient topGradient;

	[SerializeField]
	private Gradient bottomGradient;

	[SerializeField]
	private float scale;

	[SerializeField]
	[Space]
	[Range(0f, 1f)]
	private float shift;

	[SerializeField]
	private bool isTopInvert;

	[SerializeField]
	private bool isBottomInvert;

	[Space]
	[SerializeField]
	private float animationDuration;

	[SerializeField]
	[Range(0f, 1f)]
	private float shiftEndValue;

	[SerializeField]
	private Ease ease;

	private Tween _tween;

	private float _startShiftValue;

	public void SetLabel(TMP_Text textLabel)
	{
	}

	private void UpdateGradient()
	{
	}

	private float Loop(float value)
	{
		return 0f;
	}

	private Tween DoShift()
	{
		return null;
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void SetShift(float value)
	{
	}

	private float GetShift()
	{
		return 0f;
	}

	private void Start()
	{
	}

	private void OnValidate()
	{
	}

	[ContextMenu("ApplyConfig")]
	private void ApplyConfig()
	{
	}
}
