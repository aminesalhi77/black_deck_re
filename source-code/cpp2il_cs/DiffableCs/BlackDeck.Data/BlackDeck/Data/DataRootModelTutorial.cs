namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataRootModelTutorial : DataRootModelBase
{
	[JsonProperty("Stages")]
	public Dictionary<String, Boolean> Stages; //Field offset: 0x10

	[JsonIgnore]
	[ProtoMember(1, Name = "Stages")]
	public Dictionary<String, Boolean> StagesProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DataRootModelTutorial() { }

	public Dictionary<String, Boolean> get_StagesProto() { }

	public void set_StagesProto(Dictionary<String, Boolean> value) { }

}

