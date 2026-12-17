using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class SpriteAnimation : BaseElement
{
	[SerializeField]
	private DownloadImage image;

	[SerializeField]
	private List<SpriteData> sprites;

	[SerializeField]
	[Space]
	private float waitTime;

	[SerializeField]
	private float delayTime;

	[Space]
	[SerializeField]
	private bool play;

	[SerializeField]
	private bool randomStart;

	[Space]
	[SerializeField]
	private bool unscaledTime;

	[Space]
	[SerializeField]
	private List<GameObject> premiumFx;

	private float _timer;

	private float _timerDelay;

	private int _number;

	private bool _autoSetup;

	private List<Vector2> _spritesScale;

	public Image Image => null;

	private bool IsPremiumFX
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public void Setup(List<SpriteData> data = null, List<Vector2> spritesScale = null)
	{
	}

	public override void ResetElement()
	{
	}

	private float TargetTime()
	{
		return 0f;
	}

	private void Update()
	{
	}

	public void Play()
	{
	}

	private void SetSprite(SpriteData spriteData, Vector2 scale)
	{
	}

	public void Stop()
	{
	}

	private void NextSprite()
	{
	}
}
