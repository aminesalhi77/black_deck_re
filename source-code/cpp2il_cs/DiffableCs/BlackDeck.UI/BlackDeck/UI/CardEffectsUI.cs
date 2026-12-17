namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(CanvasGroup))]
public class CardEffectsUI : PoolElement
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public CardParticleEffectsType type; //Field offset: 0x10

		public <>c__DisplayClass11_0() { }

		internal bool <GetFXData>b__0(CardEffectUIData item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public CardCanvasEffectsType type; //Field offset: 0x10

		public <>c__DisplayClass12_0() { }

		internal bool <GetFXData>b__0(CardEffectUIData item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		public CardAnimationEffectsType type; //Field offset: 0x10

		public <>c__DisplayClass13_0() { }

		internal bool <GetFXData>b__0(CardEffectUIData item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		[Nullable(0)]
		public CardEffectsUI <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public Action callback; //Field offset: 0x18

		public <>c__DisplayClass14_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_1
	{
		[Nullable(0)]
		public CardEffectUIData fx; //Field offset: 0x10
		[Nullable(0)]
		public <>c__DisplayClass14_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass14_1() { }

		internal void <Play>g__Action|0() { }

		internal void <Play>g__Action|1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_0
	{
		[Nullable(0)]
		public CardEffectsUI <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public CardEffectUIData data; //Field offset: 0x18

		public <>c__DisplayClass18_0() { }

		internal void <Stop>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		[Nullable(0)]
		public CardEffectUIData data; //Field offset: 0x10
		[Nullable(0)]
		public CardEffectsUI <>4__this; //Field offset: 0x18

		public <>c__DisplayClass19_0() { }

		internal void <StopAll>g__Action|0() { }

	}

	private const float StateSwitchTime = 0.25; //Field offset: 0x0
	private readonly Dictionary<CardParticleEffectsType, ParticlePlay> _particleByEnum; //Field offset: 0x50
	private readonly Dictionary<CardCanvasEffectsType, CanvasGroup> _canvasByEnum; //Field offset: 0x58
	private readonly Dictionary<CardCanvasEffectsType, RectTransform> _canvasRectByEnum; //Field offset: 0x60
	private readonly Dictionary<CardAnimationEffectsType, BattleAnimationEffect> _cardAnimationByEnum; //Field offset: 0x68
	private readonly List<CardEffectUIData> _data; //Field offset: 0x70
	private CanvasGroup _mainCanvasGroup; //Field offset: 0x78
	[CompilerGenerated]
	private bool <IsShow>k__BackingField; //Field offset: 0x80
	private Tween _showTween; //Field offset: 0x88
	[CompilerGenerated]
	private bool <IsInPool>k__BackingField; //Field offset: 0x90

	public private bool IsInPool
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	private bool IsShow
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public CardEffectsUI() { }

	[CompilerGenerated]
	public bool get_IsInPool() { }

	[CompilerGenerated]
	private bool get_IsShow() { }

	[NullableContext(2)]
	private CardEffectUIData GetFXData(CardParticleEffectsType type) { }

	[NullableContext(2)]
	private CardEffectUIData GetFXData(CardCanvasEffectsType type) { }

	[NullableContext(2)]
	private CardEffectUIData GetFXData(CardAnimationEffectsType type) { }

	public void Hide() { }

	public virtual void OnCreate() { }

	public virtual void OnGetInPool() { }

	public virtual void OnReturnToPool() { }

	public void Play(CardParticleEffectsType type, RectTransform target, Action callback) { }

	public void Play(CardCanvasEffectsType type, RectTransform target) { }

	[NullableContext(2)]
	public void Play(CardAnimationEffectsType type, RectTransform target, Action callback, Action animationCallback) { }

	[NullableContext(2)]
	private void Play(RectTransform target, Action callback = null, Action animationCallback = null) { }

	private void Release(CardEffectUIData data) { }

	public virtual void ResetElement() { }

	private void ResetShow() { }

	[CompilerGenerated]
	private void set_IsInPool(bool value) { }

	[CompilerGenerated]
	private void set_IsShow(bool value) { }

	private void Setup(CardCanvasEffectsType type) { }

	private void Setup(CardParticleEffectsType type) { }

	private void Setup(CardAnimationEffectsType type) { }

	public void Show() { }

	public void Stop(CardCanvasEffectsType type) { }

	public void StopAll() { }

	private void StopFollowing(CardEffectUIData data) { }

	private void StopShow() { }

	private void ToFollowUp(CardEffectUIData data, RectTransform target) { }

	private void UpdateState() { }

}

