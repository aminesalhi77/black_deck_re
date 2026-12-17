namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class GuildWarBastionBasePopUp : BaseWindowWithData<GuildWarBastionWindowData>, IGuildWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IBaseWindow, Boolean> <>9__20_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <RefreshBastionAsync>b__20_0(IBaseWindow w) { }

	}

	[CompilerGenerated]
	private struct <RefreshBastionAsync>d__20 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GuildWarBastionBasePopUp <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private bool <isOpenedSelf>5__2; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	[Space]
	protected TMP_Text positionText; //Field offset: 0x120
	[SerializeField]
	protected BastionPositionIcon bastionPositionIcon; //Field offset: 0x128
	[SerializeField]
	[Space]
	protected GuildWarBastionHeaderPanel headerPanel; //Field offset: 0x130
	[SerializeField]
	[Space]
	protected EffectScroll scroll; //Field offset: 0x138
	[SerializeField]
	protected RectTransform scrollContent; //Field offset: 0x140
	protected IFeatureGuildWar FeatureGuildWar; //Field offset: 0x148
	protected IFeatureGuilds FeatureGuilds; //Field offset: 0x150
	protected IConfigGuildWarMapLocation LocationConfig; //Field offset: 0x158
	protected bool IsBastionClosed; //Field offset: 0x160
	protected bool IsShowPreloader; //Field offset: 0x161
	protected readonly List<GuildWarBastionBasePlayerInfo> PlayerInfos; //Field offset: 0x168
	protected readonly string BastionLocKey; //Field offset: 0x170

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildWarBastionBasePopUp() { }

	protected void CheckScroll() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnBack() { }

	public virtual void OnCreate() { }

	protected override void OnGuildWarsChanged() { }

	protected virtual void OnOpen() { }

	protected override void RefreshBastion() { }

	[AsyncStateMachine(typeof(<RefreshBastionAsync>d__20))]
	protected UniTask RefreshBastionAsync(CancellationToken token) { }

	public virtual void ResetElement() { }

}

