namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
internal abstract class AuthProvider : IAuthProvider
{
	[CompilerGenerated]
	private string <LastToken>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private NetworkError <Error>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Dictionary<String, Object> <AnalyticsValue>k__BackingField; //Field offset: 0x20

	public override Dictionary<String, Object> AnalyticsValue
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public NetworkError Error
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override string Icon
	{
		 get { } //Length: 116
	}

	public abstract bool IsAuth
	{
		 get { } //Length: 0
	}

	public override bool IsCanceled
	{
		 get { } //Length: 168
	}

	public abstract bool IsInit
	{
		 get { } //Length: 0
	}

	public bool IsMain
	{
		 get { } //Length: 56
	}

	public override string LastToken
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public abstract LoginProviderType Type
	{
		 get { } //Length: 0
	}

	protected AuthProvider() { }

	internal void Accept() { }

	public abstract UniTask Auth(bool force, CancellationToken token) { }

	internal override void Cancel() { }

	[CompilerGenerated]
	public override Dictionary<String, Object> get_AnalyticsValue() { }

	[CompilerGenerated]
	public NetworkError get_Error() { }

	public override string get_Icon() { }

	public abstract bool get_IsAuth() { }

	public override bool get_IsCanceled() { }

	public abstract bool get_IsInit() { }

	public bool get_IsMain() { }

	[CompilerGenerated]
	public override string get_LastToken() { }

	public abstract LoginProviderType get_Type() { }

	public abstract UniTask<String> GetToken(CancellationToken cancellationToken) { }

	public bool HasLinked(NetworkPlayer accountInfo) { }

	public abstract void Init(bool force) { }

	internal override void Logout() { }

	[CompilerGenerated]
	protected void set_Error(NetworkError value) { }

	[CompilerGenerated]
	protected void set_LastToken(string value) { }

	public virtual string ToString() { }

}

