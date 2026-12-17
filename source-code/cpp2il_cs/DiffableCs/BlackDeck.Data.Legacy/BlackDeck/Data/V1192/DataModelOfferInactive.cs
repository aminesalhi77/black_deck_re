namespace BlackDeck.Data.V1192;

public sealed class DataModelOfferInactive : DataModelOfferBase
{
	[CompilerGenerated]
	private int <daysInactive>k__BackingField; //Field offset: 0x18

	[JsonProperty("DaysInactive")]
	public private int daysInactive
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonConstructor]
	private DataModelOfferInactive() { }

	[NullableContext(1)]
	public DataModelOfferInactive(string id, List<DataModelItem> item, int dayInactive) { }

	[CompilerGenerated]
	public int get_daysInactive() { }

	[CompilerGenerated]
	private void set_daysInactive(int value) { }

}

