namespace BlackDeck.Data;

public static class DataAnalyticsUtils
{
	private static readonly string AccrualTypePurchased;

	private static IDataContext _context;

	public static void SetContext(IDataContext context)
	{
	}

	public static DataEventAnalyticsCustom TryCreateAccrualEvent(AnalyticsCurrency currency, int amount, SourceData source, bool isPayment, string currencyName)
	{
		return null;
	}

	public static DataEventAnalyticsCustom TryCreatePurchaseEvent(AnalyticsCurrency currency, int amount, SourceData source, string currencyName)
	{
		return null;
	}

	private static DataEventAnalyticsCustom CreateEvent(AnalyticsEventType eventType, AnalyticsCurrency currency, int amount, SourceData source, bool isPayment, string currencyName)
	{
		return null;
	}

	public static AnalyticsCurrency GetAnalyticsCurrencyFromResource(ConfigEnums.ResourceType inResource)
	{
		return AnalyticsCurrency.Coin;
	}

	public static AnalyticsCurrency GetAnalyticsCurrencyFromCard(IConfigCard configCard)
	{
		return AnalyticsCurrency.Coin;
	}

	public static DataEventAnalyticsCustom CreateEventFromModelItem(IDataModelItem item)
	{
		return null;
	}

	private static int GetTotalAmount(AnalyticsCurrency currency, string currencyName)
	{
		return 0;
	}

	private static ConfigEnums.ResourceType TryGetResourceTypeFromAnalyticsEvent(AnalyticsCurrency currency, string currencyName)
	{
		return ConfigEnums.ResourceType.Experience;
	}

	private static ConfigEnums.ResourceType AnalyticsCurrencyToResoursType(AnalyticsCurrency analyticsCurrency)
	{
		return ConfigEnums.ResourceType.Experience;
	}

	private static bool IsCardAnalyticsResource(AnalyticsCurrency inCurrency)
	{
		return false;
	}
}
