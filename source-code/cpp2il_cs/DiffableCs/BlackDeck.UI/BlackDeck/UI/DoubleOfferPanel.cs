namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class DoubleOfferPanel : BaseOfferPanel
{
	[CompilerGenerated]
	private struct <UpdateLayout>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public DoubleOfferPanel <>4__this; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private Action OnCloseOffer; //Field offset: 0xB8
	[SerializeField]
	private OfferPanel offerFirst; //Field offset: 0xC0
	[SerializeField]
	private OfferPanel offerSecond; //Field offset: 0xC8
	[SerializeField]
	private DownloadImage offerFirstImage; //Field offset: 0xD0
	[SerializeField]
	private DownloadImage offerSecondImage; //Field offset: 0xD8
	[SerializeField]
	private GameObject separator; //Field offset: 0xE0
	[SerializeField]
	private MonoBehaviour[] layoutComponents; //Field offset: 0xE8
	[SerializeField]
	[Space]
	private TMP_Text titleLabel; //Field offset: 0xF0
	[SerializeField]
	private TMP_Text subtitleLabel; //Field offset: 0xF8

	public event Action OnCloseOffer
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public DoubleOfferPanel() { }

	[CompilerGenerated]
	public void add_OnCloseOffer(Action value) { }

	private void InitOfferPanel(OfferPanel offerPanel, DownloadImage image, IDataOfferActive data, SourceType source) { }

	[CompilerGenerated]
	public void remove_OnCloseOffer(Action value) { }

	public virtual void ResetElement() { }

	public virtual void Setup(IDataOfferActive progress, SourceType source) { }

	[AsyncStateMachine(typeof(<UpdateLayout>d__14))]
	private UniTask UpdateLayout() { }

}

