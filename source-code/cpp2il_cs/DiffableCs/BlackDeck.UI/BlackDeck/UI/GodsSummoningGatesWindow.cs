namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GodsSummoningGatesWindow : SummoningGatesWindow
{
	[SerializeField]
	private DownloadImage backgroundImage; //Field offset: 0x1B8
	[SerializeField]
	private SummonGodShardUpgradePanel upgradePanel; //Field offset: 0x1C0
	[SerializeField]
	[Space]
	private Transform background; //Field offset: 0x1C8
	[SerializeField]
	private Vector3 backgroundStartScale; //Field offset: 0x1D0
	[SerializeField]
	private Ease backgroundEase; //Field offset: 0x1DC
	[SerializeField]
	private float backgroundStartTweenDuration; //Field offset: 0x1E0
	[Nullable(2)]
	private Tween _upgradePanelTween; //Field offset: 0x1E8

	public GodsSummoningGatesWindow() { }

	[CompilerGenerated]
	private void <FadePanel>b__13_0() { }

	private void FadePanel(float alpha, float duration, float delay = 0) { }

	protected virtual void HideCard(bool fast = false) { }

	protected virtual void OnOpen() { }

	public virtual void ResetElement() { }

	protected virtual void SetupOnCreate() { }

	protected virtual void ShowCard() { }

	protected virtual void ShowSummoningResult() { }

}

