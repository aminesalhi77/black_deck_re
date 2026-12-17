namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public class DataModelGuildDonation : DataModelBase, IDataModelGuildsDonation
{
	[JsonProperty("userName")]
	internal string userName; //Field offset: 0x10
	[JsonProperty("count")]
	internal int count; //Field offset: 0x18

	private override int BlackDeck.IDataModelGuildsDonation.Count
	{
		private get { } //Length: 8
	}

	private override string BlackDeck.IDataModelGuildsDonation.UserName
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "count")]
	public int CountProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "userName")]
	public string UserNameProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonConstructor]
	public DataModelGuildDonation() { }

	public DataModelGuildDonation(string name, int count) { }

	private override int BlackDeck.IDataModelGuildsDonation.get_Count() { }

	private override string BlackDeck.IDataModelGuildsDonation.get_UserName() { }

	public int get_CountProto() { }

	public string get_UserNameProto() { }

	public void set_CountProto(int value) { }

	public void set_UserNameProto(string value) { }

}

