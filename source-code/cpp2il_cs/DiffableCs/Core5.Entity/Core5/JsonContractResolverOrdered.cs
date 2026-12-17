namespace Core5;

internal sealed class JsonContractResolverOrdered : DefaultContractResolver
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<JsonProperty, String> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <CreateProperties>b__0_0(JsonProperty p) { }

	}


	public JsonContractResolverOrdered() { }

	[NullableContext(1)]
	protected virtual IList<JsonProperty> CreateProperties(Type type, MemberSerialization memberSerialization) { }

}

