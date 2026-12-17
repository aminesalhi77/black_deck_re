namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal sealed class DataHandlerSelectCardSkin : DataHandlerBase<DataRequestSelectCardSkin, DataRequestSelectCardSkinResult>
{

	public DataHandlerSelectCardSkin() { }

	protected virtual bool HandleRequest(DataRequestSelectCardSkin request, IDataRequestContext context) { }

	private bool SelectDefaultSkin(DataRequestSelectCardSkin request, IDataRequestContext context) { }

	private bool SelectSkin(DataRequestSelectCardSkin request, IDataRequestContext context) { }

	private string UnSelectSkin(DataRequestSelectCardSkin request, IDataRequestContext context) { }

}

