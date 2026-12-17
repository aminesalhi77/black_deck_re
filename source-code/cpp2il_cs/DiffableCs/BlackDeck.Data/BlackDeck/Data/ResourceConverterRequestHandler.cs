namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class ResourceConverterRequestHandler : DataHandlerBase<ResourceConverterRequest, ResourceConverterResult>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		[Nullable(0)]
		public ResourceConverterRequest request; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0(IConfigConverterItem i) { }

	}

	private const string ResourceConverterSource = "ResourceConverter"; //Field offset: 0x0

	public ResourceConverterRequestHandler() { }

	protected virtual bool HandleRequest(ResourceConverterRequest request, IDataRequestContext context) { }

}

