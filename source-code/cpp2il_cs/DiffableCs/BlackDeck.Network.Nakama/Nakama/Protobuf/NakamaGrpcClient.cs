namespace Nakama.Protobuf;

[Nullable(0)]
[NullableContext(1)]
internal class NakamaGrpcClient : IClient
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<StorageObjectId, DeleteStorageObjectId> <>9__63_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IApiReadStorageObjectId, ReadStorageObjectId> <>9__103_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IApiWriteStorageObject, WriteStorageObject> <>9__128_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal DeleteStorageObjectId <DeleteStorageObjectsAsync>b__63_0(StorageObjectId x) { }

		[NullableContext(0)]
		internal ReadStorageObjectId <ReadStorageObjectsAsync>b__103_0(IApiReadStorageObjectId x) { }

		[NullableContext(0)]
		internal WriteStorageObject <WriteStorageObjectsAsync>b__128_0(IApiWriteStorageObject x) { }

	}

	[CompilerGenerated]
	private struct <AddFriendsAsync>d__45 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <AuthenticateAppleAsync>d__47 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<ISession> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string token; //Field offset: 0x20
		[Nullable(0)]
		public string username; //Field offset: 0x28
		public bool create; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Dictionary<String, String> vars; //Field offset: 0x38
		[Nullable(0)]
		public NakamaGrpcClient <>4__this; //Field offset: 0x40
		public CancellationToken canceller; //Field offset: 0x48
		[Nullable(0)]
		private AuthenticateAppleRequest <request>5__2; //Field offset: 0x50
		private DateTime <startTime>5__3; //Field offset: 0x58
		private StatusCode <statusCode>5__4; //Field offset: 0x60
		[Nullable(0)]
		private TaskAwaiter<Session> <>u__1; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <AuthenticateCustomAsync>d__48 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<ISession> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string id; //Field offset: 0x20
		[Nullable(0)]
		public string username; //Field offset: 0x28
		public bool create; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Dictionary<String, String> vars; //Field offset: 0x38
		[Nullable(0)]
		public NakamaGrpcClient <>4__this; //Field offset: 0x40
		public CancellationToken canceller; //Field offset: 0x48
		[Nullable(0)]
		private AuthenticateCustomRequest <request>5__2; //Field offset: 0x50
		private DateTime <startTime>5__3; //Field offset: 0x58
		private StatusCode <statusCode>5__4; //Field offset: 0x60
		[Nullable(0)]
		private TaskAwaiter<Session> <>u__1; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <AuthenticateDeviceAsync>d__49 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<ISession> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string id; //Field offset: 0x20
		[Nullable(0)]
		public string username; //Field offset: 0x28
		public bool create; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Dictionary<String, String> vars; //Field offset: 0x38
		[Nullable(0)]
		public NakamaGrpcClient <>4__this; //Field offset: 0x40
		public CancellationToken canceller; //Field offset: 0x48
		[Nullable(0)]
		private AuthenticateDeviceRequest <request>5__2; //Field offset: 0x50
		private DateTime <startTime>5__3; //Field offset: 0x58
		private StatusCode <statusCode>5__4; //Field offset: 0x60
		[Nullable(0)]
		private TaskAwaiter<Session> <>u__1; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <AuthenticateEmailAsync>d__50 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<ISession> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string email; //Field offset: 0x20
		[Nullable(0)]
		public string password; //Field offset: 0x28
		[Nullable(0)]
		public string username; //Field offset: 0x30
		public bool create; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Dictionary<String, String> vars; //Field offset: 0x40
		[Nullable(0)]
		public NakamaGrpcClient <>4__this; //Field offset: 0x48
		public CancellationToken canceller; //Field offset: 0x50
		[Nullable(0)]
		private AuthenticateEmailRequest <request>5__2; //Field offset: 0x58
		private DateTime <startTime>5__3; //Field offset: 0x60
		private StatusCode <statusCode>5__4; //Field offset: 0x68
		[Nullable(0)]
		private TaskAwaiter<Session> <>u__1; //Field offset: 0x70

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <AuthenticateFacebookAsync>d__51 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<ISession> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string token; //Field offset: 0x20
		[Nullable(0)]
		public string username; //Field offset: 0x28
		public bool create; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Dictionary<String, String> vars; //Field offset: 0x38
		[Nullable(0)]
		public NakamaGrpcClient <>4__this; //Field offset: 0x40
		public CancellationToken canceller; //Field offset: 0x48
		[Nullable(0)]
		private AuthenticateFacebookRequest <request>5__2; //Field offset: 0x50
		private DateTime <startTime>5__3; //Field offset: 0x58
		private StatusCode <statusCode>5__4; //Field offset: 0x60
		[Nullable(0)]
		private TaskAwaiter<Session> <>u__1; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <AuthenticateGameCenterAsync>d__52 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<ISession> <>t__builder; //Field offset: 0x8

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <AuthenticateGoogleAsync>d__53 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<ISession> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string token; //Field offset: 0x20
		[Nullable(0)]
		public string username; //Field offset: 0x28
		public bool create; //Field offset: 0x30
		[Nullable(0)]
		public NakamaGrpcClient <>4__this; //Field offset: 0x38
		public CancellationToken canceller; //Field offset: 0x40
		[Nullable(0)]
		private AuthenticateGoogleRequest <request>5__2; //Field offset: 0x48
		private DateTime <startTime>5__3; //Field offset: 0x50
		private StatusCode <statusCode>5__4; //Field offset: 0x58
		[Nullable(0)]
		private TaskAwaiter<Session> <>u__1; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <DeleteNotificationsAsync>d__62 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IEnumerable<String> ids; //Field offset: 0x20
		[Nullable(0)]
		public NakamaGrpcClient <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public ISession session; //Field offset: 0x30
		[Nullable(0)]
		public RetryConfiguration retryConfiguration; //Field offset: 0x38
		public CancellationToken canceller; //Field offset: 0x40
		[Nullable(0)]
		private DeleteNotificationsRequest <request>5__2; //Field offset: 0x48
		private DateTime <startTime>5__3; //Field offset: 0x50
		private StatusCode <statusCode>5__4; //Field offset: 0x58
		[Nullable(0)]
		private Awaiter<CallOptions> <>u__1; //Field offset: 0x60
		[Nullable(0)]
		private TaskAwaiter<Empty> <>u__2; //Field offset: 0xB0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <DeleteStorageObjectsAsync>d__63 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public StorageObjectId[] ids; //Field offset: 0x20
		[Nullable(0)]
		public NakamaGrpcClient <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public ISession session; //Field offset: 0x30
		[Nullable(0)]
		public RetryConfiguration retryConfiguration; //Field offset: 0x38
		public CancellationToken canceller; //Field offset: 0x40
		[Nullable(0)]
		private DeleteStorageObjectsRequest <request>5__2; //Field offset: 0x48
		private DateTime <startTime>5__3; //Field offset: 0x50
		private StatusCode <statusCode>5__4; //Field offset: 0x58
		[Nullable(0)]
		private Awaiter<CallOptions> <>u__1; //Field offset: 0x60
		[Nullable(0)]
		private TaskAwaiter<Empty> <>u__2; //Field offset: 0xB0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetAccountAsync>d__67 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<IApiAccount> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public NakamaGrpcClient <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public ISession session; //Field offset: 0x28
		[Nullable(0)]
		public RetryConfiguration retryConfiguration; //Field offset: 0x30
		public CancellationToken canceller; //Field offset: 0x38
		[Nullable(0)]
		private Empty <request>5__2; //Field offset: 0x40
		[Nullable(0)]
		private Awaiter<CallOptions> <>u__1; //Field offset: 0x48
		[Nullable(0)]
		private TaskAwaiter<Account> <>u__2; //Field offset: 0x98

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetRequestCallOptions>d__132 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<CallOptions> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public NakamaGrpcClient <>4__this; //Field offset: 0x58
		[Nullable(0)]
		public ISession session; //Field offset: 0x60
		[Nullable(0)]
		public RetryConfiguration retryConfiguration; //Field offset: 0x68
		public CancellationToken canceller; //Field offset: 0x70
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<Metadata> <>u__1; //Field offset: 0x78

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetRequestMetadata>d__131 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Metadata> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public NakamaGrpcClient <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public ISession session; //Field offset: 0x28
		[Nullable(0)]
		public RetryConfiguration retryConfiguration; //Field offset: 0x30
		public CancellationToken canceller; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<ISession> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LinkAppleAsync>d__76 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string token; //Field offset: 0x20
		[Nullable(0)]
		public NakamaGrpcClient <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public ISession session; //Field offset: 0x30
		[Nullable(0)]
		public RetryConfiguration retryConfiguration; //Field offset: 0x38
		public CancellationToken canceller; //Field offset: 0x40
		[Nullable(0)]
		private AccountApple <request>5__2; //Field offset: 0x48
		private DateTime <startTime>5__3; //Field offset: 0x50
		private StatusCode <statusCode>5__4; //Field offset: 0x58
		[Nullable(0)]
		private Awaiter<CallOptions> <>u__1; //Field offset: 0x60
		[Nullable(0)]
		private TaskAwaiter<Empty> <>u__2; //Field offset: 0xB0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LinkCustomAsync>d__77 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string id; //Field offset: 0x20
		[Nullable(0)]
		public NakamaGrpcClient <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public ISession session; //Field offset: 0x30
		[Nullable(0)]
		public RetryConfiguration retryConfiguration; //Field offset: 0x38
		public CancellationToken canceller; //Field offset: 0x40
		[Nullable(0)]
		private AccountCustom <request>5__2; //Field offset: 0x48
		private DateTime <startTime>5__3; //Field offset: 0x50
		private StatusCode <statusCode>5__4; //Field offset: 0x58
		[Nullable(0)]
		private Awaiter<CallOptions> <>u__1; //Field offset: 0x60
		[Nullable(0)]
		private TaskAwaiter<Empty> <>u__2; //Field offset: 0xB0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LinkDeviceAsync>d__78 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string id; //Field offset: 0x20
		[Nullable(0)]
		public NakamaGrpcClient <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public ISession session; //Field offset: 0x30
		[Nullable(0)]
		public RetryConfiguration retryConfiguration; //Field offset: 0x38
		public CancellationToken canceller; //Field offset: 0x40
		[Nullable(0)]
		private AccountDevice <request>5__2; //Field offset: 0x48
		private DateTime <startTime>5__3; //Field offset: 0x50
		private StatusCode <statusCode>5__4; //Field offset: 0x58
		[Nullable(0)]
		private Awaiter<CallOptions> <>u__1; //Field offset: 0x60
		[Nullable(0)]
		private TaskAwaiter<Empty> <>u__2; //Field offset: 0xB0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LinkFacebookAsync>d__80 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string token; //Field offset: 0x20
		public Nullable<Boolean> import; //Field offset: 0x28
		[Nullable(0)]
		public NakamaGrpcClient <>4__this; //Field offset: 0x30
		[Nullable(0)]
		public ISession session; //Field offset: 0x38
		[Nullable(0)]
		public RetryConfiguration retryConfiguration; //Field offset: 0x40
		public CancellationToken canceller; //Field offset: 0x48
		[Nullable(0)]
		private LinkFacebookRequest <request>5__2; //Field offset: 0x50
		private DateTime <startTime>5__3; //Field offset: 0x58
		private StatusCode <statusCode>5__4; //Field offset: 0x60
		[Nullable(0)]
		private Awaiter<CallOptions> <>u__1; //Field offset: 0x68
		[Nullable(0)]
		private TaskAwaiter<Empty> <>u__2; //Field offset: 0xB8

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LinkGoogleAsync>d__82 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string token; //Field offset: 0x20
		[Nullable(0)]
		public NakamaGrpcClient <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public ISession session; //Field offset: 0x30
		[Nullable(0)]
		public RetryConfiguration retryConfiguration; //Field offset: 0x38
		public CancellationToken canceller; //Field offset: 0x40
		[Nullable(0)]
		private AccountGoogle <request>5__2; //Field offset: 0x48
		private DateTime <startTime>5__3; //Field offset: 0x50
		private StatusCode <statusCode>5__4; //Field offset: 0x58
		[Nullable(0)]
		private Awaiter<CallOptions> <>u__1; //Field offset: 0x60
		[Nullable(0)]
		private TaskAwaiter<Empty> <>u__2; //Field offset: 0xB0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ListChannelMessagesAsync>d__85 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<IApiChannelMessageList> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string channelId; //Field offset: 0x20
		public int limit; //Field offset: 0x28
		public bool forward; //Field offset: 0x2C
		[Nullable(0)]
		public string cursor; //Field offset: 0x30
		[Nullable(0)]
		public NakamaGrpcClient <>4__this; //Field offset: 0x38
		[Nullable(0)]
		public ISession session; //Field offset: 0x40
		[Nullable(0)]
		public RetryConfiguration retryConfiguration; //Field offset: 0x48
		public CancellationToken canceller; //Field offset: 0x50
		[Nullable(0)]
		private ListChannelMessagesRequest <request>5__2; //Field offset: 0x58
		private DateTime <startTime>5__3; //Field offset: 0x60
		private StatusCode <statusCode>5__4; //Field offset: 0x68
		[Nullable(0)]
		private Awaiter<CallOptions> <>u__1; //Field offset: 0x70
		[Nullable(0)]
		private TaskAwaiter<ChannelMessageList> <>u__2; //Field offset: 0xC0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ListNotificationsAsync>d__92 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<IApiNotificationList> <>t__builder; //Field offset: 0x8
		public int limit; //Field offset: 0x20
		[Nullable(0)]
		public string cacheableCursor; //Field offset: 0x28
		[Nullable(0)]
		public NakamaGrpcClient <>4__this; //Field offset: 0x30
		[Nullable(0)]
		public ISession session; //Field offset: 0x38
		[Nullable(0)]
		public RetryConfiguration retryConfiguration; //Field offset: 0x40
		public CancellationToken canceller; //Field offset: 0x48
		[Nullable(0)]
		private ListNotificationsRequest <request>5__2; //Field offset: 0x50
		private DateTime <startTime>5__3; //Field offset: 0x58
		private StatusCode <statusCode>5__4; //Field offset: 0x60
		[Nullable(0)]
		private Awaiter<CallOptions> <>u__1; //Field offset: 0x68
		[Nullable(0)]
		private TaskAwaiter<NotificationList> <>u__2; //Field offset: 0xB8

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ListSubscriptionsAsync>d__95 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<IApiSubscriptionList> <>t__builder; //Field offset: 0x8
		public int limit; //Field offset: 0x20
		[Nullable(0)]
		public string cursor; //Field offset: 0x28
		[Nullable(0)]
		public NakamaGrpcClient <>4__this; //Field offset: 0x30
		[Nullable(0)]
		public ISession session; //Field offset: 0x38
		[Nullable(0)]
		public RetryConfiguration retryConfiguration; //Field offset: 0x40
		public CancellationToken canceller; //Field offset: 0x48
		[Nullable(0)]
		private ListSubscriptionsRequest <request>5__2; //Field offset: 0x50
		private DateTime <startTime>5__3; //Field offset: 0x58
		private StatusCode <statusCode>5__4; //Field offset: 0x60
		[Nullable(0)]
		private Awaiter<CallOptions> <>u__1; //Field offset: 0x68
		[Nullable(0)]
		private TaskAwaiter<SubscriptionList> <>u__2; //Field offset: 0xB8

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ReadStorageObjectsAsync>d__103 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<IApiStorageObjects> <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IApiReadStorageObjectId[] ids; //Field offset: 0x20
		[Nullable(0)]
		public NakamaGrpcClient <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public ISession session; //Field offset: 0x30
		[Nullable(0)]
		public RetryConfiguration retryConfiguration; //Field offset: 0x38
		public CancellationToken canceller; //Field offset: 0x40
		[Nullable(0)]
		private ReadStorageObjectsRequest <request>5__2; //Field offset: 0x48
		private DateTime <startTime>5__3; //Field offset: 0x50
		private StatusCode <statusCode>5__4; //Field offset: 0x58
		[Nullable(0)]
		private Awaiter<CallOptions> <>u__1; //Field offset: 0x60
		[Nullable(0)]
		private TaskAwaiter<StorageObjects> <>u__2; //Field offset: 0xB0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RpcAsync>d__104 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<IApiRpc> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string id; //Field offset: 0x20
		[Nullable(0)]
		public string payload; //Field offset: 0x28
		[Nullable(0)]
		public NakamaGrpcClient <>4__this; //Field offset: 0x30
		[Nullable(0)]
		public ISession session; //Field offset: 0x38
		[Nullable(0)]
		public RetryConfiguration retryConfiguration; //Field offset: 0x40
		public CancellationToken canceller; //Field offset: 0x48
		[Nullable(0)]
		private Rpc <request>5__2; //Field offset: 0x50
		private DateTime <startTime>5__3; //Field offset: 0x58
		private StatusCode <statusCode>5__4; //Field offset: 0x60
		[Nullable(0)]
		private Awaiter<CallOptions> <>u__1; //Field offset: 0x68
		[Nullable(0)]
		private TaskAwaiter<Rpc> <>u__2; //Field offset: 0xB8

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SessionLogoutAsync>d__108 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ISession session; //Field offset: 0x20
		[Nullable(0)]
		public NakamaGrpcClient <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public RetryConfiguration retryConfiguration; //Field offset: 0x30
		public CancellationToken canceller; //Field offset: 0x38
		[Nullable(0)]
		private SessionLogoutRequest <request>5__2; //Field offset: 0x40
		private DateTime <startTime>5__3; //Field offset: 0x48
		private StatusCode <statusCode>5__4; //Field offset: 0x50
		[Nullable(0)]
		private Awaiter<CallOptions> <>u__1; //Field offset: 0x58
		[Nullable(0)]
		private TaskAwaiter<Empty> <>u__2; //Field offset: 0xA8

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SessionRefreshAsync>d__110 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<ISession> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ISession session; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Dictionary<String, String> vars; //Field offset: 0x28
		[Nullable(0)]
		public NakamaGrpcClient <>4__this; //Field offset: 0x30
		public CancellationToken canceller; //Field offset: 0x38
		[Nullable(0)]
		private TaskAwaiter<Session> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UnlinkAppleAsync>d__111 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string token; //Field offset: 0x20
		[Nullable(0)]
		public NakamaGrpcClient <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public ISession session; //Field offset: 0x30
		[Nullable(0)]
		public RetryConfiguration retryConfiguration; //Field offset: 0x38
		public CancellationToken canceller; //Field offset: 0x40
		[Nullable(0)]
		private AccountApple <request>5__2; //Field offset: 0x48
		private DateTime <startTime>5__3; //Field offset: 0x50
		private StatusCode <statusCode>5__4; //Field offset: 0x58
		[Nullable(0)]
		private Awaiter<CallOptions> <>u__1; //Field offset: 0x60
		[Nullable(0)]
		private TaskAwaiter<Empty> <>u__2; //Field offset: 0xB0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UnlinkCustomAsync>d__112 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string id; //Field offset: 0x20
		[Nullable(0)]
		public NakamaGrpcClient <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public ISession session; //Field offset: 0x30
		[Nullable(0)]
		public RetryConfiguration retryConfiguration; //Field offset: 0x38
		public CancellationToken canceller; //Field offset: 0x40
		[Nullable(0)]
		private AccountCustom <request>5__2; //Field offset: 0x48
		private DateTime <startTime>5__3; //Field offset: 0x50
		private StatusCode <statusCode>5__4; //Field offset: 0x58
		[Nullable(0)]
		private Awaiter<CallOptions> <>u__1; //Field offset: 0x60
		[Nullable(0)]
		private TaskAwaiter<Empty> <>u__2; //Field offset: 0xB0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UnlinkDeviceAsync>d__113 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string id; //Field offset: 0x20
		[Nullable(0)]
		public NakamaGrpcClient <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public ISession session; //Field offset: 0x30
		[Nullable(0)]
		public RetryConfiguration retryConfiguration; //Field offset: 0x38
		public CancellationToken canceller; //Field offset: 0x40
		[Nullable(0)]
		private AccountDevice <request>5__2; //Field offset: 0x48
		private DateTime <startTime>5__3; //Field offset: 0x50
		private StatusCode <statusCode>5__4; //Field offset: 0x58
		[Nullable(0)]
		private Awaiter<CallOptions> <>u__1; //Field offset: 0x60
		[Nullable(0)]
		private TaskAwaiter<Empty> <>u__2; //Field offset: 0xB0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UnlinkEmailAsync>d__114 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string email; //Field offset: 0x20
		[Nullable(0)]
		public string password; //Field offset: 0x28
		[Nullable(0)]
		public NakamaGrpcClient <>4__this; //Field offset: 0x30
		[Nullable(0)]
		public ISession session; //Field offset: 0x38
		[Nullable(0)]
		public RetryConfiguration retryConfiguration; //Field offset: 0x40
		public CancellationToken canceller; //Field offset: 0x48
		[Nullable(0)]
		private AccountEmail <request>5__2; //Field offset: 0x50
		private DateTime <startTime>5__3; //Field offset: 0x58
		private StatusCode <statusCode>5__4; //Field offset: 0x60
		[Nullable(0)]
		private Awaiter<CallOptions> <>u__1; //Field offset: 0x68
		[Nullable(0)]
		private TaskAwaiter<Empty> <>u__2; //Field offset: 0xB8

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UnlinkFacebookAsync>d__115 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string token; //Field offset: 0x20
		[Nullable(0)]
		public NakamaGrpcClient <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public ISession session; //Field offset: 0x30
		[Nullable(0)]
		public RetryConfiguration retryConfiguration; //Field offset: 0x38
		public CancellationToken canceller; //Field offset: 0x40
		[Nullable(0)]
		private AccountFacebook <request>5__2; //Field offset: 0x48
		private DateTime <startTime>5__3; //Field offset: 0x50
		private StatusCode <statusCode>5__4; //Field offset: 0x58
		[Nullable(0)]
		private Awaiter<CallOptions> <>u__1; //Field offset: 0x60
		[Nullable(0)]
		private TaskAwaiter<Empty> <>u__2; //Field offset: 0xB0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UnlinkGoogleAsync>d__117 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string token; //Field offset: 0x20
		[Nullable(0)]
		public NakamaGrpcClient <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public ISession session; //Field offset: 0x30
		[Nullable(0)]
		public RetryConfiguration retryConfiguration; //Field offset: 0x38
		public CancellationToken canceller; //Field offset: 0x40
		[Nullable(0)]
		private AccountGoogle <request>5__2; //Field offset: 0x48
		private DateTime <startTime>5__3; //Field offset: 0x50
		private StatusCode <statusCode>5__4; //Field offset: 0x58
		[Nullable(0)]
		private Awaiter<CallOptions> <>u__1; //Field offset: 0x60
		[Nullable(0)]
		private TaskAwaiter<Empty> <>u__2; //Field offset: 0xB0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UpdateAccountAsync>d__119 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string username; //Field offset: 0x20
		[Nullable(0)]
		public string displayName; //Field offset: 0x28
		[Nullable(0)]
		public string avatarUrl; //Field offset: 0x30
		[Nullable(0)]
		public string langTag; //Field offset: 0x38
		[Nullable(0)]
		public string location; //Field offset: 0x40
		[Nullable(0)]
		public string timezone; //Field offset: 0x48
		[Nullable(0)]
		public NakamaGrpcClient <>4__this; //Field offset: 0x50
		[Nullable(0)]
		public ISession session; //Field offset: 0x58
		[Nullable(0)]
		public RetryConfiguration retryConfiguration; //Field offset: 0x60
		public CancellationToken canceller; //Field offset: 0x68
		[Nullable(0)]
		private UpdateAccountRequest <request>5__2; //Field offset: 0x70
		private DateTime <startTime>5__3; //Field offset: 0x78
		private StatusCode <statusCode>5__4; //Field offset: 0x80
		[Nullable(0)]
		private Awaiter<CallOptions> <>u__1; //Field offset: 0x88
		[Nullable(0)]
		private TaskAwaiter<Empty> <>u__2; //Field offset: 0xD8

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WriteStorageObjectsAsync>d__128 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<IApiStorageObjectAcks> <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IApiWriteStorageObject[] objects; //Field offset: 0x20
		[Nullable(0)]
		public NakamaGrpcClient <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public ISession session; //Field offset: 0x30
		[Nullable(0)]
		public RetryConfiguration retryConfiguration; //Field offset: 0x38
		public CancellationToken canceller; //Field offset: 0x40
		[Nullable(0)]
		private WriteStorageObjectsRequest <request>5__2; //Field offset: 0x48
		private DateTime <startTime>5__3; //Field offset: 0x50
		private StatusCode <statusCode>5__4; //Field offset: 0x58
		[Nullable(0)]
		private Awaiter<CallOptions> <>u__1; //Field offset: 0x60
		[Nullable(0)]
		private TaskAwaiter<StorageObjectAcks> <>u__2; //Field offset: 0xB0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string SCHEME = "grpc"; //Field offset: 0x0
	private readonly NakamaClient _client; //Field offset: 0x10
	private readonly NakamaClient _clientWithRetryPolicy; //Field offset: 0x18
	[CompilerGenerated]
	private readonly bool <AutoRefreshSession>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private RetryConfiguration <GlobalRetryConfiguration>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly string <Host>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly int <Port>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly string <Scheme>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly string <ServerKey>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private int <Timeout>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private ILogger <Logger>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[Nullable(2)]
	private readonly LoadBalancerSession <LoadBalancerSession>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[Nullable(2)]
	private INetworkTimeTracker <TimeTracker>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Action<ISession> ReceivedSessionUpdated; //Field offset: 0x70
	[CompilerGenerated]
	private readonly string <LoginToken>k__BackingField; //Field offset: 0x78
	private IReadOnlyList<String> _excludedRetryRpcRequests; //Field offset: 0x80

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public override event Action<ISession> ReceivedSessionUpdated
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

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

	[Nullable(2)]
	public LoadBalancerSession LoadBalancerSession
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
	}

	public override ILogger Logger
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string LoginToken
	{
		[CompilerGenerated]
		 get { } //Length: 8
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
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Nullable(2)]
	public INetworkTimeTracker TimeTracker
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 8
	}

	public NakamaGrpcClient(SayKitNetworkConfig settings, LoadBalancerSession loadBalancerSession, string loginToken, bool autoRefreshSession = true) { }

	[CompilerGenerated]
	public override void add_ReceivedSessionUpdated(Action<ISession> value) { }

	[AsyncStateMachine(typeof(<AddFriendsAsync>d__45))]
	public override Task AddFriendsAsync(ISession session, IEnumerable<String> ids, IEnumerable<String> usernames = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task AddGroupUsersAsync(ISession session, string groupId, IEnumerable<String> ids, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<AuthenticateAppleAsync>d__47))]
	public override Task<ISession> AuthenticateAppleAsync(string token, string username = null, bool create = true, Dictionary<String, String> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<AuthenticateCustomAsync>d__48))]
	public override Task<ISession> AuthenticateCustomAsync(string id, string username = null, bool create = true, Dictionary<String, String> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<AuthenticateDeviceAsync>d__49))]
	public override Task<ISession> AuthenticateDeviceAsync(string id, string username = null, bool create = true, Dictionary<String, String> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<AuthenticateEmailAsync>d__50))]
	public override Task<ISession> AuthenticateEmailAsync(string email, string password, string username = null, bool create = true, Dictionary<String, String> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<AuthenticateFacebookAsync>d__51))]
	public override Task<ISession> AuthenticateFacebookAsync(string token, string username = null, bool create = true, bool import = true, Dictionary<String, String> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<AuthenticateGameCenterAsync>d__52))]
	public override Task<ISession> AuthenticateGameCenterAsync(string bundleId, string playerId, string publicKeyUrl, string salt, string signature, string timestamp, string username = null, bool create = true, Dictionary<String, String> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<AuthenticateGoogleAsync>d__53))]
	public override Task<ISession> AuthenticateGoogleAsync(string token, string username = null, bool create = true, Dictionary<String, String> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task<ISession> AuthenticateSteamAsync(string token, string username = null, bool create = true, bool import = true, Dictionary<String, String> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task BanGroupUsersAsync(ISession session, string groupId, IEnumerable<String> ids, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task BlockFriendsAsync(ISession session, IEnumerable<String> ids, IEnumerable<String> usernames = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task<IApiGroup> CreateGroupAsync(ISession session, string name, string description = "", string avatarUrl = null, string langTag = null, bool open = true, int maxCount = 100, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task DeleteAccountAsync(ISession session, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task DeleteFriendsAsync(ISession session, IEnumerable<String> ids, IEnumerable<String> usernames = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task DeleteGroupAsync(ISession session, string groupId, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task DeleteLeaderboardRecordAsync(ISession session, string leaderboardId, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<DeleteNotificationsAsync>d__62))]
	public override Task DeleteNotificationsAsync(ISession session, IEnumerable<String> ids, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<DeleteStorageObjectsAsync>d__63))]
	public override Task DeleteStorageObjectsAsync(ISession session, StorageObjectId[] ids, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task DeleteTournamentRecordAsync(ISession session, string tournamentId, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task DemoteGroupUsersAsync(ISession session, string groupId, IEnumerable<String> userIds, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task EventAsync(ISession session, string name, Dictionary<String, String> properties, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[CompilerGenerated]
	public override bool get_AutoRefreshSession() { }

	[CompilerGenerated]
	public override RetryConfiguration get_GlobalRetryConfiguration() { }

	[CompilerGenerated]
	public override string get_Host() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public LoadBalancerSession get_LoadBalancerSession() { }

	[CompilerGenerated]
	public override ILogger get_Logger() { }

	[CompilerGenerated]
	public string get_LoginToken() { }

	[CompilerGenerated]
	public override int get_Port() { }

	[CompilerGenerated]
	public override string get_Scheme() { }

	[CompilerGenerated]
	public override string get_ServerKey() { }

	[CompilerGenerated]
	public override int get_Timeout() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public INetworkTimeTracker get_TimeTracker() { }

	[AsyncStateMachine(typeof(<GetAccountAsync>d__67))]
	public override Task<IApiAccount> GetAccountAsync(ISession session, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	private Metadata GetAuthMetadata() { }

	private long GetHttpStatusCode(StatusCode statusCode) { }

	[AsyncStateMachine(typeof(<GetRequestCallOptions>d__132))]
	private UniTask<CallOptions> GetRequestCallOptions(ISession session, RetryConfiguration retryConfiguration, CancellationToken canceller) { }

	[AsyncStateMachine(typeof(<GetRequestMetadata>d__131))]
	private UniTask<Metadata> GetRequestMetadata(ISession session, RetryConfiguration retryConfiguration, CancellationToken canceller) { }

	private string GetStatus(StatusCode statusCode) { }

	public override Task<IApiValidatedSubscription> GetSubscriptionAsync(ISession session, string productId, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task<IApiUsers> GetUsersAsync(ISession session, IEnumerable<String> ids, IEnumerable<String> usernames = null, IEnumerable<String> facebookIds = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task ImportFacebookFriendsAsync(ISession session, string token, Nullable<Boolean> reset = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task ImportSteamFriendsAsync(ISession session, string token, Nullable<Boolean> reset = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task JoinGroupAsync(ISession session, string groupId, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task JoinTournamentAsync(ISession session, string tournamentId, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task KickGroupUsersAsync(ISession session, string groupId, IEnumerable<String> ids, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task LeaveGroupAsync(ISession session, string groupId, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<LinkAppleAsync>d__76))]
	public override Task LinkAppleAsync(ISession session, string token, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<LinkCustomAsync>d__77))]
	public override Task LinkCustomAsync(ISession session, string id, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<LinkDeviceAsync>d__78))]
	public override Task LinkDeviceAsync(ISession session, string id, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task LinkEmailAsync(ISession session, string email, string password, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<LinkFacebookAsync>d__80))]
	public override Task LinkFacebookAsync(ISession session, string token, Nullable<Boolean> import, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task LinkGameCenterAsync(ISession session, string bundleId, string playerId, string publicKeyUrl, string salt, string signature, string timestamp, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<LinkGoogleAsync>d__82))]
	public override Task LinkGoogleAsync(ISession session, string token, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task LinkSteamAsync(ISession session, string token, bool import, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task<IApiChannelMessageList> ListChannelMessagesAsync(ISession session, IChannel channel, int limit = 1, bool forward = true, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<ListChannelMessagesAsync>d__85))]
	public override Task<IApiChannelMessageList> ListChannelMessagesAsync(ISession session, string channelId, int limit = 1, bool forward = true, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task<IApiFriendList> ListFriendsAsync(ISession session, Nullable<Int32> state = null, int limit = 1, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task<IApiGroupList> ListGroupsAsync(ISession session, string name = null, int limit = 1, string cursor = null, string langTag = null, Nullable<Int32> members = null, Nullable<Boolean> open = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task<IApiGroupUserList> ListGroupUsersAsync(ISession session, string groupId, Nullable<Int32> state = null, int limit = 1, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task<IApiLeaderboardRecordList> ListLeaderboardRecordsAroundOwnerAsync(ISession session, string leaderboardId, string ownerId, Nullable<Int64> expiry = null, int limit = 1, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task<IApiLeaderboardRecordList> ListLeaderboardRecordsAsync(ISession session, string leaderboardId, IEnumerable<String> ownerIds = null, Nullable<Int64> expiry = null, int limit = 1, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task<IApiMatchList> ListMatchesAsync(ISession session, int min, int max, int limit, bool authoritative, string label, string query, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<ListNotificationsAsync>d__92))]
	public override Task<IApiNotificationList> ListNotificationsAsync(ISession session, int limit = 1, string cacheableCursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task<IApiStorageObjectList> ListStorageObjects(ISession session, string collection, int limit = 1, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task<IApiStorageObjectList> ListStorageObjectsAsync(ISession session, string collection, int limit = 1, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<ListSubscriptionsAsync>d__95))]
	public override Task<IApiSubscriptionList> ListSubscriptionsAsync(ISession session, int limit, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task<IApiTournamentRecordList> ListTournamentRecordsAroundOwnerAsync(ISession session, string tournamentId, string ownerId, Nullable<Int64> expiry = null, int limit = 1, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task<IApiTournamentRecordList> ListTournamentRecordsAsync(ISession session, string tournamentId, IEnumerable<String> ownerIds = null, Nullable<Int64> expiry = null, int limit = 1, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task<IApiTournamentList> ListTournamentsAsync(ISession session, int categoryStart, int categoryEnd, Nullable<Int32> startTime = null, Nullable<Int32> endTime = null, int limit = 1, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task<IApiUserGroupList> ListUserGroupsAsync(ISession session, string userId, Nullable<Int32> state = null, int limit = 1, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task<IApiUserGroupList> ListUserGroupsAsync(ISession session, Nullable<Int32> state = null, int limit = 1, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task<IApiStorageObjectList> ListUsersStorageObjectsAsync(ISession session, string collection, string userId, int limit = 1, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task PromoteGroupUsersAsync(ISession session, string groupId, IEnumerable<String> ids, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<ReadStorageObjectsAsync>d__103))]
	public override Task<IApiStorageObjects> ReadStorageObjectsAsync(ISession session, IApiReadStorageObjectId[] ids, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[CompilerGenerated]
	public override void remove_ReceivedSessionUpdated(Action<ISession> value) { }

	[AsyncStateMachine(typeof(<RpcAsync>d__104))]
	public override Task<IApiRpc> RpcAsync(ISession session, string id, string payload, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task<IApiRpc> RpcAsync(ISession session, string id, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task<IApiRpc> RpcAsync(string httpKey, string id, string payload, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task<IApiRpc> RpcAsync(string httpKey, string id, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<SessionLogoutAsync>d__108))]
	public override Task SessionLogoutAsync(ISession session, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task SessionLogoutAsync(string authToken, string refreshToken, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<SessionRefreshAsync>d__110))]
	public override Task<ISession> SessionRefreshAsync(ISession session, Dictionary<String, String> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[CompilerGenerated]
	public override void set_GlobalRetryConfiguration(RetryConfiguration value) { }

	[CompilerGenerated]
	public override void set_Logger(ILogger value) { }

	[CompilerGenerated]
	public override void set_Timeout(int value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_TimeTracker(INetworkTimeTracker value) { }

	private ApiResponseException ToApiResponseException(RpcException e) { }

	[AsyncStateMachine(typeof(<UnlinkAppleAsync>d__111))]
	public override Task UnlinkAppleAsync(ISession session, string token, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<UnlinkCustomAsync>d__112))]
	public override Task UnlinkCustomAsync(ISession session, string id, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<UnlinkDeviceAsync>d__113))]
	public override Task UnlinkDeviceAsync(ISession session, string id, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<UnlinkEmailAsync>d__114))]
	public override Task UnlinkEmailAsync(ISession session, string email, string password, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<UnlinkFacebookAsync>d__115))]
	public override Task UnlinkFacebookAsync(ISession session, string token, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task UnlinkGameCenterAsync(ISession session, string bundleId, string playerId, string publicKeyUrl, string salt, string signature, string timestamp, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<UnlinkGoogleAsync>d__117))]
	public override Task UnlinkGoogleAsync(ISession session, string token, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task UnlinkSteamAsync(ISession session, string token, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<UpdateAccountAsync>d__119))]
	public override Task UpdateAccountAsync(ISession session, string username, string displayName = null, string avatarUrl = null, string langTag = null, string location = null, string timezone = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task UpdateGroupAsync(ISession session, string groupId, string name, bool open, string description = null, string avatarUrl = null, string langTag = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task<IApiValidatePurchaseResponse> ValidatePurchaseAppleAsync(ISession session, string receipt, bool persist = true, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task<IApiValidatePurchaseResponse> ValidatePurchaseFacebookInstantAsync(ISession session, string signedRequest, bool persist = true, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task<IApiValidatePurchaseResponse> ValidatePurchaseGoogleAsync(ISession session, string receipt, bool persist = true, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task<IApiValidatePurchaseResponse> ValidatePurchaseHuaweiAsync(ISession session, string receipt, string signature, bool persist = true, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task<IApiValidateSubscriptionResponse> ValidateSubscriptionAppleAsync(ISession session, string receipt, bool persist = true, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task<IApiValidateSubscriptionResponse> ValidateSubscriptionGoogleAsync(ISession session, string receipt, bool persist = true, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task<IApiLeaderboardRecord> WriteLeaderboardRecordAsync(ISession session, string leaderboardId, long score, long subScore = 0, string metadata = null, ApiOperator apiOperator = 0, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	[AsyncStateMachine(typeof(<WriteStorageObjectsAsync>d__128))]
	public override Task<IApiStorageObjectAcks> WriteStorageObjectsAsync(ISession session, IApiWriteStorageObject[] objects, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

	public override Task<IApiLeaderboardRecord> WriteTournamentRecordAsync(ISession session, string tournamentId, long score, long subScore = 0, string metadata = null, ApiOperator apiOperator = 0, RetryConfiguration retryConfiguration = null, CancellationToken canceller = null) { }

}

