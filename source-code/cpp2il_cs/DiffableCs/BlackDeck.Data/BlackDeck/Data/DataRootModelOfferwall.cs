namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public class DataRootModelOfferwall : DataRootModelBase, IDataModelOfferwall
{
	[JsonProperty("LastOpenPopupTime")]
	public string LastOpenPopupTime; //Field offset: 0x10

	[JsonIgnore]
	private override string BlackDeck.IDataModelOfferwall.LastOpenPopupTime
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "LastOpenPopupTime")]
	public string LastOpenPopupTimeProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DataRootModelOfferwall() { }

	private override string BlackDeck.IDataModelOfferwall.get_LastOpenPopupTime() { }

	public string get_LastOpenPopupTimeProto() { }

	public void set_LastOpenPopupTimeProto(string value) { }

}

