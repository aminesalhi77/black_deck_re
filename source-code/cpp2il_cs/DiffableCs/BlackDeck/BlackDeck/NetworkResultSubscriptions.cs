namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public sealed class NetworkResultSubscriptions : NetworkBackendResult
{
	[CompilerGenerated]
	private readonly IReadOnlyList<String> <ProductsId>k__BackingField; //Field offset: 0x48

	public IReadOnlyList<String> ProductsId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public NetworkResultSubscriptions(IEnumerable<String> productsId) { }

	[CompilerGenerated]
	public IReadOnlyList<String> get_ProductsId() { }

}

