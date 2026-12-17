namespace BlackDeck.Network;

[Nullable(0)]
[NullableContext(1)]
public class NetworkPlayer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<PlayerCredentials, Boolean> <>9__42_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <get_IsSafe>b__42_1(PlayerCredentials credential) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass47_0
	{
		public LoginProviderType type; //Field offset: 0x10

		public <>c__DisplayClass47_0() { }

		[NullableContext(0)]
		internal bool <GetCredentials>b__0(PlayerCredentials t) { }

	}

	[Nullable(0)]
	internal sealed class PlayerCredentials
	{
		[CompilerGenerated]
		private LoginProviderType <Type>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private string <Token>k__BackingField; //Field offset: 0x18

		[JsonProperty("token")]
		public private string Token
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		[JsonProperty("type")]
		public private LoginProviderType Type
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public PlayerCredentials(LoginProviderType type, string token) { }

		[CompilerGenerated]
		public string get_Token() { }

		[CompilerGenerated]
		public LoginProviderType get_Type() { }

		[CompilerGenerated]
		private void set_Token(string value) { }

		[CompilerGenerated]
		private void set_Type(LoginProviderType value) { }

	}

	[CompilerGenerated]
	private string <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <HasLink>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <AlternativeId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <AlternativeToken>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <DisplayName>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <Avatar>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private DateTime <TimeCreate>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private DateTime <TimeUpdate>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private Dictionary<String, Int64> <Statistics>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private List<PlayerCredentials> <Credentials>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private bool <AlternativeDelete>k__BackingField; //Field offset: 0x60

	[JsonProperty("alternative_delete")]
	public bool AlternativeDelete
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	[JsonProperty("alternative_id")]
	public string AlternativeId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("alternative_token")]
	public string AlternativeToken
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("avatar")]
	public string Avatar
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("credentials")]
	public List<PlayerCredentials> Credentials
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("display_name")]
	public string DisplayName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("has_link")]
	public bool HasLink
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	[JsonProperty("id")]
	public string Id
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonIgnore]
	public bool IsSafe
	{
		 get { } //Length: 412
	}

	[JsonProperty("statistics")]
	public Dictionary<String, Int64> Statistics
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("time_create")]
	public DateTime TimeCreate
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("time_update")]
	public DateTime TimeUpdate
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public NetworkPlayer() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <get_IsSafe>b__42_0(PlayerCredentials credential) { }

	[CompilerGenerated]
	public bool get_AlternativeDelete() { }

	[CompilerGenerated]
	public string get_AlternativeId() { }

	[CompilerGenerated]
	public string get_AlternativeToken() { }

	[CompilerGenerated]
	public string get_Avatar() { }

	[CompilerGenerated]
	public List<PlayerCredentials> get_Credentials() { }

	[CompilerGenerated]
	public string get_DisplayName() { }

	[CompilerGenerated]
	public bool get_HasLink() { }

	[CompilerGenerated]
	public string get_Id() { }

	public bool get_IsSafe() { }

	[CompilerGenerated]
	public Dictionary<String, Int64> get_Statistics() { }

	[CompilerGenerated]
	public DateTime get_TimeCreate() { }

	[CompilerGenerated]
	public DateTime get_TimeUpdate() { }

	[CanBeNull]
	[Pure]
	public PlayerCredentials GetCredentials(LoginProviderType type) { }

	[Pure]
	public long GetStatistics(string statisticName, long defaultValue) { }

	[CompilerGenerated]
	protected void set_AlternativeDelete(bool value) { }

	[CompilerGenerated]
	protected void set_AlternativeId(string value) { }

	[CompilerGenerated]
	protected void set_AlternativeToken(string value) { }

	[CompilerGenerated]
	public void set_Avatar(string value) { }

	[CompilerGenerated]
	protected void set_Credentials(List<PlayerCredentials> value) { }

	[CompilerGenerated]
	public void set_DisplayName(string value) { }

	[CompilerGenerated]
	protected void set_HasLink(bool value) { }

	[CompilerGenerated]
	protected void set_Id(string value) { }

	[CompilerGenerated]
	protected void set_Statistics(Dictionary<String, Int64> value) { }

	[CompilerGenerated]
	protected void set_TimeCreate(DateTime value) { }

	[CompilerGenerated]
	protected void set_TimeUpdate(DateTime value) { }

	public virtual string ToString() { }

}

