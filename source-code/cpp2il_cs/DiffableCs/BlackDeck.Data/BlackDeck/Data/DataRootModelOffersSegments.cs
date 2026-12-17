namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataRootModelOffersSegments : DataRootModelBase, IDataModelOffersSegments
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<String, String> <>9__4_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <BlackDeck.IDataModelOffersSegments.get_Segments>b__4_0(string s) { }

	}

	[JsonProperty("Segments")]
	public List<String> Segments; //Field offset: 0x10

	[JsonIgnore]
	private override IReadOnlyCollection<String> BlackDeck.IDataModelOffersSegments.Segments
	{
		private get { } //Length: 288
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "Segments")]
	public List<String> SegmentsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DataRootModelOffersSegments() { }

	private override IReadOnlyCollection<String> BlackDeck.IDataModelOffersSegments.get_Segments() { }

	public List<String> get_SegmentsProto() { }

	public void set_SegmentsProto(List<String> value) { }

}

