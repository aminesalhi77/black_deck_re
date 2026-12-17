namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public class DataRootModelSeeds : DataRootModelBase, IDataModelSeeds
{
	[JsonProperty("BaseSeed")]
	public int BaseSeed; //Field offset: 0x10
	[JsonProperty("Seeds")]
	public Dictionary<String, Int32> Seeds; //Field offset: 0x18

	[JsonIgnore]
	[ProtoMember(1, Name = "BaseSeed")]
	public int BaseSeedProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "Seeds")]
	public Dictionary<String, Int32> SeedsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DataRootModelSeeds() { }

	public DataRootModelSeeds(string playerId) { }

	[NullableContext(0)]
	internal int GenerateSeed() { }

	public int get_BaseSeedProto() { }

	public Dictionary<String, Int32> get_SeedsProto() { }

	[NullableContext(0)]
	public override int GetSeed() { }

	public void set_BaseSeedProto(int value) { }

	public void set_SeedsProto(Dictionary<String, Int32> value) { }

}

