namespace Nakama;

public class Client : IClient
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass100_0
	{
		public Client <>4__this; //Field offset: 0x10
		public ISession session; //Field offset: 0x18
		public List<ApiReadStorageObjectId> objects; //Field offset: 0x20
		public CancellationToken canceller; //Field offset: 0x28

		public <>c__DisplayClass100_0() { }

		internal Task<IApiStorageObjects> <ReadStorageObjectsAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass101_0
	{
		public Client <>4__this; //Field offset: 0x10
		public ISession session; //Field offset: 0x18
		public string id; //Field offset: 0x20
		public string payload; //Field offset: 0x28
		public CancellationToken canceller; //Field offset: 0x30

		public <>c__DisplayClass101_0() { }

		internal Task<IApiRpc> <RpcAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass106_0
	{
		public Client <>4__this; //Field offset: 0x10
		public string authToken; //Field offset: 0x18
		public string refreshToken; //Field offset: 0x20
		public CancellationToken canceller; //Field offset: 0x28

		public <>c__DisplayClass106_0() { }

		internal Task <SessionLogoutAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass107_0
	{
		public Client <>4__this; //Field offset: 0x10
		public ISession session; //Field offset: 0x18
		public Dictionary<String, String> vars; //Field offset: 0x20
		public CancellationToken canceller; //Field offset: 0x28

		public <>c__DisplayClass107_0() { }

		internal Task<IApiSession> <SessionRefreshAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass109_0
	{
		public Client <>4__this; //Field offset: 0x10
		public ISession session; //Field offset: 0x18
		public string token; //Field offset: 0x20
		public CancellationToken canceller; //Field offset: 0x28

		public <>c__DisplayClass109_0() { }

		internal Task <UnlinkAppleAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass110_0
	{
		public Client <>4__this; //Field offset: 0x10
		public ISession session; //Field offset: 0x18
		public string id; //Field offset: 0x20
		public CancellationToken canceller; //Field offset: 0x28

		public <>c__DisplayClass110_0() { }

		internal Task <UnlinkCustomAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass111_0
	{
		public Client <>4__this; //Field offset: 0x10
		public ISession session; //Field offset: 0x18
		public string id; //Field offset: 0x20
		public CancellationToken canceller; //Field offset: 0x28

		public <>c__DisplayClass111_0() { }

		internal Task <UnlinkDeviceAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass113_0
	{
		public Client <>4__this; //Field offset: 0x10
		public ISession session; //Field offset: 0x18
		public string token; //Field offset: 0x20
		public CancellationToken canceller; //Field offset: 0x28

		public <>c__DisplayClass113_0() { }

		internal Task <UnlinkFacebookAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass115_0
	{
		public Client <>4__this; //Field offset: 0x10
		public ISession session; //Field offset: 0x18
		public string token; //Field offset: 0x20
		public CancellationToken canceller; //Field offset: 0x28

		public <>c__DisplayClass115_0() { }

		internal Task <UnlinkGoogleAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass117_0
	{
		public Client <>4__this; //Field offset: 0x10
		public ISession session; //Field offset: 0x18
		public string avatarUrl; //Field offset: 0x20
		public string displayName; //Field offset: 0x28
		public string langTag; //Field offset: 0x30
		public string location; //Field offset: 0x38
		public string timezone; //Field offset: 0x40
		public string username; //Field offset: 0x48
		public CancellationToken canceller; //Field offset: 0x50

		public <>c__DisplayClass117_0() { }

		internal Task <UpdateAccountAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass126_0
	{
		public Client <>4__this; //Field offset: 0x10
		public ISession session; //Field offset: 0x18
		public List<ApiWriteStorageObject> writes; //Field offset: 0x20
		public CancellationToken canceller; //Field offset: 0x28

		public <>c__DisplayClass126_0() { }

		internal Task<IApiStorageObjectAcks> <WriteStorageObjectsAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass44_0
	{
		public Client <>4__this; //Field offset: 0x10
		public string token; //Field offset: 0x18
		public Dictionary<String, String> vars; //Field offset: 0x20
		public bool create; //Field offset: 0x28
		public string username; //Field offset: 0x30
		public CancellationToken canceller; //Field offset: 0x38

		public <>c__DisplayClass44_0() { }

		internal Task<IApiSession> <AuthenticateAppleAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass45_0
	{
		public Client <>4__this; //Field offset: 0x10
		public string id; //Field offset: 0x18
		public Dictionary<String, String> vars; //Field offset: 0x20
		public bool create; //Field offset: 0x28
		public string username; //Field offset: 0x30
		public CancellationToken canceller; //Field offset: 0x38

		public <>c__DisplayClass45_0() { }

		internal Task<IApiSession> <AuthenticateCustomAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass46_0
	{
		public Client <>4__this; //Field offset: 0x10
		public string id; //Field offset: 0x18
		public Dictionary<String, String> vars; //Field offset: 0x20
		public bool create; //Field offset: 0x28
		public string username; //Field offset: 0x30
		public CancellationToken canceller; //Field offset: 0x38

		public <>c__DisplayClass46_0() { }

		internal Task<IApiSession> <AuthenticateDeviceAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass48_0
	{
		public Client <>4__this; //Field offset: 0x10
		public string token; //Field offset: 0x18
		public Dictionary<String, String> vars; //Field offset: 0x20
		public bool create; //Field offset: 0x28
		public string username; //Field offset: 0x30
		public bool import; //Field offset: 0x38
		public CancellationToken canceller; //Field offset: 0x40

		public <>c__DisplayClass48_0() { }

		internal Task<IApiSession> <AuthenticateFacebookAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass50_0
	{
		public Client <>4__this; //Field offset: 0x10
		public string token; //Field offset: 0x18
		public Dictionary<String, String> vars; //Field offset: 0x20
		public bool create; //Field offset: 0x28
		public string username; //Field offset: 0x30
		public CancellationToken canceller; //Field offset: 0x38

		public <>c__DisplayClass50_0() { }

		internal Task<IApiSession> <AuthenticateGoogleAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass59_0
	{
		public Client <>4__this; //Field offset: 0x10
		public ISession session; //Field offset: 0x18
		public IEnumerable<String> ids; //Field offset: 0x20
		public CancellationToken canceller; //Field offset: 0x28

		public <>c__DisplayClass59_0() { }

		internal Task <DeleteNotificationsAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass64_0
	{
		public Client <>4__this; //Field offset: 0x10
		public ISession session; //Field offset: 0x18
		public CancellationToken canceller; //Field offset: 0x20

		public <>c__DisplayClass64_0() { }

		internal Task<IApiAccount> <GetAccountAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass73_0
	{
		public Client <>4__this; //Field offset: 0x10
		public ISession session; //Field offset: 0x18
		public string token; //Field offset: 0x20
		public CancellationToken canceller; //Field offset: 0x28

		public <>c__DisplayClass73_0() { }

		internal Task <LinkAppleAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass74_0
	{
		public Client <>4__this; //Field offset: 0x10
		public ISession session; //Field offset: 0x18
		public string id; //Field offset: 0x20
		public CancellationToken canceller; //Field offset: 0x28

		public <>c__DisplayClass74_0() { }

		internal Task <LinkCustomAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass75_0
	{
		public Client <>4__this; //Field offset: 0x10
		public ISession session; //Field offset: 0x18
		public string id; //Field offset: 0x20
		public CancellationToken canceller; //Field offset: 0x28

		public <>c__DisplayClass75_0() { }

		internal Task <LinkDeviceAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass77_0
	{
		public Client <>4__this; //Field offset: 0x10
		public ISession session; //Field offset: 0x18
		public string token; //Field offset: 0x20
		public Nullable<Boolean> import; //Field offset: 0x28
		public CancellationToken canceller; //Field offset: 0x30

		public <>c__DisplayClass77_0() { }

		internal Task <LinkFacebookAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass79_0
	{
		public Client <>4__this; //Field offset: 0x10
		public ISession session; //Field offset: 0x18
		public string token; //Field offset: 0x20
		public CancellationToken canceller; //Field offset: 0x28

		public <>c__DisplayClass79_0() { }

		internal Task <LinkGoogleAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass82_0
	{
		public Client <>4__this; //Field offset: 0x10
		public ISession session; //Field offset: 0x18
		public string channelId; //Field offset: 0x20
		public int limit; //Field offset: 0x28
		public bool forward; //Field offset: 0x2C
		public string cursor; //Field offset: 0x30
		public CancellationToken canceller; //Field offset: 0x38

		public <>c__DisplayClass82_0() { }

		internal Task<IApiChannelMessageList> <ListChannelMessagesAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass89_0
	{
		public Client <>4__this; //Field offset: 0x10
		public ISession session; //Field offset: 0x18
		public int limit; //Field offset: 0x20
		public string cacheableCursor; //Field offset: 0x28
		public CancellationToken canceller; //Field offset: 0x30

		public <>c__DisplayClass89_0() { }

		internal Task<IApiNotificationList> <ListNotificationsAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass92_0
	{
		public Client <>4__this; //Field offset: 0x10
		public ISession session; //Field offset: 0x18
		public string cursor; //Field offset: 0x20
		public int limit; //Field offset: 0x28
		public CancellationToken canceller; //Field offset: 0x30

		public <>c__DisplayClass92_0() { }

		internal Task<IApiSubscriptionList> <ListSubscriptionsAsync>b__0() { }

	}

	[CompilerGenerated]
	private struct <AuthenticateAppleAsync>d__44 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<ISession> <>t__builder; //Field offset: 0x8
		public Client <>4__this; //Field offset: 0x20
		public string token; //Field offset: 0x28
		public Dictionary<String, String> vars; //Field offset: 0x30
		public bool create; //Field offset: 0x38
		public string username; //Field offset: 0x40
		public CancellationToken canceller; //Field offset: 0x48
		public RetryConfiguration retryConfiguration; //Field offset: 0x50
		private TaskAwaiter<IApiSession> <>u__1; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <AuthenticateCustomAsync>d__45 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<ISession> <>t__builder; //Field offset: 0x8
		public Client <>4__this; //Field offset: 0x20
		public string id; //Field offset: 0x28
		public Dictionary<String, String> vars; //Field offset: 0x30
		public bool create; //Field offset: 0x38
		public string username; //Field offset: 0x40
		public CancellationToken canceller; //Field offset: 0x48
		public RetryConfiguration retryConfiguration; //Field offset: 0x50
		private TaskAwaiter<IApiSession> <>u__1; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <AuthenticateDeviceAsync>d__46 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<ISession> <>t__builder; //Field offset: 0x8
		public Client <>4__this; //Field offset: 0x20
		public string id; //Field offset: 0x28
		public Dictionary<String, String> vars; //Field offset: 0x30
		public bool create; //Field offset: 0x38
		public string username; //Field offset: 0x40
		public CancellationToken canceller; //Field offset: 0x48
		public RetryConfiguration retryConfiguration; //Field offset: 0x50
		private TaskAwaiter<IApiSession> <>u__1; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <AuthenticateFacebookAsync>d__48 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<ISession> <>t__builder; //Field offset: 0x8
		public Client <>4__this; //Field offset: 0x20
		public string token; //Field offset: 0x28
		public Dictionary<String, String> vars; //Field offset: 0x30
		public bool create; //Field offset: 0x38
		public string username; //Field offset: 0x40
		public bool import; //Field offset: 0x48
		public CancellationToken canceller; //Field offset: 0x50
		public RetryConfiguration retryConfiguration; //Field offset: 0x58
		private TaskAwaiter<IApiSession> <>u__1; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <AuthenticateGoogleAsync>d__50 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<ISession> <>t__builder; //Field offset: 0x8
		public Client <>4__this; //Field offset: 0x20
		public string token; //Field offset: 0x28
		public Dictionary<String, String> vars; //Field offset: 0x30
		public bool create; //Field offset: 0x38
		public string username; //Field offset: 0x40
		public CancellationToken canceller; //Field offset: 0x48
		public RetryConfiguration retryConfiguration; //Field offset: 0x50
		private TaskAwaiter<IApiSession> <>u__1; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <DeleteNotificationsAsync>d__59 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Client <>4__this; //Field offset: 0x20
		public ISession session; //Field offset: 0x28
		public IEnumerable<String> ids; //Field offset: 0x30
		public CancellationToken canceller; //Field offset: 0x38
		public RetryConfiguration retryConfiguration; //Field offset: 0x40
		private <>c__DisplayClass59_0 <>8__1; //Field offset: 0x48
		private TaskAwaiter<ISession> <>u__1; //Field offset: 0x50
		private TaskAwaiter <>u__2; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetAccountAsync>d__64 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IApiAccount> <>t__builder; //Field offset: 0x8
		public Client <>4__this; //Field offset: 0x20
		public ISession session; //Field offset: 0x28
		public CancellationToken canceller; //Field offset: 0x30
		public RetryConfiguration retryConfiguration; //Field offset: 0x38
		private <>c__DisplayClass64_0 <>8__1; //Field offset: 0x40
		private TaskAwaiter<ISession> <>u__1; //Field offset: 0x48
		private TaskAwaiter<IApiAccount> <>u__2; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LinkAppleAsync>d__73 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Client <>4__this; //Field offset: 0x20
		public ISession session; //Field offset: 0x28
		public string token; //Field offset: 0x30
		public CancellationToken canceller; //Field offset: 0x38
		public RetryConfiguration retryConfiguration; //Field offset: 0x40
		private <>c__DisplayClass73_0 <>8__1; //Field offset: 0x48
		private TaskAwaiter<ISession> <>u__1; //Field offset: 0x50
		private TaskAwaiter <>u__2; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LinkCustomAsync>d__74 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Client <>4__this; //Field offset: 0x20
		public ISession session; //Field offset: 0x28
		public string id; //Field offset: 0x30
		public CancellationToken canceller; //Field offset: 0x38
		public RetryConfiguration retryConfiguration; //Field offset: 0x40
		private <>c__DisplayClass74_0 <>8__1; //Field offset: 0x48
		private TaskAwaiter<ISession> <>u__1; //Field offset: 0x50
		private TaskAwaiter <>u__2; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LinkDeviceAsync>d__75 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Client <>4__this; //Field offset: 0x20
		public ISession session; //Field offset: 0x28
		public string id; //Field offset: 0x30
		public CancellationToken canceller; //Field offset: 0x38
		public RetryConfiguration retryConfiguration; //Field offset: 0x40
		private <>c__DisplayClass75_0 <>8__1; //Field offset: 0x48
		private TaskAwaiter<ISession> <>u__1; //Field offset: 0x50
		private TaskAwaiter <>u__2; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LinkFacebookAsync>d__77 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Client <>4__this; //Field offset: 0x20
		public ISession session; //Field offset: 0x28
		public string token; //Field offset: 0x30
		public Nullable<Boolean> import; //Field offset: 0x38
		public CancellationToken canceller; //Field offset: 0x40
		public RetryConfiguration retryConfiguration; //Field offset: 0x48
		private <>c__DisplayClass77_0 <>8__1; //Field offset: 0x50
		private TaskAwaiter<ISession> <>u__1; //Field offset: 0x58
		private TaskAwaiter <>u__2; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LinkGoogleAsync>d__79 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Client <>4__this; //Field offset: 0x20
		public ISession session; //Field offset: 0x28
		public string token; //Field offset: 0x30
		public CancellationToken canceller; //Field offset: 0x38
		public RetryConfiguration retryConfiguration; //Field offset: 0x40
		private <>c__DisplayClass79_0 <>8__1; //Field offset: 0x48
		private TaskAwaiter<ISession> <>u__1; //Field offset: 0x50
		private TaskAwaiter <>u__2; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ListChannelMessagesAsync>d__82 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IApiChannelMessageList> <>t__builder; //Field offset: 0x8
		public Client <>4__this; //Field offset: 0x20
		public ISession session; //Field offset: 0x28
		public string channelId; //Field offset: 0x30
		public int limit; //Field offset: 0x38
		public bool forward; //Field offset: 0x3C
		public string cursor; //Field offset: 0x40
		public CancellationToken canceller; //Field offset: 0x48
		public RetryConfiguration retryConfiguration; //Field offset: 0x50
		private <>c__DisplayClass82_0 <>8__1; //Field offset: 0x58
		private TaskAwaiter<ISession> <>u__1; //Field offset: 0x60
		private TaskAwaiter<IApiChannelMessageList> <>u__2; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ListNotificationsAsync>d__89 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IApiNotificationList> <>t__builder; //Field offset: 0x8
		public Client <>4__this; //Field offset: 0x20
		public ISession session; //Field offset: 0x28
		public int limit; //Field offset: 0x30
		public string cacheableCursor; //Field offset: 0x38
		public CancellationToken canceller; //Field offset: 0x40
		public RetryConfiguration retryConfiguration; //Field offset: 0x48
		private <>c__DisplayClass89_0 <>8__1; //Field offset: 0x50
		private TaskAwaiter<ISession> <>u__1; //Field offset: 0x58
		private TaskAwaiter<IApiNotificationList> <>u__2; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ListSubscriptionsAsync>d__92 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IApiSubscriptionList> <>t__builder; //Field offset: 0x8
		public Client <>4__this; //Field offset: 0x20
		public ISession session; //Field offset: 0x28
		public string cursor; //Field offset: 0x30
		public int limit; //Field offset: 0x38
		public CancellationToken canceller; //Field offset: 0x40
		public RetryConfiguration retryConfiguration; //Field offset: 0x48
		private <>c__DisplayClass92_0 <>8__1; //Field offset: 0x50
		private TaskAwaiter<ISession> <>u__1; //Field offset: 0x58
		private TaskAwaiter<IApiSubscriptionList> <>u__2; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ReadStorageObjectsAsync>d__100 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IApiStorageObjects> <>t__builder; //Field offset: 0x8
		public Client <>4__this; //Field offset: 0x20
		public ISession session; //Field offset: 0x28
		public CancellationToken canceller; //Field offset: 0x30
		public RetryConfiguration retryConfiguration; //Field offset: 0x38
		private <>c__DisplayClass100_0 <>8__1; //Field offset: 0x40
		public IApiReadStorageObjectId[] ids; //Field offset: 0x48
		private TaskAwaiter<ISession> <>u__1; //Field offset: 0x50
		private TaskAwaiter<IApiStorageObjects> <>u__2; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RpcAsync>d__101 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IApiRpc> <>t__builder; //Field offset: 0x8
		public Client <>4__this; //Field offset: 0x20
		public ISession session; //Field offset: 0x28
		public string id; //Field offset: 0x30
		public string payload; //Field offset: 0x38
		public CancellationToken canceller; //Field offset: 0x40
		public RetryConfiguration retryConfiguration; //Field offset: 0x48
		private <>c__DisplayClass101_0 <>8__1; //Field offset: 0x50
		private TaskAwaiter<ISession> <>u__1; //Field offset: 0x58
		private TaskAwaiter<IApiRpc> <>u__2; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SessionRefreshAsync>d__107 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<ISession> <>t__builder; //Field offset: 0x8
		public Client <>4__this; //Field offset: 0x20
		public ISession session; //Field offset: 0x28
		public Dictionary<String, String> vars; //Field offset: 0x30
		public CancellationToken canceller; //Field offset: 0x38
		public RetryConfiguration retryConfiguration; //Field offset: 0x40
		private <>c__DisplayClass107_0 <>8__1; //Field offset: 0x48
		private TaskAwaiter<IApiSession> <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UnlinkAppleAsync>d__109 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Client <>4__this; //Field offset: 0x20
		public ISession session; //Field offset: 0x28
		public string token; //Field offset: 0x30
		public CancellationToken canceller; //Field offset: 0x38
		public RetryConfiguration retryConfiguration; //Field offset: 0x40
		private <>c__DisplayClass109_0 <>8__1; //Field offset: 0x48
		private TaskAwaiter<ISession> <>u__1; //Field offset: 0x50
		private TaskAwaiter <>u__2; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UnlinkCustomAsync>d__110 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Client <>4__this; //Field offset: 0x20
		public ISession session; //Field offset: 0x28
		public string id; //Field offset: 0x30
		public CancellationToken canceller; //Field offset: 0x38
		public RetryConfiguration retryConfiguration; //Field offset: 0x40
		private <>c__DisplayClass110_0 <>8__1; //Field offset: 0x48
		private TaskAwaiter<ISession> <>u__1; //Field offset: 0x50
		private TaskAwaiter <>u__2; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UnlinkDeviceAsync>d__111 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Client <>4__this; //Field offset: 0x20
		public ISession session; //Field offset: 0x28
		public string id; //Field offset: 0x30
		public CancellationToken canceller; //Field offset: 0x38
		public RetryConfiguration retryConfiguration; //Field offset: 0x40
		private <>c__DisplayClass111_0 <>8__1; //Field offset: 0x48
		private TaskAwaiter<ISession> <>u__1; //Field offset: 0x50
		private TaskAwaiter <>u__2; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UnlinkFacebookAsync>d__113 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Client <>4__this; //Field offset: 0x20
		public ISession session; //Field offset: 0x28
		public string token; //Field offset: 0x30
		public CancellationToken canceller; //Field offset: 0x38
		public RetryConfiguration retryConfiguration; //Field offset: 0x40
		private <>c__DisplayClass113_0 <>8__1; //Field offset: 0x48
		private TaskAwaiter<ISession> <>u__1; //Field offset: 0x50
		private TaskAwaiter <>u__2; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UnlinkGoogleAsync>d__115 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Client <>4__this; //Field offset: 0x20
		public ISession session; //Field offset: 0x28
		public string token; //Field offset: 0x30
		public CancellationToken canceller; //Field offset: 0x38
		public RetryConfiguration retryConfiguration; //Field offset: 0x40
		private <>c__DisplayClass115_0 <>8__1; //Field offset: 0x48
		private TaskAwaiter<ISession> <>u__1; //Field offset: 0x50
		private TaskAwaiter <>u__2; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UpdateAccountAsync>d__117 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Client <>4__this; //Field offset: 0x20
		public ISession session; //Field offset: 0x28
		public string avatarUrl; //Field offset: 0x30
		public string displayName; //Field offset: 0x38
		public string langTag; //Field offset: 0x40
		public string location; //Field offset: 0x48
		public string timezone; //Field offset: 0x50
		public string username; //Field offset: 0x58
		public CancellationToken canceller; //Field offset: 0x60
		public RetryConfiguration retryConfiguration; //Field offset: 0x68
		private <>c__DisplayClass117_0 <>8__1; //Field offset: 0x70
		private TaskAwaiter<ISession> <>u__1; //Field offset: 0x78
		private TaskAwaiter <>u__2; //Field offset: 0x80

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WriteStorageObjectsAsync>d__126 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IApiStorageObjectAcks> <>t__builder; //Field offset: 0x8
		public Client <>4__this; //Field offset: 0x20
		public ISession session; //Field offset: 0x28
		public CancellationToken canceller; //Field offset: 0x30
		public RetryConfiguration retryConfiguration; //Field offset: 0x38
		private <>c__DisplayClass126_0 <>8__1; //Field offset: 0x40
		public IApiWriteStorageObject[] objects; //Field offset: 0x48
		private TaskAwaiter<ISession> <>u__1; //Field offset: 0x50
		private TaskAwaiter<IApiStorageObjectAcks> <>u__2; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	public static TimeSpan DefaultExpiredTimeSpan; //Field offset: 0x0
	[CompilerGenerated]
	private readonly bool <AutoRefreshSession>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private RetryConfiguration <GlobalRetryConfiguration>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <Host>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <Port>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly string <Scheme>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly string <ServerKey>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Action<ISession> ReceivedSessionUpdated; //Field offset: 0x40
	private readonly ApiClient _apiClient; //Field offset: 0x48
	private ILogger _logger; //Field offset: 0x50
	private readonly RetryInvoker _retryInvoker; //Field offset: 0x58

	public override bool AutoRefreshSession
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override RetryConfiguration GlobalRetryConfiguration
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override string Host
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override ILogger Logger
	{
		 get { } //Length: 8
		 set { } //Length: 196
	}

	public override int Port
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override string Scheme
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override string ServerKey
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int Timeout
	{
		 get { } //Length: 28
		 set { } //Length: 28
	}

	private static Client() { }

	public Client(string scheme, string host, int port, string serverKey, IHttpAdapter adapter, bool autoRefreshSession = true) { }

	[AsyncStateMachine(typeof(<AuthenticateAppleAsync>d__44))]
	public override Task<ISession> AuthenticateAppleAsync(string token, string username = null, bool create = true, Dictionary<String, String> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<AuthenticateCustomAsync>d__45))]
	public override Task<ISession> AuthenticateCustomAsync(string id, string username = null, bool create = true, Dictionary<String, String> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<AuthenticateDeviceAsync>d__46))]
	public override Task<ISession> AuthenticateDeviceAsync(string id, string username = null, bool create = true, Dictionary<String, String> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<AuthenticateFacebookAsync>d__48))]
	public override Task<ISession> AuthenticateFacebookAsync(string token, string username = null, bool create = true, bool import = true, Dictionary<String, String> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<AuthenticateGoogleAsync>d__50))]
	public override Task<ISession> AuthenticateGoogleAsync(string token, string username = null, bool create = true, Dictionary<String, String> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<DeleteNotificationsAsync>d__59))]
	public override Task DeleteNotificationsAsync(ISession session, IEnumerable<String> ids, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[CompilerGenerated]
	public override bool get_AutoRefreshSession() { }

	[CompilerGenerated]
	public override RetryConfiguration get_GlobalRetryConfiguration() { }

	[CompilerGenerated]
	public override string get_Host() { }

	public override ILogger get_Logger() { }

	[CompilerGenerated]
	public override int get_Port() { }

	[CompilerGenerated]
	public override string get_Scheme() { }

	[CompilerGenerated]
	public override string get_ServerKey() { }

	public override int get_Timeout() { }

	[AsyncStateMachine(typeof(<GetAccountAsync>d__64))]
	public override Task<IApiAccount> GetAccountAsync(ISession session, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<LinkAppleAsync>d__73))]
	public override Task LinkAppleAsync(ISession session, string token, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<LinkCustomAsync>d__74))]
	public override Task LinkCustomAsync(ISession session, string id, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<LinkDeviceAsync>d__75))]
	public override Task LinkDeviceAsync(ISession session, string id, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<LinkFacebookAsync>d__77))]
	public override Task LinkFacebookAsync(ISession session, string token, Nullable<Boolean> import = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<LinkGoogleAsync>d__79))]
	public override Task LinkGoogleAsync(ISession session, string token, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<ListChannelMessagesAsync>d__82))]
	public override Task<IApiChannelMessageList> ListChannelMessagesAsync(ISession session, string channelId, int limit = 1, bool forward = true, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<ListNotificationsAsync>d__89))]
	public override Task<IApiNotificationList> ListNotificationsAsync(ISession session, int limit = 1, string cacheableCursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<ListSubscriptionsAsync>d__92))]
	public override Task<IApiSubscriptionList> ListSubscriptionsAsync(ISession session, int limit, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<ReadStorageObjectsAsync>d__100))]
	public override Task<IApiStorageObjects> ReadStorageObjectsAsync(ISession session, IApiReadStorageObjectId[] ids = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<RpcAsync>d__101))]
	public override Task<IApiRpc> RpcAsync(ISession session, string id, string payload, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task SessionLogoutAsync(string authToken, string refreshToken, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task SessionLogoutAsync(ISession session, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<SessionRefreshAsync>d__107))]
	public override Task<ISession> SessionRefreshAsync(ISession session, Dictionary<String, String> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[CompilerGenerated]
	public override void set_GlobalRetryConfiguration(RetryConfiguration value) { }

	public override void set_Logger(ILogger value) { }

	public override void set_Timeout(int value) { }

	public virtual string ToString() { }

	[AsyncStateMachine(typeof(<UnlinkAppleAsync>d__109))]
	public override Task UnlinkAppleAsync(ISession session, string token, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<UnlinkCustomAsync>d__110))]
	public override Task UnlinkCustomAsync(ISession session, string id, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<UnlinkDeviceAsync>d__111))]
	public override Task UnlinkDeviceAsync(ISession session, string id, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<UnlinkFacebookAsync>d__113))]
	public override Task UnlinkFacebookAsync(ISession session, string token, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<UnlinkGoogleAsync>d__115))]
	public override Task UnlinkGoogleAsync(ISession session, string token, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<UpdateAccountAsync>d__117))]
	public override Task UpdateAccountAsync(ISession session, string username, string displayName = null, string avatarUrl = null, string langTag = null, string location = null, string timezone = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<WriteStorageObjectsAsync>d__126))]
	public override Task<IApiStorageObjectAcks> WriteStorageObjectsAsync(ISession session, IApiWriteStorageObject[] objects = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

}

