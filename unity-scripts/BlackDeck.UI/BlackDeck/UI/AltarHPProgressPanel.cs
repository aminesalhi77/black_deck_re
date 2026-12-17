using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class AltarHPProgressPanel : BaseElement
{
	[SerializeField]
	private Slider animationProgress;

	[SerializeField]
	private Slider hpProgress;

	[SerializeField]
	private TMP_Text hpText;

	private const float AnimationDelay = 0.5f;

	private const float AnimationDuration = 0.2f;

	private const float AnimationTextScale = 1.1f;

	private const float AnimationTextDuration = 0.3f;

	private Tween _animation;

	private Tween _animationText;

	private int _value;

	private int _maxValue;

	public void SetHP(int value, int maxValue)
	{
	}

	public void SetHPAnimation(int value, int maxValue, string hpTextFormat = null)
	{
	}

	public override void ResetElement()
	{
	}
}
