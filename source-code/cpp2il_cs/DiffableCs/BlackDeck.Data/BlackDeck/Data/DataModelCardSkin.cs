namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataModelCardSkin : DataModelBase, IDataModelCardSkin
{
	[JsonProperty("SkinId")]
	private ObscuredString skinId; //Field offset: 0x10
	[JsonProperty("Level")]
	private ObscuredInt level; //Field offset: 0x18
	[JsonProperty("AttachedCardId")]
	private ObscuredString attachedCardId; //Field offset: 0x30
	[JsonProperty("IsSelected")]
	private bool isSelected; //Field offset: 0x38

	[JsonIgnore]
	public override string AttachedCardId
	{
		 get { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "AttachedCardId")]
	public string AttachedCardIdProto
	{
		 get { } //Length: 12
		 set { } //Length: 40
	}

	[JsonIgnore]
	public override bool IsSelected
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "IsSelected")]
	public bool IsSelectedProto
	{
		 get { } //Length: 8
		 set { } //Length: 12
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

	[JsonIgnore]
	public override string SkinId
	{
		 get { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "SkinId")]
	public string SkinIdProto
	{
		 get { } //Length: 12
		 set { } //Length: 40
	}

	[JsonConstructor]
	public DataModelCardSkin() { }

	public DataModelCardSkin(string skinId) { }

	internal void AttachCard(string cardId) { }

	public override string get_AttachedCardId() { }

	public string get_AttachedCardIdProto() { }

	public override bool get_IsSelected() { }

	public bool get_IsSelectedProto() { }

	public override int get_Level() { }

	public int get_LevelProto() { }

	public override string get_SkinId() { }

	public string get_SkinIdProto() { }

	internal void ResetSkin() { }

	internal void Select(bool state) { }

	public void set_AttachedCardIdProto(string value) { }

	public void set_IsSelectedProto(bool value) { }

	public void set_LevelProto(int value) { }

	public void set_SkinIdProto(string value) { }

	internal void SetLevel(int newLevel) { }

	internal void UpgradeLevel() { }

}

