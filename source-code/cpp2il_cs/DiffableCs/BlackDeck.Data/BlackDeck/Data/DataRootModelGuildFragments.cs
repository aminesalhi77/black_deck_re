namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataRootModelGuildFragments : DataRootModelBase, IDataModelGuildFragments
{
	[JsonProperty("fhmi")]
	internal ObscuredString helpMessageId; //Field offset: 0x10
	[JsonProperty("fhci")]
	internal ObscuredString helpCardId; //Field offset: 0x18
	[JsonProperty("fdt")]
	internal ObscuredLong donateTime; //Field offset: 0x20
	[JsonProperty("fht")]
	internal ObscuredLong helpTime; //Field offset: 0x48
	[JsonProperty("fhto")]
	internal ObscuredLong helpTimeOut; //Field offset: 0x70
	[JsonProperty("fhd")]
	internal Dictionary<String, Int32> helpDonation; //Field offset: 0x98
	[JsonProperty("fohd2")]
	internal Dictionary<String, DataModelGuildDonation> offlineHelpDonation; //Field offset: 0xA0

	[JsonIgnore]
	private override string BlackDeck.IDataModelGuildFragments.FragmentHelpCardId
	{
		private get { } //Length: 12
	}

	[JsonIgnore]
	private override IReadOnlyDictionary<String, Int32> BlackDeck.IDataModelGuildFragments.FragmentHelpDonation
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelGuildFragments.FragmentHelpMessageId
	{
		private get { } //Length: 12
	}

	[JsonIgnore]
	private override long BlackDeck.IDataModelGuildFragments.FragmentHelpTime
	{
		private get { } //Length: 52
	}

	[JsonIgnore]
	private override long BlackDeck.IDataModelGuildFragments.FragmentHelpTimeout
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override IReadOnlyDictionary<String, IDataModelGuildsDonation> BlackDeck.IDataModelGuildFragments.FragmentOfflineHelpDonation
	{
		private get { } //Length: 72
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelGuildFragments.IsFragmentDonateCooldown
	{
		private get { } //Length: 56
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelGuildFragments.IsHelpRequestCooldown
	{
		private get { } //Length: 60
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "donateTime")]
	public long donateTimeProto
	{
		 get { } //Length: 48
		 set { } //Length: 68
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "helpCardId")]
	public string helpCardIdProto
	{
		 get { } //Length: 12
		 set { } //Length: 40
	}

	[JsonIgnore]
	[ProtoMember(6, Name = "helpDonation")]
	public Dictionary<String, Int32> helpDonationProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "helpMessageId")]
	public string helpMessageIdProto
	{
		 get { } //Length: 12
		 set { } //Length: 40
	}

	[JsonIgnore]
	[ProtoMember(5, Name = "helpTimeOut")]
	public long helpTimeOutProto
	{
		 get { } //Length: 48
		 set { } //Length: 68
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "helpTime")]
	public long helpTimeProto
	{
		 get { } //Length: 52
		 set { } //Length: 72
	}

	[JsonIgnore]
	[ProtoMember(7, Name = "offlineHelpDonation")]
	public Dictionary<String, DataModelGuildDonation> offlineHelpDonationProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DataRootModelGuildFragments() { }

	private override string BlackDeck.IDataModelGuildFragments.get_FragmentHelpCardId() { }

	private override IReadOnlyDictionary<String, Int32> BlackDeck.IDataModelGuildFragments.get_FragmentHelpDonation() { }

	private override string BlackDeck.IDataModelGuildFragments.get_FragmentHelpMessageId() { }

	private override long BlackDeck.IDataModelGuildFragments.get_FragmentHelpTime() { }

	private override long BlackDeck.IDataModelGuildFragments.get_FragmentHelpTimeout() { }

	private override IReadOnlyDictionary<String, IDataModelGuildsDonation> BlackDeck.IDataModelGuildFragments.get_FragmentOfflineHelpDonation() { }

	private override bool BlackDeck.IDataModelGuildFragments.get_IsFragmentDonateCooldown() { }

	private override bool BlackDeck.IDataModelGuildFragments.get_IsHelpRequestCooldown() { }

	public long get_donateTimeProto() { }

	public string get_helpCardIdProto() { }

	public Dictionary<String, Int32> get_helpDonationProto() { }

	public string get_helpMessageIdProto() { }

	public long get_helpTimeOutProto() { }

	public long get_helpTimeProto() { }

	public Dictionary<String, DataModelGuildDonation> get_offlineHelpDonationProto() { }

	public void set_donateTimeProto(long value) { }

	public void set_helpCardIdProto(string value) { }

	public void set_helpDonationProto(Dictionary<String, Int32> value) { }

	public void set_helpMessageIdProto(string value) { }

	public void set_helpTimeOutProto(long value) { }

	public void set_helpTimeProto(long value) { }

	public void set_offlineHelpDonationProto(Dictionary<String, DataModelGuildDonation> value) { }

}

