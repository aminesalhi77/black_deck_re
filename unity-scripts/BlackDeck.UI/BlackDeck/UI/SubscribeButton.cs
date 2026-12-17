using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class SubscribeButton : BaseElement
{
	[SerializeField]
	private bool hasDisableState;

	[SerializeField]
	private DownloadImage subscribeImage;

	[SerializeField]
	private string disableSpriteName;

	[SerializeField]
	[Space]
	private RectTransform position;

	[Space]
	[SerializeField]
	private List<ParticlePlay> effects;

	private IFeatureSubscribe _subscribeFeature;

	private bool _state;

	public override void OnCreate()
	{
	}

	public void Setup()
	{
	}

	public override void ResetElement()
	{
	}

	private void PlayEffects()
	{
	}

	private void SubscribeChanged()
	{
	}

	private void Activate()
	{
	}

	public void OnButtonClick()
	{
	}
}
