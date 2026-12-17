namespace BlackDeck.Data;

[ProtoContract]
public sealed class DataRootModelGemMine : DataRootModelBase
{
	[JsonProperty("Level")]
	public ObscuredInt Level; //Field offset: 0x10

	[JsonIgnore]
	[ProtoMember(1, Name = "Level")]
	public int LevelProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	public DataRootModelGemMine() { }

	public int get_LevelProto() { }

	public void set_LevelProto(int value) { }

}

