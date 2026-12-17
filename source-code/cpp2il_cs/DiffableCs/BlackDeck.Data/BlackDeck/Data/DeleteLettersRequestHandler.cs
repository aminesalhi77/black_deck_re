namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class DeleteLettersRequestHandler : DataHandlerBase<DeleteLettersRequest, DeleteLettersRequestResult>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public ulong letterId; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0(DataModelLetter l) { }

	}


	public DeleteLettersRequestHandler() { }

	protected virtual bool HandleRequest(DeleteLettersRequest request, IDataRequestContext context) { }

}

