namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public class DataModelAdRewards
{
	[CompilerGenerated]
	private Dictionary<String, DataModelAdRewardsPlaceCategory> <PlaceCategories>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <Counter>k__BackingField; //Field offset: 0x18

	[JsonProperty("c")]
	public private int Counter
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("p")]
	public private Dictionary<String, DataModelAdRewardsPlaceCategory> PlaceCategories
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonConstructor]
	public DataModelAdRewards() { }

	[CompilerGenerated]
	public int get_Counter() { }

	[CompilerGenerated]
	public Dictionary<String, DataModelAdRewardsPlaceCategory> get_PlaceCategories() { }

	[CompilerGenerated]
	private void set_Counter(int value) { }

	[CompilerGenerated]
	private void set_PlaceCategories(Dictionary<String, DataModelAdRewardsPlaceCategory> value) { }

}

