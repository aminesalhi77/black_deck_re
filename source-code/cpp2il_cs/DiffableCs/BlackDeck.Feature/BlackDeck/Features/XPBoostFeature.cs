namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class XPBoostFeature : FeatureBase, IXPBoostFeature, IFeature
{
	[CompilerGenerated]
	private struct <UseBoost>d__16 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public XPBoostFeature <>4__this; //Field offset: 0x18
		public int amount; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<UseTemporaryResourceRequest> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const int _activeBoostEndSoonTime = 12; //Field offset: 0x0
	[CompilerGenerated]
	private bool <IsActive>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Action<Boolean> OnStateChanged; //Field offset: 0x18
	private bool _isNeedResetShowTimer; //Field offset: 0x20
	private IFeatureTimer _featureTimer; //Field offset: 0x28
	private DataFeatureRank _dataFeatureRank; //Field offset: 0x30

	public override event Action<Boolean> OnStateChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public private override bool IsActive
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public override bool IsBoostEndSoon
	{
		 get { } //Length: 4
	}

	public override bool IsNeedResetShowTimer
	{
		 get { } //Length: 8
	}

	public XPBoostFeature() { }

	[CompilerGenerated]
	public override void add_OnStateChanged(Action<Boolean> value) { }

	private bool CheckBoostEndSoon() { }

	private bool CheckShowPopUp() { }

	public override void CheckToActivate() { }

	private void CheckToDeactivate() { }

	[CompilerGenerated]
	public override bool get_IsActive() { }

	public override bool get_IsBoostEndSoon() { }

	public override bool get_IsNeedResetShowTimer() { }

	public override string GetTimeLeft() { }

	public override bool IsNeedShowPopUp(OfferDisplayArea displayArea) { }

	public virtual void OnInitialized() { }

	[CompilerGenerated]
	public override void remove_OnStateChanged(Action<Boolean> value) { }

	public override void ResetShowPopUpCooldown(bool isNeedReset = true) { }

	[CompilerGenerated]
	private void set_IsActive(bool value) { }

	private void TimerUpdatedHandler() { }

	private void UpdateState(bool newState) { }

	[AsyncStateMachine(typeof(<UseBoost>d__16))]
	public override UniTask UseBoost(int amount, CancellationToken token) { }

}

