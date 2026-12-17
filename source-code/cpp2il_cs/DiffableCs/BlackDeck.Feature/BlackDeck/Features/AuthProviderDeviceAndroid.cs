namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
internal class AuthProviderDeviceAndroid : AuthProvider, IDeviceIdAuthProvider
{
	[CompilerGenerated]
	private struct <GetToken>d__15 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public AuthProviderDeviceAndroid <>4__this; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	public const string DEVICE_ID_KEY = "DEVICE_ID"; //Field offset: 0x0

	public override string DeviceId
	{
		 get { } //Length: 8
	}

	public virtual string Icon
	{
		 get { } //Length: 64
	}

	public virtual bool IsAuth
	{
		 get { } //Length: 8
	}

	public virtual bool IsInit
	{
		 get { } //Length: 8
	}

	public virtual LoginProviderType Type
	{
		 get { } //Length: 8
	}

	public AuthProviderDeviceAndroid() { }

	public virtual UniTask Auth(bool force, CancellationToken token) { }

	internal virtual void Cancel() { }

	public override string get_DeviceId() { }

	public virtual string get_Icon() { }

	public virtual bool get_IsAuth() { }

	public virtual bool get_IsInit() { }

	public virtual LoginProviderType get_Type() { }

	[AsyncStateMachine(typeof(<GetToken>d__15))]
	public virtual UniTask<String> GetToken(CancellationToken cancellationToken) { }

	public virtual void Init(bool force) { }

	internal virtual void Logout() { }

}

