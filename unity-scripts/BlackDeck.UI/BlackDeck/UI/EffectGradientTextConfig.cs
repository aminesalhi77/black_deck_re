using DG.Tweening;
using UnityEngine;

namespace BlackDeck.UI;

[CreateAssetMenu(fileName = "EffectGradientTextConfig", menuName = "ScriptableObject/EffectConfig/EffectGradientTextConfig")]
public class EffectGradientTextConfig : ScriptableObject
{
	public Gradient topGradient;

	public Gradient bottomGradient;

	public float scale;

	[Range(0f, 1f)]
	[Space]
	public float shift;

	public bool isTopInvert;

	public bool isBottomInvert;

	[Space]
	public float animationDuration;

	[Range(0f, 1f)]
	public float shiftEndValue;

	public Ease ease;
}
