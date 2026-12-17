using Coffee.UIEffects;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class GlowButton : ButtonController
{
	[Space]
	[SerializeField]
	private UIEffect effect;

	private const float StartColorFactor = 0f;

	private const float EndColorFactor = 0.5f;

	private Tween _scaleTween;

	private bool _ignoreClick;

	public override bool IsIgnoreClick => false;

	public bool IsAnimated { get; set; }

	protected virtual ConfigEnums.SoundName SoundName => ConfigEnums.SoundName.MusicGame;

	public override void OnPointerClick(PointerEventData eventData)
	{
	}

	public override void OnPointerUp(PointerEventData eventData)
	{
	}

	public override void OnPointerDown(PointerEventData eventData)
	{
	}

	public override void OnPointerExit(PointerEventData eventData)
	{
	}

	protected override void OnDestroy()
	{
	}

	private void StopTween()
	{
	}

	private void AnimTween(float time, float colorFactor)
	{
	}

	public override void SetMaterialDirty()
	{
	}

	public override void SetVerticesDirty()
	{
	}

	protected override void OnPopulateMesh(VertexHelper vh)
	{
	}
}
