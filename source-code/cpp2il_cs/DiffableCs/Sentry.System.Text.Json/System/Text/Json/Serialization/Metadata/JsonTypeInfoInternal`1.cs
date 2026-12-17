namespace System.Text.Json.Serialization.Metadata;

internal sealed class JsonTypeInfoInternal : JsonTypeInfo<T>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public Func<T> createObjectFunc; //Field offset: 0x0

		public <>c__DisplayClass3_0() { }

		internal object <SetCreateObjectFunc>b__0() { }

	}


	public JsonTypeInfoInternal`1(JsonSerializerOptions options) { }

	public JsonTypeInfoInternal`1(JsonSerializerOptions options, JsonCollectionInfoValues<T> collectionInfo, Func<JsonConverter`1<T>> converterCreator, object createObjectWithArgs = null, object addFunc = null) { }

	private void SetCreateObjectFunc(Func<T> createObjectFunc) { }

}

