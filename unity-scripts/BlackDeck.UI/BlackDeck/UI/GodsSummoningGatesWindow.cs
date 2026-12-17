using DG.Tweening;
using UnityEngine;

namespace BlackDeck.UI;

public class GodsSummoningGatesWindow : SummoningGatesWindow
{
	[SerializeField]
	private DownloadImage backgroundImage;

	[SerializeField]
	private SummonGodShardUpgradePanel upgradePanel;

	[Space]
	[SerializeField]
	private Transform background;

	[SerializeField]
	private Vector3 backgroundStartScale;

	[SerializeField]
	private Ease backgroundEase;

	[SerializeField]
	private float backgroundStartTweenDuration;

	private Tween? _upgradePanelTween;

	protected override void OnOpen()
	{
	}

	public override void ResetElement()
	{
	}

	protected override void SetupOnCreate()
	{
	}

	protected override void ShowSummoningResult()
	{
	}

	protected override void ShowCard()
	{
	}

	protected override void HideCard(bool fast = false)
	{
	}

	private void FadePanel(float alpha, float duration, float delay = 0f)
	{
	}
}
