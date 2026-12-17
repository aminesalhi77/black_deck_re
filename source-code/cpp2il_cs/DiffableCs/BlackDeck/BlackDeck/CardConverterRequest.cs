namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class CardConverterRequest : BaseRequest<CardConverterRequest, CardConverterResult>
{
	public ResourceType ConvertType; //Field offset: 0x48
	public int ConvertCount; //Field offset: 0x4C
	public ResourceType PriceType; //Field offset: 0x50
	public int Price; //Field offset: 0x54
	public IReadOnlyList<String> SacrificesCardIds; //Field offset: 0x58

	public CardConverterRequest() { }

}

