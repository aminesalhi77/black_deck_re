namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public static class DataAnalyticsUtils
{
	private static readonly string AccrualTypePurchased; //Field offset: 0x0
	private static IDataContext _context; //Field offset: 0x8

	private static DataAnalyticsUtils() { }

	private static ResourceType AnalyticsCurrencyToResoursType(AnalyticsCurrency analyticsCurrency) { }

	private static DataEventAnalyticsCustom CreateEvent(AnalyticsEventType eventType, AnalyticsCurrency currency, int amount, SourceData source, bool isPayment, string currencyName) { }

	public static DataEventAnalyticsCustom CreateEventFromModelItem(IDataModelItem item) { }

	public static AnalyticsCurrency GetAnalyticsCurrencyFromCard(IConfigCard configCard) { }

	public static AnalyticsCurrency GetAnalyticsCurrencyFromResource(ResourceType inResource) { }

	private static int GetTotalAmount(AnalyticsCurrency currency, string currencyName) { }

	private static bool IsCardAnalyticsResource(AnalyticsCurrency inCurrency) { }

	public static void SetContext(IDataContext context) { }

	public static DataEventAnalyticsCustom TryCreateAccrualEvent(AnalyticsCurrency currency, int amount, SourceData source, bool isPayment, string currencyName) { }

	public static DataEventAnalyticsCustom TryCreatePurchaseEvent(AnalyticsCurrency currency, int amount, SourceData source, string currencyName) { }

	private static ResourceType TryGetResourceTypeFromAnalyticsEvent(AnalyticsCurrency currency, string currencyName) { }

}

