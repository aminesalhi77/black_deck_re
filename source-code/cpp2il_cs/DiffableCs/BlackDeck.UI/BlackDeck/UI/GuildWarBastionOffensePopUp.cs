namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarBastionOffensePopUp : GuildWarBastionBasePopUp
{
	[CompilerGenerated]
	private struct <GetBastionInfoAsync>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GuildWarBastionOffensePopUp <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	[Space]
	private TopPanel topPanel; //Field offset: 0x178
	[SerializeField]
	[Space]
	private GameObject warEndsTimerPanel; //Field offset: 0x180
	[SerializeField]
	private TimerBarUI warEndsTimerBar; //Field offset: 0x188
	private IFeatureTimer _featureTimer; //Field offset: 0x190
	private readonly int _leftMinutesWarForShowPanel; //Field offset: 0x198
	private readonly List<NetworkGuildWarAction> _inFightActions; //Field offset: 0x1A0
	[Nullable(2)]
	private CancellationTokenSource _tokenSource; //Field offset: 0x1A8

	public GuildWarBastionOffensePopUp() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <OnTimerUpdated>b__13_0(NetworkGuildWarAction action) { }

	[AsyncStateMachine(typeof(<GetBastionInfoAsync>d__11))]
	private UniTask GetBastionInfoAsync(CancellationToken token) { }

	public virtual void OnCreate() { }

	protected virtual void OnGuildWarsChanged() { }

	protected virtual void OnOpen() { }

	private void OnTimerUpdated() { }

	protected virtual void RefreshBastion() { }

	public virtual void ResetElement() { }

}

