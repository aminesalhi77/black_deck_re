namespace Facebook.Unity;

public class AccessToken
{
	[CompilerGenerated]
	private static AccessToken <CurrentAccessToken>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private string <TokenString>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private DateTime <ExpirationTime>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private IEnumerable<String> <Permissions>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <UserId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private Nullable<DateTime> <LastRefresh>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <GraphDomain>k__BackingField; //Field offset: 0x40

	public internal static AccessToken CurrentAccessToken
	{
		[CompilerGenerated]
		 get { } //Length: 72
		[CompilerGenerated]
		internal set { } //Length: 88
	}

	public private DateTime ExpirationTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private string GraphDomain
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private Nullable<DateTime> LastRefresh
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private IEnumerable<String> Permissions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private string TokenString
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private string UserId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	internal AccessToken(string tokenString, string userId, DateTime expirationTime, IEnumerable<String> permissions, Nullable<DateTime> lastRefresh, string graphDomain) { }

	[CompilerGenerated]
	public static AccessToken get_CurrentAccessToken() { }

	[CompilerGenerated]
	public DateTime get_ExpirationTime() { }

	[CompilerGenerated]
	public string get_GraphDomain() { }

	[CompilerGenerated]
	public Nullable<DateTime> get_LastRefresh() { }

	[CompilerGenerated]
	public IEnumerable<String> get_Permissions() { }

	[CompilerGenerated]
	public string get_TokenString() { }

	[CompilerGenerated]
	public string get_UserId() { }

	[CompilerGenerated]
	internal static void set_CurrentAccessToken(AccessToken value) { }

	[CompilerGenerated]
	private void set_ExpirationTime(DateTime value) { }

	[CompilerGenerated]
	private void set_GraphDomain(string value) { }

	[CompilerGenerated]
	private void set_LastRefresh(Nullable<DateTime> value) { }

	[CompilerGenerated]
	private void set_Permissions(IEnumerable<String> value) { }

	[CompilerGenerated]
	private void set_TokenString(string value) { }

	[CompilerGenerated]
	private void set_UserId(string value) { }

	internal string ToJson() { }

	public virtual string ToString() { }

}

