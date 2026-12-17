namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataRootModelTraits : DataRootModelBase, IDataModelTraits
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		[Nullable(0)]
		public string cardId; //Field offset: 0x10

		public <>c__DisplayClass6_0() { }

		[NullableContext(0)]
		internal bool <GetTraitLevel>b__0(IDataModelTrait t) { }

	}

	private Dictionary<String, Int32> _traits; //Field offset: 0x10
	[JsonProperty("Traits")]
	internal List<DataModelTrait> traits; //Field offset: 0x18

	[JsonIgnore]
	public override IReadOnlyList<IDataModelTrait> Traits
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "Traits")]
	public List<DataModelTrait> TraitsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonConstructor]
	public DataRootModelTraits() { }

	public DataRootModelTraits(List<DataModelTrait> traits) { }

	public override IReadOnlyList<IDataModelTrait> get_Traits() { }

	public List<DataModelTrait> get_TraitsProto() { }

	public override int GetTraitLevel(string cardId) { }

	public void set_TraitsProto(List<DataModelTrait> value) { }

	public void UpdateTraitLevel(string cardId, int level) { }

}

