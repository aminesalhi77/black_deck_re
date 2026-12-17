namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class CreateDynamicLetterHandler : DataHandlerBase<CreateDynamicLetterRequest, CreteDynamicLetterResult>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		[Nullable(0)]
		public CreateDynamicLetterRequest request; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0(DataModelLetter modelLetter) { }

	}


	public CreateDynamicLetterHandler() { }

	protected virtual bool HandleRequest(CreateDynamicLetterRequest request, IDataRequestContext context) { }

}

