namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class DataRequestAdRewardShowed : BaseRequest<DataRequestAdRewardShowed, DataResultAdRewardShowed>
{
	public bool IsSkipTicket; //Field offset: 0x48
	public SourceData Source; //Field offset: 0x50
	public string Place; //Field offset: 0x60

	[JsonConstructor]
	public DataRequestAdRewardShowed() { }

	public DataRequestAdRewardShowed(SourceData source, string place, bool isSkipTicket) { }

}

