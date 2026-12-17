using DG.Tweening;
using UnityEngine;

namespace BlackDeck.UI;

public abstract class SummonCardBaseUI : CardBaseUI
{
	[Space]
	[SerializeField]
	protected CanvasGroup infoPanel;

	[SerializeField]
	protected CanvasGroup fade;

	[SerializeField]
	[Space]
	private GameObject foilState;

	protected IDeckCard DeckCard;

	private bool? _isFadeShow;

	private Tween _fadeTween;

	private bool? _isInfoShow;

	private Tween _infoTween;

	private bool? _isLight;

	private Tween _lightTween;

	protected void Setup(IDeckCard deckCard)
	{
	}

	public virtual void Setup(ISummonItem summonItem, int id = -1, SummonSnapScroll scroll = null, bool isFoil = false, bool isLevelCapped = true, bool showUpgrade = false, bool showName = true, bool simpleIcon = false, bool isRarityLabel = false)
	{
	}

	public override void ResetElement()
	{
	}

	public virtual void SetActive(bool fast = false)
	{
	}

	public virtual void SetInactive(bool fast = false)
	{
	}

	protected void SetStateFade(bool state, bool fast, bool changeRaycasts = true)
	{
	}

	protected void StopFadeTween()
	{
	}

	protected void SetStateInfo(bool state, bool fast, bool changeRaycasts = true)
	{
	}

	protected void StopInfoTween()
	{
	}

	protected void SetStateLight(CanvasGroup lightCanvas, bool state)
	{
	}

	protected void StopLightTween()
	{
	}

	public virtual void ShowBySummoningGate(bool isLight = true)
	{
	}

	public virtual void HideBySummoningGate(bool fast = false)
	{
	}
}
