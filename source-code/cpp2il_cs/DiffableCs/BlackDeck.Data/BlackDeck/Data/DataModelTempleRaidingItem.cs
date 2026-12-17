namespace BlackDeck.Data;

[ProtoContract]
public class DataModelTempleRaidingItem : DataModelBase, IDataModelTempleRaidingItem
{
	[CompilerGenerated]
	private int <X>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <Y>k__BackingField; //Field offset: 0x14

	public override Vector2Int Position
	{
		 get { } //Length: 8
	}

	[JsonProperty("x")]
	public internal int X
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "X")]
	public int XProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("y")]
	public internal int Y
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "Y")]
	public int YProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DataModelTempleRaidingItem() { }

	public override Vector2Int get_Position() { }

	[CompilerGenerated]
	public int get_X() { }

	public int get_XProto() { }

	[CompilerGenerated]
	public int get_Y() { }

	public int get_YProto() { }

	[CompilerGenerated]
	internal void set_X(int value) { }

	public void set_XProto(int value) { }

	[CompilerGenerated]
	internal void set_Y(int value) { }

	public void set_YProto(int value) { }

}

