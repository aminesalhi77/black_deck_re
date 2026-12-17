namespace System.Text.Json.Serialization.Metadata;

[EditorBrowsable(EditorBrowsableState::Never (1))]
[Nullable(0)]
[NullableContext(1)]
internal static class JsonMetadataServices
{
	[CompilerGenerated]
	private sealed class <>c__15
	{
		public static readonly <>c__15<TCollection, TElement> <>9; //Field offset: 0x0
		public static Func<JsonConverter`1<TCollection>> <>9__15_0; //Field offset: 0x0

		private static <>c__15`2() { }

		public <>c__15`2() { }

		internal JsonConverter<TCollection> <CreateIEnumerableInfo>b__15_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__2
	{
		public static readonly <>c__2<TCollection, TKey, TValue> <>9; //Field offset: 0x0
		public static Func<JsonConverter`1<TCollection>> <>9__2_0; //Field offset: 0x0

		private static <>c__2`3() { }

		public <>c__2`3() { }

		internal JsonConverter<TCollection> <CreateDictionaryInfo>b__2_0() { }

	}

	private static JsonConverter<Boolean> s_booleanConverter; //Field offset: 0x0
	private static JsonConverter<Byte[]> s_byteArrayConverter; //Field offset: 0x8
	private static JsonConverter<Byte> s_byteConverter; //Field offset: 0x10
	private static JsonConverter<Char> s_charConverter; //Field offset: 0x18
	private static JsonConverter<DateTime> s_dateTimeConverter; //Field offset: 0x20
	private static JsonConverter<DateTimeOffset> s_dateTimeOffsetConverter; //Field offset: 0x28
	private static JsonConverter<Decimal> s_decimalConverter; //Field offset: 0x30
	private static JsonConverter<Double> s_doubleConverter; //Field offset: 0x38
	private static JsonConverter<Guid> s_guidConverter; //Field offset: 0x40
	private static JsonConverter<Int16> s_int16Converter; //Field offset: 0x48
	private static JsonConverter<Int32> s_int32Converter; //Field offset: 0x50
	private static JsonConverter<Int64> s_int64Converter; //Field offset: 0x58
	private static JsonConverter<JsonElement> s_jsonElementConverter; //Field offset: 0x60
	private static JsonConverter<Object> s_objectConverter; //Field offset: 0x68
	private static JsonConverter<Single> s_singleConverter; //Field offset: 0x70
	private static JsonConverter<SByte> s_sbyteConverter; //Field offset: 0x78
	private static JsonConverter<String> s_stringConverter; //Field offset: 0x80
	private static JsonConverter<TimeSpan> s_timeSpanConverter; //Field offset: 0x88
	private static JsonConverter<UInt16> s_uint16Converter; //Field offset: 0x90
	private static JsonConverter<UInt32> s_uint32Converter; //Field offset: 0x98
	private static JsonConverter<UInt64> s_uint64Converter; //Field offset: 0xA0
	private static JsonConverter<Uri> s_uriConverter; //Field offset: 0xA8
	private static JsonConverter<Version> s_versionConverter; //Field offset: 0xB0

	public static JsonConverter<Boolean> BooleanConverter
	{
		 get { } //Length: 144
	}

	public static JsonConverter<Byte[]> ByteArrayConverter
	{
		 get { } //Length: 136
	}

	public static JsonConverter<Byte> ByteConverter
	{
		 get { } //Length: 136
	}

	public static JsonConverter<Char> CharConverter
	{
		 get { } //Length: 136
	}

	public static JsonConverter<DateTime> DateTimeConverter
	{
		 get { } //Length: 136
	}

	public static JsonConverter<DateTimeOffset> DateTimeOffsetConverter
	{
		 get { } //Length: 136
	}

	public static JsonConverter<Decimal> DecimalConverter
	{
		 get { } //Length: 136
	}

	public static JsonConverter<Double> DoubleConverter
	{
		 get { } //Length: 136
	}

	public static JsonConverter<Guid> GuidConverter
	{
		 get { } //Length: 136
	}

	public static JsonConverter<Int16> Int16Converter
	{
		 get { } //Length: 136
	}

	public static JsonConverter<Int32> Int32Converter
	{
		 get { } //Length: 136
	}

	public static JsonConverter<Int64> Int64Converter
	{
		 get { } //Length: 136
	}

	public static JsonConverter<JsonElement> JsonElementConverter
	{
		 get { } //Length: 136
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	public static JsonConverter<Object> ObjectConverter
	{
		 get { } //Length: 136
	}

	[CLSCompliant(False)]
	public static JsonConverter<SByte> SByteConverter
	{
		 get { } //Length: 136
	}

	public static JsonConverter<Single> SingleConverter
	{
		 get { } //Length: 136
	}

	public static JsonConverter<String> StringConverter
	{
		 get { } //Length: 136
	}

	public static JsonConverter<TimeSpan> TimeSpanConverter
	{
		 get { } //Length: 136
	}

	[CLSCompliant(False)]
	public static JsonConverter<UInt16> UInt16Converter
	{
		 get { } //Length: 136
	}

	[CLSCompliant(False)]
	public static JsonConverter<UInt32> UInt32Converter
	{
		 get { } //Length: 136
	}

	[CLSCompliant(False)]
	public static JsonConverter<UInt64> UInt64Converter
	{
		 get { } //Length: 136
	}

	public static JsonConverter<Uri> UriConverter
	{
		 get { } //Length: 136
	}

	public static JsonConverter<Version> VersionConverter
	{
		 get { } //Length: 136
	}

	public static JsonTypeInfo<TCollection> CreateDictionaryInfo(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) { }

	public static JsonTypeInfo<TCollection> CreateIEnumerableInfo(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) { }

	internal static JsonPropertyInfo CreateJsonPropertyInfoForClassInfo(Type type, JsonTypeInfo typeInfo, JsonConverter converter, JsonSerializerOptions options) { }

	public static JsonTypeInfo<T> CreateValueInfo(JsonSerializerOptions options, JsonConverter converter) { }

	public static JsonConverter<Boolean> get_BooleanConverter() { }

	public static JsonConverter<Byte[]> get_ByteArrayConverter() { }

	public static JsonConverter<Byte> get_ByteConverter() { }

	public static JsonConverter<Char> get_CharConverter() { }

	public static JsonConverter<DateTime> get_DateTimeConverter() { }

	public static JsonConverter<DateTimeOffset> get_DateTimeOffsetConverter() { }

	public static JsonConverter<Decimal> get_DecimalConverter() { }

	public static JsonConverter<Double> get_DoubleConverter() { }

	public static JsonConverter<Guid> get_GuidConverter() { }

	public static JsonConverter<Int16> get_Int16Converter() { }

	public static JsonConverter<Int32> get_Int32Converter() { }

	public static JsonConverter<Int64> get_Int64Converter() { }

	public static JsonConverter<JsonElement> get_JsonElementConverter() { }

	public static JsonConverter<Object> get_ObjectConverter() { }

	public static JsonConverter<SByte> get_SByteConverter() { }

	public static JsonConverter<Single> get_SingleConverter() { }

	public static JsonConverter<String> get_StringConverter() { }

	public static JsonConverter<TimeSpan> get_TimeSpanConverter() { }

	public static JsonConverter<UInt16> get_UInt16Converter() { }

	public static JsonConverter<UInt32> get_UInt32Converter() { }

	public static JsonConverter<UInt64> get_UInt64Converter() { }

	public static JsonConverter<Uri> get_UriConverter() { }

	public static JsonConverter<Version> get_VersionConverter() { }

}

