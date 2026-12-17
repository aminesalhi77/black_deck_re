namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class DataRequestAdRewardBattleRewardShowed : DataBaseAdRewardClaimRequest<DataRequestAdRewardBattleRewardShowed, DataResultAdRewardBattleRewardShowed>
{
	[CompilerGenerated]
	private readonly string <Category>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly string <Tag>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly bool <IsSkipTicket>k__BackingField; //Field offset: 0x70

	public string Category
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsSkipTicket
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string Tag
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[JsonConstructor]
	public DataRequestAdRewardBattleRewardShowed() { }

	public DataRequestAdRewardBattleRewardShowed(SourceData source, bool isSkipTicket, string place, string category, string tag) { }

	[CompilerGenerated]
	public string get_Category() { }

	[CompilerGenerated]
	public bool get_IsSkipTicket() { }

	[CompilerGenerated]
	public string get_Tag() { }

}

