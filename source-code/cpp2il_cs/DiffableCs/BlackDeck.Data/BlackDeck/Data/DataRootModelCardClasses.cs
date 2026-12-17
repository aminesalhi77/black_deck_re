namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public class DataRootModelCardClasses : DataRootModelBase, IDataModelCardClasses
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public int classId; //Field offset: 0x10

		public <>c__DisplayClass2_0() { }

		[NullableContext(0)]
		internal bool <GetCardClassLevel>b__0(DataModelCardClass cc) { }

	}

	[JsonProperty("CardClasses")]
	internal List<DataModelCardClass> cardClasses; //Field offset: 0x10

	[JsonIgnore]
	public override IReadOnlyList<IDataModelCardClass> CardClasses
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "cardClasses")]
	public List<DataModelCardClass> cardClassesProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonConstructor]
	public DataRootModelCardClasses() { }

	public override IReadOnlyList<IDataModelCardClass> get_CardClasses() { }

	public List<DataModelCardClass> get_cardClassesProto() { }

	public override int GetCardClassLevel(CardClassType classType) { }

	public void set_cardClassesProto(List<DataModelCardClass> value) { }

}

