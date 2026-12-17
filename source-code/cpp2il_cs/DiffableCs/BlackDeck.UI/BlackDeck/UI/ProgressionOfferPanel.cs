namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ProgressionOfferPanel : BaseOfferPanel
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDataOfferActive, Boolean> <>9__18_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDataOfferActive, Int32> <>9__18_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IDataOfferActive, Boolean> <>9__18_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <GetOffersSequence>b__18_0(IDataOfferActive o) { }

		[NullableContext(0)]
		internal int <GetOffersSequence>b__18_1(IDataOfferActive x) { }

		[NullableContext(0)]
		internal bool <GetOffersSequence>b__18_2(IDataOfferActive o) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		[Nullable(0)]
		public Transform item; //Field offset: 0x10

		public <>c__DisplayClass20_0() { }

		internal void <OnOpenAnimation>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		[Nullable(0)]
		public ProgressionOfferPanel <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public Sequence claimSequence; //Field offset: 0x18
		[Nullable(0)]
		public TweenCallback <>9__2; //Field offset: 0x20

		public <>c__DisplayClass21_0() { }

		internal void <OnClaimAnimation>b__2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_1
	{
		[Nullable(0)]
		public Transform arrow; //Field offset: 0x10

		public <>c__DisplayClass21_1() { }

		internal void <OnClaimAnimation>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_2
	{
		[Nullable(0)]
		public Transform item; //Field offset: 0x10
		public Vector3 position; //Field offset: 0x18

		public <>c__DisplayClass21_2() { }

		internal void <OnClaimAnimation>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_3
	{
		[Nullable(0)]
		public Transform arrow; //Field offset: 0x10

		public <>c__DisplayClass21_3() { }

		internal void <OnClaimAnimation>b__3() { }

	}

	[CompilerGenerated]
	private Action OnCloseOffer; //Field offset: 0xB8
	[SerializeField]
	private TMP_Text titleText; //Field offset: 0xC0
	[SerializeField]
	private TMP_Text descriptionText; //Field offset: 0xC8
	[SerializeField]
	private DownloadImage headerImage; //Field offset: 0xD0
	[SerializeField]
	private List<Transform> offersPlacements; //Field offset: 0xD8
	[SerializeField]
	private List<Transform> arrowsTransforms; //Field offset: 0xE0
	[SerializeField]
	private TimerBarUI timerBar; //Field offset: 0xE8
	private readonly List<ProgressionOfferItem> _items; //Field offset: 0xF0
	private IEventTime _eventTime; //Field offset: 0xF8
	private readonly List<Tween> _tweens; //Field offset: 0x100
	private IFeatureTimer _featureTimer; //Field offset: 0x108

	public event Action OnCloseOffer
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public ProgressionOfferPanel() { }

	[CompilerGenerated]
	private void <OnOpenAnimation>b__20_0() { }

	[CompilerGenerated]
	private void <OnOpenAnimation>b__20_2() { }

	[CompilerGenerated]
	public void add_OnCloseOffer(Action value) { }

	private List<IDataOfferActive> GetOffersSequence() { }

	public void OnClaim() { }

	private void OnClaimAnimation() { }

	private void OnOpenAnimation() { }

	[CompilerGenerated]
	public void remove_OnCloseOffer(Action value) { }

	public virtual void ResetElement() { }

	private void SetArrowsState(int itemsCount) { }

	private void SetItemsButtonsState(bool isEnabled) { }

	public virtual void Setup(IDataOfferActive progress, SourceType source) { }

	private void SetupNextOffer() { }

	private void SetupOffers() { }

	private void UpdateTimer() { }

}

