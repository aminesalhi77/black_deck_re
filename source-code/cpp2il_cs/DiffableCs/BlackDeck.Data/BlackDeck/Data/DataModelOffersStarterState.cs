namespace BlackDeck.Data;

[ProtoContract]
public sealed class DataModelOffersStarterState : DataModelBase, IDataStarterState
{
	[CompilerGenerated]
	private ObscuredInt <starter>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ObscuredInt <starter_alt>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private ObscuredInt <add_small>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private ObscuredInt <add_big>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private ObscuredInt <mainCycle>k__BackingField; //Field offset: 0x60

	[JsonProperty("add_big")]
	public internal ObscuredInt add_big
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		internal set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "add_big")]
	public int add_bigProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonProperty("add_small")]
	public internal ObscuredInt add_small
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		internal set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "add_small")]
	public int add_smallProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	private override int BlackDeck.IDataStarterState.AddBig
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override int BlackDeck.IDataStarterState.AddSmall
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override int BlackDeck.IDataStarterState.MainCycle
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override int BlackDeck.IDataStarterState.Starter
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override int BlackDeck.IDataStarterState.StarterAlt
	{
		private get { } //Length: 48
	}

	[JsonProperty("mainCycle")]
	public internal ObscuredInt mainCycle
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		internal set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(5, Name = "mainCycle")]
	public int mainCycleProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonProperty("starter")]
	public internal ObscuredInt starter
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		internal set { } //Length: 20
	}

	[JsonProperty("starter_alt")]
	public internal ObscuredInt starter_alt
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		internal set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "starter_alt")]
	public int starter_altProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "starter")]
	public int starterProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	public DataModelOffersStarterState(int starter, int starter_alt, int add_small, int add_big, int mainCycle) { }

	public DataModelOffersStarterState() { }

	private override int BlackDeck.IDataStarterState.get_AddBig() { }

	private override int BlackDeck.IDataStarterState.get_AddSmall() { }

	private override int BlackDeck.IDataStarterState.get_MainCycle() { }

	private override int BlackDeck.IDataStarterState.get_Starter() { }

	private override int BlackDeck.IDataStarterState.get_StarterAlt() { }

	[CompilerGenerated]
	public ObscuredInt get_add_big() { }

	public int get_add_bigProto() { }

	[CompilerGenerated]
	public ObscuredInt get_add_small() { }

	public int get_add_smallProto() { }

	[CompilerGenerated]
	public ObscuredInt get_mainCycle() { }

	public int get_mainCycleProto() { }

	[CompilerGenerated]
	public ObscuredInt get_starter() { }

	[CompilerGenerated]
	public ObscuredInt get_starter_alt() { }

	public int get_starter_altProto() { }

	public int get_starterProto() { }

	[CompilerGenerated]
	internal void set_add_big(ObscuredInt value) { }

	public void set_add_bigProto(int value) { }

	[CompilerGenerated]
	internal void set_add_small(ObscuredInt value) { }

	public void set_add_smallProto(int value) { }

	[CompilerGenerated]
	internal void set_mainCycle(ObscuredInt value) { }

	public void set_mainCycleProto(int value) { }

	[CompilerGenerated]
	internal void set_starter(ObscuredInt value) { }

	[CompilerGenerated]
	internal void set_starter_alt(ObscuredInt value) { }

	public void set_starter_altProto(int value) { }

	public void set_starterProto(int value) { }

}

