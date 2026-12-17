namespace Facebook.Unity;

[Extension]
internal static class Utilities
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Object, String> <>9__19_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <ParsePermissionFromResult>b__19_0(object permission) { }

	}

	internal sealed class Callback : MulticastDelegate
	{

		public Callback`1(object object, IntPtr method) { }

		public override void Invoke(T obj) { }

	}


	[Extension]
	public static string AbsoluteUrlOrEmptyString(Uri uri) { }

	public static string FormatToString(string baseString, string className, IDictionary<String, String> propertiesAndValues) { }

	public static DateTime FromTimestamp(int timestamp) { }

	public static string GetUserAgent(string productName, string productVersion) { }

	[Extension]
	public static T GetValueOrDefault(IDictionary<String, Object> dictionary, string key, bool logWarning = true) { }

	public static AccessToken ParseAccessTokenFromResult(IDictionary<String, Object> resultDictionary) { }

	public static AuthenticationToken ParseAuthenticationTokenFromResult(IDictionary<String, Object> resultDictionary) { }

	public static IList<Product> ParseCatalogFromResult(IDictionary<String, Object> resultDictionary) { }

	private static DateTime ParseExpirationDateFromResult(IDictionary<String, Object> resultDictionary) { }

	public static IDictionary<String, String> ParseInnerStringDictionary(IDictionary<String, Object> resultDictionary, string key) { }

	private static Nullable<DateTime> ParseLastRefreshFromResult(IDictionary<String, Object> resultDictionary) { }

	private static ICollection<String> ParsePermissionFromResult(IDictionary<String, Object> resultDictionary) { }

	public static Product ParseProductFromCatalogResult(IDictionary<String, Object> product, bool isWindows = false) { }

	public static Purchase ParsePurchaseFromDictionary(IDictionary<String, Object> purchase, bool isWindows = false) { }

	public static Purchase ParsePurchaseFromResult(IDictionary<String, Object> resultDictionary) { }

	public static IList<Purchase> ParsePurchasesFromResult(IDictionary<String, Object> resultDictionary) { }

	public static IDictionary<String, String> ParseStringDictionaryFromString(string input) { }

	public static IList<SubscribableProduct> ParseSubscribableCatalogFromResult(IDictionary<String, Object> resultDictionary) { }

	public static SubscribableProduct ParseSubscribableProductFromCatalogResult(IDictionary<String, Object> product, bool isWindows = false) { }

	public static Subscription ParseSubscriptionFromDictionary(IDictionary<String, Object> subscription, bool isWindows = false) { }

	public static Subscription ParseSubscriptionFromResult(IDictionary<String, Object> resultDictionary) { }

	public static IList<Subscription> ParseSubscriptionsFromResult(IDictionary<String, Object> resultDictionary) { }

	[Extension]
	public static string ToCommaSeparateList(IEnumerable<String> list) { }

	[Extension]
	public static string ToJson(IDictionary<String, Object> dictionary) { }

	[Extension]
	public static string ToStringNullOk(object obj) { }

	[Extension]
	public static long TotalSeconds(DateTime dateTime) { }

	[Extension]
	public static bool TryGetValue(IDictionary<String, Object> dictionary, string key, out T value) { }

}

