namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataRootModelMain : DataRootModelBase
{
	[JsonProperty("Compensations")]
	public List<String> Compensations; //Field offset: 0x10
	[JsonProperty("CardUniqCounter")]
	public ObscuredULong CardUniqCounter; //Field offset: 0x18
	[JsonProperty("EquipmentUniqCounter")]
	public ObscuredULong EquipmentUniqCounter; //Field offset: 0x40
	[JsonProperty("LetterUniqCounter")]
	public ObscuredULong LetterUniqCounter; //Field offset: 0x68

	[JsonIgnore]
	[ProtoMember(28, Name = "CardUniqCounter")]
	public ulong CardUniqCounterProto
	{
		 get { } //Length: 52
		 set { } //Length: 72
	}

	[JsonIgnore]
	[ProtoMember(24, Name = "Compensations")]
	public List<String> CompensationsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(29, Name = "EquipmentUniqCounter")]
	public ulong EquipmentUniqCounterProto
	{
		 get { } //Length: 48
		 set { } //Length: 68
	}

	[JsonIgnore]
	[ProtoMember(30, Name = "LetterUniqCounter")]
	public ulong LetterUniqCounterProto
	{
		 get { } //Length: 52
		 set { } //Length: 72
	}

	public DataRootModelMain() { }

	public ulong get_CardUniqCounterProto() { }

	public List<String> get_CompensationsProto() { }

	public ulong get_EquipmentUniqCounterProto() { }

	public ulong get_LetterUniqCounterProto() { }

	public void set_CardUniqCounterProto(ulong value) { }

	public void set_CompensationsProto(List<String> value) { }

	public void set_EquipmentUniqCounterProto(ulong value) { }

	public void set_LetterUniqCounterProto(ulong value) { }

}

