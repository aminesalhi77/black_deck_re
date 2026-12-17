using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class DefaultButton : ButtonController
{
	[Space]
	[SerializeField]
	private RectTransform button;

	[SerializeField]
	private bool isNoSound;

	private Vector3 _startScale;

	private Vector3 _endScale;

	private Tween _scaleTween;

	private bool _ignoreClick;

	public override bool IsIgnoreClick => false;

	public bool IsAnimated { get; set; }

	protected virtual ConfigEnums.SoundName SoundName => ConfigEnums.SoundName.MusicGame;

	protected override void Start()
	{
	}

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

	private void AnimTween(float time, Vector3 size)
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
