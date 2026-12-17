namespace Sentry.Unity.NativeUtils;

[Nullable(0)]
[NullableContext(1)]
internal static class C
{
	[NullableContext(0)]
	public struct sentry_value_t
	{
		internal ulong _bits; //Field offset: 0x0
		internal double _double; //Field offset: 0x0

	}

	internal static readonly Lazy<IEnumerable`1<DebugImage>> DebugImages; //Field offset: 0x0

	private static C() { }

	internal static Nullable<Double> GetValueDouble(sentry_value_t obj, string key) { }

	internal static Nullable<Int32> GetValueInt(sentry_value_t obj, string key) { }

	internal static Nullable<sentry_value_t> GetValueOrNul(sentry_value_t obj, string key) { }

	internal static string GetValueString(sentry_value_t obj, string key) { }

	internal static bool IsNull(sentry_value_t value) { }

	private static IEnumerable<DebugImage> LoadDebugImages() { }

	internal static void sentry_add_breadcrumb(sentry_value_t breadcrumb) { }

	private static sentry_value_t sentry_get_modules_list() { }

	internal static void sentry_remove_extra(string key) { }

	internal static void sentry_remove_tag(string key) { }

	internal static void sentry_remove_user() { }

	internal static void sentry_set_context(string key, sentry_value_t value) { }

	internal static void sentry_set_extra(string key, sentry_value_t value) { }

	internal static void sentry_set_tag(string key, string value) { }

	internal static void sentry_set_user(sentry_value_t user) { }

	internal static double sentry_value_as_double(sentry_value_t value) { }

	internal static int sentry_value_as_int32(sentry_value_t value) { }

	internal static IntPtr sentry_value_as_string(sentry_value_t value) { }

	internal static void sentry_value_decref(sentry_value_t value) { }

	internal static sentry_value_t sentry_value_get_by_index(sentry_value_t value, UIntPtr index) { }

	internal static sentry_value_t sentry_value_get_by_key(sentry_value_t value, string key) { }

	internal static UIntPtr sentry_value_get_length(sentry_value_t value) { }

	internal static int sentry_value_is_null(sentry_value_t value) { }

	internal static sentry_value_t sentry_value_new_bool(int value) { }

	[NullableContext(2)]
	internal static sentry_value_t sentry_value_new_breadcrumb(string type, string message) { }

	internal static sentry_value_t sentry_value_new_double(double value) { }

	internal static sentry_value_t sentry_value_new_int32(int value) { }

	internal static sentry_value_t sentry_value_new_null() { }

	internal static sentry_value_t sentry_value_new_object() { }

	internal static sentry_value_t sentry_value_new_string(string value) { }

	internal static int sentry_value_set_by_key(sentry_value_t value, string k, sentry_value_t v) { }

	internal static void SetValueIfNotNull(sentry_value_t obj, string key, Nullable<Double> value) { }

	internal static void SetValueIfNotNull(sentry_value_t obj, string key, Nullable<Boolean> value) { }

	internal static void SetValueIfNotNull(sentry_value_t obj, string key, Nullable<Int32> value) { }

	internal static void SetValueIfNotNull(sentry_value_t obj, string key, string value) { }

}

