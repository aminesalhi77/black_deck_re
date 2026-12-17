namespace BlackDeck.UI;

public class GuildWarBastionNextDefensePopUp : GuildWarBastionBasePopUp
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<NetworkGuildWarChampion, Boolean> <>9__5_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <RefreshBastion>b__5_0(NetworkGuildWarChampion c) { }

	}

	[CompilerGenerated]
	private struct <GetBastionInfoAsync>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public GuildWarBastionNextDefensePopUp <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(2)]
	private CancellationTokenSource _tokenSource; //Field offset: 0x178

	public GuildWarBastionNextDefensePopUp() { }

	[AsyncStateMachine(typeof(<GetBastionInfoAsync>d__4))]
	private UniTask GetBastionInfoAsync(CancellationToken token) { }

	protected virtual void OnGuildWarsChanged() { }

	protected virtual void OnOpen() { }

	private void OnSetShowPreloader(bool isShowPreloader) { }

	protected virtual void RefreshBastion() { }

	protected virtual void ResetWindow() { }

}

