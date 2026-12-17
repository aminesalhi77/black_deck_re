using System.Collections.Generic;

namespace BlackDeck;

public class CardConverterRequest : BaseRequest<CardConverterRequest, CardConverterResult>
{
	public ConfigEnums.ResourceType ConvertType;

	public int ConvertCount;

	public ConfigEnums.ResourceType PriceType;

	public int Price;

	public IReadOnlyList<string> SacrificesCardIds;
}
