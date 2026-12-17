namespace BlackDeck;

[NullableContext(1)]
public interface IAuthProvider
{

	[NotNull]
	public Dictionary<String, Object> AnalyticsValue
	{
		 get { } //Length: 0
	}

	public string Icon
	{
		 get { } //Length: 0
	}

	public bool IsAuth
	{
		 get { } //Length: 0
	}

	public bool IsCanceled
	{
		 get { } //Length: 0
	}

	public bool IsInit
	{
		 get { } //Length: 0
	}

	public string LastToken
	{
		 get { } //Length: 0
	}

	public LoginProviderType Type
	{
		 get { } //Length: 0
	}

	public Dictionary<String, Object> get_AnalyticsValue() { }

	public string get_Icon() { }

	public bool get_IsAuth() { }

	public bool get_IsCanceled() { }

	public bool get_IsInit() { }

	public string get_LastToken() { }

	public LoginProviderType get_Type() { }

	public UniTask<String> GetToken(CancellationToken cancellationToken) { }

}

