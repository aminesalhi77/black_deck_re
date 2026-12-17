namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public abstract class SummonCardBaseUI : CardBaseUI
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		[Nullable(0)]
		public SummonCardBaseUI <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public CanvasGroup lightCanvas; //Field offset: 0x18

		public <>c__DisplayClass19_0() { }

		internal void <SetStateLight>g__Action1|0() { }

		internal void <SetStateLight>g__Action2|1() { }

	}

	[SerializeField]
	[Space]
	protected CanvasGroup infoPanel; //Field offset: 0x90
	[SerializeField]
	protected CanvasGroup fade; //Field offset: 0x98
	[SerializeField]
	[Space]
	private GameObject foilState; //Field offset: 0xA0
	protected IDeckCard DeckCard; //Field offset: 0xA8
	private Nullable<Boolean> _isFadeShow; //Field offset: 0xB0
	private Tween _fadeTween; //Field offset: 0xB8
	private Nullable<Boolean> _isInfoShow; //Field offset: 0xC0
	private Tween _infoTween; //Field offset: 0xC8
	private Nullable<Boolean> _isLight; //Field offset: 0xD0
	private Tween _lightTween; //Field offset: 0xD8

	protected SummonCardBaseUI() { }

	public override void HideBySummoningGate(bool fast = false) { }

	public virtual void ResetElement() { }

	public override void SetActive(bool fast = false) { }

	public override void SetInactive(bool fast = false) { }

	protected void SetStateFade(bool state, bool fast, bool changeRaycasts = true) { }

	protected void SetStateInfo(bool state, bool fast, bool changeRaycasts = true) { }

	protected void SetStateLight(CanvasGroup lightCanvas, bool state) { }

	protected void Setup(IDeckCard deckCard) { }

	public override void Setup(ISummonItem summonItem, int id = -1, SummonSnapScroll scroll = null, bool isFoil = false, bool isLevelCapped = true, bool showUpgrade = false, bool showName = true, bool simpleIcon = false, bool isRarityLabel = false) { }

	public override void ShowBySummoningGate(bool isLight = true) { }

	protected void StopFadeTween() { }

	protected void StopInfoTween() { }

	protected void StopLightTween() { }

}

