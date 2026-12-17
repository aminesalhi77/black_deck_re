using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class PreloaderAnimation : BaseElement
{
	[SerializeField]
	private Image image;

	[SerializeField]
	private List<Sprite> sprites;

	[Space]
	[SerializeField]
	private float waitTime;

	[SerializeField]
	private float delayTime;

	[Space]
	[SerializeField]
	private bool play;

	[SerializeField]
	private bool randomStart;

	[SerializeField]
	[Space]
	private bool unscaledTime;

	private float _timer;

	private float _timerDelay;

	private int _number;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Setup()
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

	private void SetSprite(Sprite sprite)
	{
	}

	public void Stop()
	{
	}

	private void NextSprite()
	{
	}
}
