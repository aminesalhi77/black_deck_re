namespace Nakama;

internal class ApiClient
{
	[CompilerGenerated]
	private struct <AuthenticateAppleAsync>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IApiSession> <>t__builder; //Field offset: 0x8
		public ApiAccountApple account; //Field offset: 0x20
		public Nullable<Boolean> create; //Field offset: 0x28
		public string username; //Field offset: 0x30
		public ApiClient <>4__this; //Field offset: 0x38
		public string basicAuthUsername; //Field offset: 0x40
		public string basicAuthPassword; //Field offset: 0x48
		public Nullable<CancellationToken> cancellationToken; //Field offset: 0x50
		private TaskAwaiter<String> <>u__1; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <AuthenticateCustomAsync>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IApiSession> <>t__builder; //Field offset: 0x8
		public ApiAccountCustom account; //Field offset: 0x20
		public Nullable<Boolean> create; //Field offset: 0x28
		public string username; //Field offset: 0x30
		public ApiClient <>4__this; //Field offset: 0x38
		public string basicAuthUsername; //Field offset: 0x40
		public string basicAuthPassword; //Field offset: 0x48
		public Nullable<CancellationToken> cancellationToken; //Field offset: 0x50
		private TaskAwaiter<String> <>u__1; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <AuthenticateDeviceAsync>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IApiSession> <>t__builder; //Field offset: 0x8
		public ApiAccountDevice account; //Field offset: 0x20
		public Nullable<Boolean> create; //Field offset: 0x28
		public string username; //Field offset: 0x30
		public ApiClient <>4__this; //Field offset: 0x38
		public string basicAuthUsername; //Field offset: 0x40
		public string basicAuthPassword; //Field offset: 0x48
		public Nullable<CancellationToken> cancellationToken; //Field offset: 0x50
		private TaskAwaiter<String> <>u__1; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <AuthenticateFacebookAsync>d__15 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IApiSession> <>t__builder; //Field offset: 0x8
		public ApiAccountFacebook account; //Field offset: 0x20
		public Nullable<Boolean> create; //Field offset: 0x28
		public string username; //Field offset: 0x30
		public Nullable<Boolean> sync; //Field offset: 0x38
		public ApiClient <>4__this; //Field offset: 0x40
		public string basicAuthUsername; //Field offset: 0x48
		public string basicAuthPassword; //Field offset: 0x50
		public Nullable<CancellationToken> cancellationToken; //Field offset: 0x58
		private TaskAwaiter<String> <>u__1; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <AuthenticateGoogleAsync>d__18 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IApiSession> <>t__builder; //Field offset: 0x8
		public ApiAccountGoogle account; //Field offset: 0x20
		public Nullable<Boolean> create; //Field offset: 0x28
		public string username; //Field offset: 0x30
		public ApiClient <>4__this; //Field offset: 0x38
		public string basicAuthUsername; //Field offset: 0x40
		public string basicAuthPassword; //Field offset: 0x48
		public Nullable<CancellationToken> cancellationToken; //Field offset: 0x50
		private TaskAwaiter<String> <>u__1; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <DeleteNotificationsAsync>d__72 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public IEnumerable<String> ids; //Field offset: 0x20
		public ApiClient <>4__this; //Field offset: 0x28
		public string bearerToken; //Field offset: 0x30
		public Nullable<CancellationToken> cancellationToken; //Field offset: 0x38
		private TaskAwaiter<String> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetAccountAsync>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IApiAccount> <>t__builder; //Field offset: 0x8
		public ApiClient <>4__this; //Field offset: 0x20
		public string bearerToken; //Field offset: 0x28
		public Nullable<CancellationToken> cancellationToken; //Field offset: 0x30
		private TaskAwaiter<String> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LinkAppleAsync>d__20 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ApiAccountApple body; //Field offset: 0x20
		public ApiClient <>4__this; //Field offset: 0x28
		public string bearerToken; //Field offset: 0x30
		public Nullable<CancellationToken> cancellationToken; //Field offset: 0x38
		private TaskAwaiter<String> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LinkCustomAsync>d__21 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ApiAccountCustom body; //Field offset: 0x20
		public ApiClient <>4__this; //Field offset: 0x28
		public string bearerToken; //Field offset: 0x30
		public Nullable<CancellationToken> cancellationToken; //Field offset: 0x38
		private TaskAwaiter<String> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LinkDeviceAsync>d__22 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ApiAccountDevice body; //Field offset: 0x20
		public ApiClient <>4__this; //Field offset: 0x28
		public string bearerToken; //Field offset: 0x30
		public Nullable<CancellationToken> cancellationToken; //Field offset: 0x38
		private TaskAwaiter<String> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LinkFacebookAsync>d__24 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ApiAccountFacebook account; //Field offset: 0x20
		public Nullable<Boolean> sync; //Field offset: 0x28
		public ApiClient <>4__this; //Field offset: 0x30
		public string bearerToken; //Field offset: 0x38
		public Nullable<CancellationToken> cancellationToken; //Field offset: 0x40
		private TaskAwaiter<String> <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LinkGoogleAsync>d__27 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ApiAccountGoogle body; //Field offset: 0x20
		public ApiClient <>4__this; //Field offset: 0x28
		public string bearerToken; //Field offset: 0x30
		public Nullable<CancellationToken> cancellationToken; //Field offset: 0x38
		private TaskAwaiter<String> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ListChannelMessagesAsync>d__39 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IApiChannelMessageList> <>t__builder; //Field offset: 0x8
		public string channelId; //Field offset: 0x20
		public Nullable<Int32> limit; //Field offset: 0x28
		public Nullable<Boolean> forward; //Field offset: 0x30
		public string cursor; //Field offset: 0x38
		public ApiClient <>4__this; //Field offset: 0x40
		public string bearerToken; //Field offset: 0x48
		public Nullable<CancellationToken> cancellationToken; //Field offset: 0x50
		private TaskAwaiter<String> <>u__1; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ListNotificationsAsync>d__73 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IApiNotificationList> <>t__builder; //Field offset: 0x8
		public Nullable<Int32> limit; //Field offset: 0x20
		public string cacheableCursor; //Field offset: 0x28
		public ApiClient <>4__this; //Field offset: 0x30
		public string bearerToken; //Field offset: 0x38
		public Nullable<CancellationToken> cancellationToken; //Field offset: 0x40
		private TaskAwaiter<String> <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ListSubscriptionsAsync>d__63 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IApiSubscriptionList> <>t__builder; //Field offset: 0x8
		public ApiListSubscriptionsRequest body; //Field offset: 0x20
		public ApiClient <>4__this; //Field offset: 0x28
		public string bearerToken; //Field offset: 0x30
		public Nullable<CancellationToken> cancellationToken; //Field offset: 0x38
		private TaskAwaiter<String> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ReadStorageObjectsAsync>d__77 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IApiStorageObjects> <>t__builder; //Field offset: 0x8
		public ApiReadStorageObjectsRequest body; //Field offset: 0x20
		public ApiClient <>4__this; //Field offset: 0x28
		public string bearerToken; //Field offset: 0x30
		public Nullable<CancellationToken> cancellationToken; //Field offset: 0x38
		private TaskAwaiter<String> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RpcFuncAsync>d__75 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IApiRpc> <>t__builder; //Field offset: 0x8
		public string id; //Field offset: 0x20
		public string payload; //Field offset: 0x28
		public string httpKey; //Field offset: 0x30
		public ApiClient <>4__this; //Field offset: 0x38
		public string bearerToken; //Field offset: 0x40
		public string basicAuthUsername; //Field offset: 0x48
		public string basicAuthPassword; //Field offset: 0x50
		public Nullable<CancellationToken> cancellationToken; //Field offset: 0x58
		private TaskAwaiter<String> <>u__1; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SessionLogoutAsync>d__76 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ApiSessionLogoutRequest body; //Field offset: 0x20
		public ApiClient <>4__this; //Field offset: 0x28
		public string bearerToken; //Field offset: 0x30
		public Nullable<CancellationToken> cancellationToken; //Field offset: 0x38
		private TaskAwaiter<String> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SessionRefreshAsync>d__29 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IApiSession> <>t__builder; //Field offset: 0x8
		public ApiSessionRefreshRequest body; //Field offset: 0x20
		public ApiClient <>4__this; //Field offset: 0x28
		public string basicAuthUsername; //Field offset: 0x30
		public string basicAuthPassword; //Field offset: 0x38
		public Nullable<CancellationToken> cancellationToken; //Field offset: 0x40
		private TaskAwaiter<String> <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UnlinkAppleAsync>d__30 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ApiAccountApple body; //Field offset: 0x20
		public ApiClient <>4__this; //Field offset: 0x28
		public string bearerToken; //Field offset: 0x30
		public Nullable<CancellationToken> cancellationToken; //Field offset: 0x38
		private TaskAwaiter<String> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UnlinkCustomAsync>d__31 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ApiAccountCustom body; //Field offset: 0x20
		public ApiClient <>4__this; //Field offset: 0x28
		public string bearerToken; //Field offset: 0x30
		public Nullable<CancellationToken> cancellationToken; //Field offset: 0x38
		private TaskAwaiter<String> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UnlinkDeviceAsync>d__32 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ApiAccountDevice body; //Field offset: 0x20
		public ApiClient <>4__this; //Field offset: 0x28
		public string bearerToken; //Field offset: 0x30
		public Nullable<CancellationToken> cancellationToken; //Field offset: 0x38
		private TaskAwaiter<String> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UnlinkFacebookAsync>d__34 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ApiAccountFacebook body; //Field offset: 0x20
		public ApiClient <>4__this; //Field offset: 0x28
		public string bearerToken; //Field offset: 0x30
		public Nullable<CancellationToken> cancellationToken; //Field offset: 0x38
		private TaskAwaiter<String> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UnlinkGoogleAsync>d__37 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ApiAccountGoogle body; //Field offset: 0x20
		public ApiClient <>4__this; //Field offset: 0x28
		public string bearerToken; //Field offset: 0x30
		public Nullable<CancellationToken> cancellationToken; //Field offset: 0x38
		private TaskAwaiter<String> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UpdateAccountAsync>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ApiUpdateAccountRequest body; //Field offset: 0x20
		public ApiClient <>4__this; //Field offset: 0x28
		public string bearerToken; //Field offset: 0x30
		public Nullable<CancellationToken> cancellationToken; //Field offset: 0x38
		private TaskAwaiter<String> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WriteStorageObjectsAsync>d__78 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IApiStorageObjectAcks> <>t__builder; //Field offset: 0x8
		public ApiWriteStorageObjectsRequest body; //Field offset: 0x20
		public ApiClient <>4__this; //Field offset: 0x28
		public string bearerToken; //Field offset: 0x30
		public Nullable<CancellationToken> cancellationToken; //Field offset: 0x38
		private TaskAwaiter<String> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	public readonly IHttpAdapter HttpAdapter; //Field offset: 0x10
	[CompilerGenerated]
	private int <Timeout>k__BackingField; //Field offset: 0x18
	private readonly Uri _baseUri; //Field offset: 0x20

	public int Timeout
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ApiClient(Uri baseUri, IHttpAdapter httpAdapter, int timeout = 10) { }

	[AsyncStateMachine(typeof(<AuthenticateAppleAsync>d__11))]
	public Task<IApiSession> AuthenticateAppleAsync(string basicAuthUsername, string basicAuthPassword, ApiAccountApple account, Nullable<Boolean> create, string username, Nullable<CancellationToken> cancellationToken) { }

	[AsyncStateMachine(typeof(<AuthenticateCustomAsync>d__12))]
	public Task<IApiSession> AuthenticateCustomAsync(string basicAuthUsername, string basicAuthPassword, ApiAccountCustom account, Nullable<Boolean> create, string username, Nullable<CancellationToken> cancellationToken) { }

	[AsyncStateMachine(typeof(<AuthenticateDeviceAsync>d__13))]
	public Task<IApiSession> AuthenticateDeviceAsync(string basicAuthUsername, string basicAuthPassword, ApiAccountDevice account, Nullable<Boolean> create, string username, Nullable<CancellationToken> cancellationToken) { }

	[AsyncStateMachine(typeof(<AuthenticateFacebookAsync>d__15))]
	public Task<IApiSession> AuthenticateFacebookAsync(string basicAuthUsername, string basicAuthPassword, ApiAccountFacebook account, Nullable<Boolean> create, string username, Nullable<Boolean> sync, Nullable<CancellationToken> cancellationToken) { }

	[AsyncStateMachine(typeof(<AuthenticateGoogleAsync>d__18))]
	public Task<IApiSession> AuthenticateGoogleAsync(string basicAuthUsername, string basicAuthPassword, ApiAccountGoogle account, Nullable<Boolean> create, string username, Nullable<CancellationToken> cancellationToken) { }

	[AsyncStateMachine(typeof(<DeleteNotificationsAsync>d__72))]
	public Task DeleteNotificationsAsync(string bearerToken, IEnumerable<String> ids, Nullable<CancellationToken> cancellationToken) { }

	[CompilerGenerated]
	public int get_Timeout() { }

	[AsyncStateMachine(typeof(<GetAccountAsync>d__9))]
	public Task<IApiAccount> GetAccountAsync(string bearerToken, Nullable<CancellationToken> cancellationToken) { }

	[AsyncStateMachine(typeof(<LinkAppleAsync>d__20))]
	public Task LinkAppleAsync(string bearerToken, ApiAccountApple body, Nullable<CancellationToken> cancellationToken) { }

	[AsyncStateMachine(typeof(<LinkCustomAsync>d__21))]
	public Task LinkCustomAsync(string bearerToken, ApiAccountCustom body, Nullable<CancellationToken> cancellationToken) { }

	[AsyncStateMachine(typeof(<LinkDeviceAsync>d__22))]
	public Task LinkDeviceAsync(string bearerToken, ApiAccountDevice body, Nullable<CancellationToken> cancellationToken) { }

	[AsyncStateMachine(typeof(<LinkFacebookAsync>d__24))]
	public Task LinkFacebookAsync(string bearerToken, ApiAccountFacebook account, Nullable<Boolean> sync, Nullable<CancellationToken> cancellationToken) { }

	[AsyncStateMachine(typeof(<LinkGoogleAsync>d__27))]
	public Task LinkGoogleAsync(string bearerToken, ApiAccountGoogle body, Nullable<CancellationToken> cancellationToken) { }

	[AsyncStateMachine(typeof(<ListChannelMessagesAsync>d__39))]
	public Task<IApiChannelMessageList> ListChannelMessagesAsync(string bearerToken, string channelId, Nullable<Int32> limit, Nullable<Boolean> forward, string cursor, Nullable<CancellationToken> cancellationToken) { }

	[AsyncStateMachine(typeof(<ListNotificationsAsync>d__73))]
	public Task<IApiNotificationList> ListNotificationsAsync(string bearerToken, Nullable<Int32> limit, string cacheableCursor, Nullable<CancellationToken> cancellationToken) { }

	[AsyncStateMachine(typeof(<ListSubscriptionsAsync>d__63))]
	public Task<IApiSubscriptionList> ListSubscriptionsAsync(string bearerToken, ApiListSubscriptionsRequest body, Nullable<CancellationToken> cancellationToken) { }

	[AsyncStateMachine(typeof(<ReadStorageObjectsAsync>d__77))]
	public Task<IApiStorageObjects> ReadStorageObjectsAsync(string bearerToken, ApiReadStorageObjectsRequest body, Nullable<CancellationToken> cancellationToken) { }

	[AsyncStateMachine(typeof(<RpcFuncAsync>d__75))]
	public Task<IApiRpc> RpcFuncAsync(string bearerToken, string basicAuthUsername, string basicAuthPassword, string id, string payload, string httpKey, Nullable<CancellationToken> cancellationToken) { }

	[AsyncStateMachine(typeof(<SessionLogoutAsync>d__76))]
	public Task SessionLogoutAsync(string bearerToken, ApiSessionLogoutRequest body, Nullable<CancellationToken> cancellationToken) { }

	[AsyncStateMachine(typeof(<SessionRefreshAsync>d__29))]
	public Task<IApiSession> SessionRefreshAsync(string basicAuthUsername, string basicAuthPassword, ApiSessionRefreshRequest body, Nullable<CancellationToken> cancellationToken) { }

	[CompilerGenerated]
	public void set_Timeout(int value) { }

	[AsyncStateMachine(typeof(<UnlinkAppleAsync>d__30))]
	public Task UnlinkAppleAsync(string bearerToken, ApiAccountApple body, Nullable<CancellationToken> cancellationToken) { }

	[AsyncStateMachine(typeof(<UnlinkCustomAsync>d__31))]
	public Task UnlinkCustomAsync(string bearerToken, ApiAccountCustom body, Nullable<CancellationToken> cancellationToken) { }

	[AsyncStateMachine(typeof(<UnlinkDeviceAsync>d__32))]
	public Task UnlinkDeviceAsync(string bearerToken, ApiAccountDevice body, Nullable<CancellationToken> cancellationToken) { }

	[AsyncStateMachine(typeof(<UnlinkFacebookAsync>d__34))]
	public Task UnlinkFacebookAsync(string bearerToken, ApiAccountFacebook body, Nullable<CancellationToken> cancellationToken) { }

	[AsyncStateMachine(typeof(<UnlinkGoogleAsync>d__37))]
	public Task UnlinkGoogleAsync(string bearerToken, ApiAccountGoogle body, Nullable<CancellationToken> cancellationToken) { }

	[AsyncStateMachine(typeof(<UpdateAccountAsync>d__10))]
	public Task UpdateAccountAsync(string bearerToken, ApiUpdateAccountRequest body, Nullable<CancellationToken> cancellationToken) { }

	[AsyncStateMachine(typeof(<WriteStorageObjectsAsync>d__78))]
	public Task<IApiStorageObjectAcks> WriteStorageObjectsAsync(string bearerToken, ApiWriteStorageObjectsRequest body, Nullable<CancellationToken> cancellationToken) { }

}

