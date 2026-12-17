namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SoulMixerPopUp : BaseWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IBaseWindow, Boolean> <>9__28_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <MixSoulsAsync>b__28_0(IBaseWindow x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass34_0
	{
		[Nullable(0)]
		public SoulMixerPopUp <>4__this; //Field offset: 0x10
		public ResourceType toResourceType; //Field offset: 0x18

		public <>c__DisplayClass34_0() { }

		[NullableContext(0)]
		internal bool <OnSelectedResourceType>b__0(IResourceItem r) { }

		[NullableContext(0)]
		internal bool <OnSelectedResourceType>b__1(IResourceItem r) { }

	}

	[CompilerGenerated]
	private struct <MixSoulsAsync>d__28 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public SoulMixerPopUp <>4__this; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Header("Unique")]
	[SerializeField]
	private SoulStatic fromSoulStatic; //Field offset: 0x118
	[SerializeField]
	private SoulStatic toSoulStatic; //Field offset: 0x120
	[SerializeField]
	private Slider slider; //Field offset: 0x128
	[SerializeField]
	private TMP_Text sliderText; //Field offset: 0x130
	[SerializeField]
	private CoinButton mixButton; //Field offset: 0x138
	[SerializeField]
	private SwapStateButton minusButton; //Field offset: 0x140
	[SerializeField]
	private SwapStateButton plusButton; //Field offset: 0x148
	[SerializeField]
	private SwapStateButton maxButton; //Field offset: 0x150
	[SerializeField]
	private SoulButton[] soulButtons; //Field offset: 0x158
	private IFeatureCardAscension _featureCardAscension; //Field offset: 0x160
	private int _amount; //Field offset: 0x168
	private int _minValue; //Field offset: 0x16C
	private int _maxValue; //Field offset: 0x170
	private int _currentValue; //Field offset: 0x174
	private int _gold; //Field offset: 0x178
	private IReadOnlyList<IResourceItem> _soulResources; //Field offset: 0x180
	private bool _selectedResourceTypeInit; //Field offset: 0x188
	private ResourceType _selectedResourceType; //Field offset: 0x18C
	private UniTask _currentTask; //Field offset: 0x190

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public SoulMixerPopUp() { }

	public virtual WindowType get_WindowType() { }

	[AsyncStateMachine(typeof(<MixSoulsAsync>d__28))]
	private UniTask MixSoulsAsync() { }

	public void OnMaxTap() { }

	public void OnMinusTap() { }

	private void OnMixSouls(ResourceType arg1, int arg2) { }

	public void OnMixTap() { }

	public void OnPlusTap() { }

	private void OnResourceChanged(IEventBase eventBase) { }

	private void OnSelectedResourceType(ResourceType selectedResourceType) { }

	private void OnSelectedSoulButton(SoulButton selectedSoulButton) { }

	public void OnUpdateSlider() { }

	public virtual void OnVisible() { }

	protected virtual void ResetWindow() { }

	public void Setup(ResourceType resourceType) { }

	private void UpdatePrice() { }

	private void UpdateSouls() { }

}

