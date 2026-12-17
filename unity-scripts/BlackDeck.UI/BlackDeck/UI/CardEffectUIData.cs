using DG.Tweening;
using UnityEngine;

namespace BlackDeck.UI;

public class CardEffectUIData
{
	private Tween _tween;

	public ConfigEnums.CardParticleEffectsType ParticleType { get; set; }

	public ConfigEnums.CardCanvasEffectsType CanvasType { get; set; }

	public ConfigEnums.CardAnimationEffectsType AnimationType { get; set; }

	public Tween Tween
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool IsPlay { get; set; }

	public RectTransform FollowTarget { get; set; }

	public bool FollowRotation => false;

	public CardEffectUIData(ConfigEnums.CardParticleEffectsType particleType)
	{
	}

	public CardEffectUIData(ConfigEnums.CardCanvasEffectsType canvasType)
	{
	}

	public CardEffectUIData(ConfigEnums.CardAnimationEffectsType animationType)
	{
	}
}
