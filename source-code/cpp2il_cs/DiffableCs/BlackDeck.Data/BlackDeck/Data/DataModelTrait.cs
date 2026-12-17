namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataModelTrait : DataModelBase, IDataModelTrait
{
	[JsonProperty("CardId")]
	internal ObscuredString cardId; //Field offset: 0x10
	[JsonProperty("Level")]
	internal ObscuredInt level; //Field offset: 0x18

	[JsonIgnore]
	public override string CardId
	{
		 get { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "CardId")]
	public string CardIdProto
	{
		 get { } //Length: 12
		 set { } //Length: 40
	}

	[JsonIgnore]
	public override int Level
	{
		 get { } //Length: 48
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "Level")]
	public int LevelProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonConstructor]
	public DataModelTrait() { }

	public DataModelTrait(string cardId) { }

	public DataModelTrait(string cardId, int level) { }

	public override string get_CardId() { }

	public string get_CardIdProto() { }

	public override int get_Level() { }

	public int get_LevelProto() { }

	public void set_CardIdProto(string value) { }

	public void set_LevelProto(int value) { }

}

