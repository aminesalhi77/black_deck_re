namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public class DataModelArenaGuildInfo : DataModelBase, IDataModelArenaGuildInfo
{
	[JsonProperty("Id")]
	internal string id; //Field offset: 0x10
	[JsonProperty("Name")]
	internal string name; //Field offset: 0x18
	[JsonProperty("AvatarUrl")]
	internal string avatarUrl; //Field offset: 0x20

	[JsonIgnore]
	[ProtoMember(3, Name = "avatarUrl")]
	public string avatarUrlProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private override string BlackDeck.IDataModelArenaGuildInfo.AvatarUrl
	{
		private get { } //Length: 8
	}

	private override string BlackDeck.IDataModelArenaGuildInfo.Id
	{
		private get { } //Length: 8
	}

	private override string BlackDeck.IDataModelArenaGuildInfo.Name
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "id")]
	public string idProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "name")]
	public string nameProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DataModelArenaGuildInfo() { }

	private override string BlackDeck.IDataModelArenaGuildInfo.get_AvatarUrl() { }

	private override string BlackDeck.IDataModelArenaGuildInfo.get_Id() { }

	private override string BlackDeck.IDataModelArenaGuildInfo.get_Name() { }

	public string get_avatarUrlProto() { }

	public string get_idProto() { }

	public string get_nameProto() { }

	public void set_avatarUrlProto(string value) { }

	public void set_idProto(string value) { }

	public void set_nameProto(string value) { }

}

