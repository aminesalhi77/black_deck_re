namespace BlackDeck.Data;

[ProtoContract]
public class DataModelCardClass : DataModelBase, IDataModelCardClass
{
	[JsonProperty("ClassId")]
	internal ObscuredInt classId; //Field offset: 0x10
	[JsonProperty("Level")]
	internal ObscuredInt level; //Field offset: 0x24

	[JsonIgnore]
	public override int ClassId
	{
		 get { } //Length: 48
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "classId")]
	public int classIdProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	public override int Level
	{
		 get { } //Length: 48
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "level")]
	public int levelProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonConstructor]
	public DataModelCardClass() { }

	public DataModelCardClass(int classId, int level) { }

	public override int get_ClassId() { }

	public int get_classIdProto() { }

	public override int get_Level() { }

	public int get_levelProto() { }

	public void set_classIdProto(int value) { }

	public void set_levelProto(int value) { }

}

