namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(2)]
[ProtoContract]
public sealed class DataModelShopPack : DataModelBase, IDataModelShopPack
{
	private IConfigShopPack _config; //Field offset: 0x10
	[CompilerGenerated]
	private string <Id>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private ObscuredLong <UpdateTime>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private ObscuredInt <CountBuys>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private ObscuredBool <IsShowAlert>k__BackingField; //Field offset: 0x5C

	[JsonIgnore]
	private override int BlackDeck.IDataModelShopPack.CountBuys
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelShopPack.Id
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	[Nullable(1)]
	internal IConfigShopPack Config
	{
		[NullableContext(1)]
		internal get { } //Length: 432
	}

	[JsonProperty("c")]
	public ObscuredInt CountBuys
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		 set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "CountBuys")]
	public int CountBuysProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	public override DateTime GetUpdateTime
	{
		 get { } //Length: 208
	}

	[JsonProperty("i")]
	public string Id
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonIgnore]
	[Nullable(1)]
	[ProtoMember(1, Name = "Id")]
	public string IdProto
	{
		[NullableContext(1)]
		 get { } //Length: 8
		[NullableContext(1)]
		 set { } //Length: 8
	}

	[JsonIgnore]
	public override bool InCoolDown
	{
		 get { } //Length: 888
	}

	[JsonIgnore]
	public override bool IsCanShow
	{
		 get { } //Length: 520
	}

	[JsonProperty("a")]
	public ObscuredBool IsShowAlert
	{
		[CompilerGenerated]
		 get { } //Length: 16
		[CompilerGenerated]
		 set { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "IsShowAlert")]
	public bool IsShowAlertProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonProperty("u")]
	public ObscuredLong UpdateTime
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		 set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "UpdateTime")]
	public long UpdateTimeProto
	{
		 get { } //Length: 48
		 set { } //Length: 68
	}

	[NullableContext(1)]
	public DataModelShopPack(string id) { }

	[JsonConstructor]
	public DataModelShopPack() { }

	private override int BlackDeck.IDataModelShopPack.get_CountBuys() { }

	private override string BlackDeck.IDataModelShopPack.get_Id() { }

	[NullableContext(1)]
	internal IConfigShopPack get_Config() { }

	[CompilerGenerated]
	public ObscuredInt get_CountBuys() { }

	public int get_CountBuysProto() { }

	public override DateTime get_GetUpdateTime() { }

	[CompilerGenerated]
	public string get_Id() { }

	[NullableContext(1)]
	public string get_IdProto() { }

	public override bool get_InCoolDown() { }

	public override bool get_IsCanShow() { }

	[CompilerGenerated]
	public ObscuredBool get_IsShowAlert() { }

	public bool get_IsShowAlertProto() { }

	[CompilerGenerated]
	public ObscuredLong get_UpdateTime() { }

	public long get_UpdateTimeProto() { }

	public override bool IsNeedShowAlert() { }

	[CompilerGenerated]
	public void set_CountBuys(ObscuredInt value) { }

	public void set_CountBuysProto(int value) { }

	[CompilerGenerated]
	public void set_Id(string value) { }

	[NullableContext(1)]
	public void set_IdProto(string value) { }

	[CompilerGenerated]
	public void set_IsShowAlert(ObscuredBool value) { }

	public void set_IsShowAlertProto(bool value) { }

	[CompilerGenerated]
	public void set_UpdateTime(ObscuredLong value) { }

	public void set_UpdateTimeProto(long value) { }

}

