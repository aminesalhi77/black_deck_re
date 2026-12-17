namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public static class SayKitLanguageConverter
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<String, String> <>9__5_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <ConvertFromIETF>b__5_0(string p) { }

	}

	private static readonly Dictionary<String, SayKitLanguage> _languageMap; //Field offset: 0x0
	private static readonly Dictionary<SayKitLanguage, String> _languageReverseMap; //Field offset: 0x8

	private static SayKitLanguageConverter() { }

	public static string ConvertFromIETF(string code) { }

	public static string ConvertFromSayKitLanguage(SayKitLanguage language) { }

	public static string ConvertToIETF(string langCode) { }

	public static SayKitLanguage ConvertToSayKitLanguage(string code) { }

	public static CultureInfo GetCultureInfoFromCode(string code) { }

}

