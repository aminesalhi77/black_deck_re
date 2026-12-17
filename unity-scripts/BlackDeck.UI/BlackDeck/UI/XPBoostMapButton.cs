using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class XPBoostMapButton : BaseElement
{
	[SerializeField]
	private bool _hasDisableState;

	[SerializeField]
	private DownloadImage _image;

	[SerializeField]
	private string _enableSpriteName;

	[SerializeField]
	private string _disableSpriteName;

	[Space]
	[SerializeField]
	private RectTransform _position;

	[SerializeField]
	private DefaultButton _clickButton;

	[SerializeField]
	[Space]
	private List<ParticlePlay> _effects;

	private IXPBoostFeature _xpBoostFeature;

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

	private void ClickHandler()
	{
	}

	private void PlayEffects()
	{
	}

	private void StateChangedHandler(bool isEnable)
	{
	}

	private void Activate()
	{
	}
}
