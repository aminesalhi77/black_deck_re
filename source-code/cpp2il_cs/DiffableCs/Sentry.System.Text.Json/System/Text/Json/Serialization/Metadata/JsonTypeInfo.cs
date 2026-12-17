namespace System.Text.Json.Serialization.Metadata;

[DebuggerDisplay("ConverterStrategy.{ConverterStrategy}, {Type.Name}")]
[Nullable(0)]
[NullableContext(2)]
internal class JsonTypeInfo
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<KeyValuePair`2<String, JsonPropertyInfo>> <>9__89_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <.ctor>b__89_0(KeyValuePair<String, JsonPropertyInfo> p1, KeyValuePair<String, JsonPropertyInfo> p2) { }

	}

	public sealed class ConstructorDelegate : MulticastDelegate
	{

		public ConstructorDelegate(object object, IntPtr method) { }

		public override object Invoke() { }

	}

	private sealed class ParameterLookupKey
	{
		[CompilerGenerated]
		private readonly string <Name>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly Type <Type>k__BackingField; //Field offset: 0x18

		public string Name
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public Type Type
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public ParameterLookupKey(string name, Type type) { }

		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		public string get_Name() { }

		[CompilerGenerated]
		public Type get_Type() { }

		public virtual int GetHashCode() { }

	}

	private sealed class ParameterLookupValue
	{
		[CompilerGenerated]
		private string <DuplicateName>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly JsonPropertyInfo <JsonPropertyInfo>k__BackingField; //Field offset: 0x18

		public string DuplicateName
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public JsonPropertyInfo JsonPropertyInfo
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public ParameterLookupValue(JsonPropertyInfo jsonPropertyInfo) { }

		[CompilerGenerated]
		public string get_DuplicateName() { }

		[CompilerGenerated]
		public JsonPropertyInfo get_JsonPropertyInfo() { }

		[CompilerGenerated]
		public void set_DuplicateName(string value) { }

	}

	internal static readonly Type ObjectType; //Field offset: 0x0
	[CompilerGenerated]
	private int <ParameterCount>k__BackingField; //Field offset: 0x10
	internal JsonPropertyDictionary<JsonParameterInfo> ParameterCache; //Field offset: 0x18
	internal JsonPropertyDictionary<JsonPropertyInfo> PropertyCache; //Field offset: 0x20
	internal Func<JsonSerializerContext, JsonPropertyInfo[]> PropInitFunc; //Field offset: 0x28
	[CompilerGenerated]
	private ConstructorDelegate <CreateObject>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private object <CreateObjectWithArgs>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private object <AddMethodDelegate>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private JsonPropertyInfo <DataExtensionProperty>k__BackingField; //Field offset: 0x48
	private JsonTypeInfo _elementTypeInfo; //Field offset: 0x50
	[CompilerGenerated]
	private bool <HasSerialize>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private Type <ElementType>k__BackingField; //Field offset: 0x60
	private JsonTypeInfo _keyTypeInfo; //Field offset: 0x68
	[CompilerGenerated]
	private Type <KeyType>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private JsonSerializerOptions <Options>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private Type <Type>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private JsonPropertyInfo <PropertyInfoForTypeInfo>k__BackingField; //Field offset: 0x88
	private GenericMethodHolder _genericMethods; //Field offset: 0x90
	[CompilerGenerated]
	private Nullable<JsonNumberHandling> <NumberHandling>k__BackingField; //Field offset: 0x98

	internal object AddMethodDelegate
	{
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	internal ConstructorDelegate CreateObject
	{
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	internal object CreateObjectWithArgs
	{
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	internal JsonPropertyInfo DataExtensionProperty
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	internal Type ElementType
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	internal JsonTypeInfo ElementTypeInfo
	{
		internal get { } //Length: 160
		internal set { } //Length: 8
	}

	[Nullable(1)]
	internal GenericMethodHolder GenericMethods
	{
		internal get { } //Length: 64
	}

	internal bool HasSerialize
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 12
	}

	internal Type KeyType
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	internal JsonTypeInfo KeyTypeInfo
	{
		internal get { } //Length: 160
		internal set { } //Length: 8
	}

	internal Nullable<JsonNumberHandling> NumberHandling
	{
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[Nullable(1)]
	internal JsonSerializerOptions Options
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	private int ParameterCount
	{
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[Nullable(1)]
	internal JsonPropertyInfo PropertyInfoForTypeInfo
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[Nullable(1)]
	internal Type Type
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private static JsonTypeInfo() { }

	internal JsonTypeInfo(Type type, JsonSerializerOptions options, bool dummy) { }

	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	internal JsonTypeInfo(Type type, JsonConverter converter, Type runtimeType, JsonSerializerOptions options) { }

	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	internal JsonTypeInfo(Type type, JsonSerializerOptions options) { }

	internal static JsonPropertyInfo AddProperty(MemberInfo memberInfo, Type memberType, Type parentClassType, bool isVirtual, Nullable<JsonNumberHandling> parentTypeNumberHandling, JsonSerializerOptions options) { }

	private void CacheMember(JsonPropertyInfo jsonPropertyInfo, JsonPropertyDictionary<JsonPropertyInfo> propertyCache, ref Dictionary<String, JsonPropertyInfo>& ignoredMembers) { }

	private void CacheMember(Type declaringType, Type memberType, MemberInfo memberInfo, bool isVirtual, Nullable<JsonNumberHandling> typeNumberHandling, ref bool propertyOrderSpecified, ref Dictionary<String, JsonPropertyInfo>& ignoredMembers) { }

	private static JsonParameterInfo CreateConstructorParameter(JsonParameterInfoValues parameterInfo, JsonPropertyInfo jsonPropertyInfo, bool sourceGenMode, JsonSerializerOptions options) { }

	internal static JsonPropertyInfo CreateProperty(Type declaredPropertyType, Type runtimePropertyType, MemberInfo memberInfo, Type parentClassType, bool isVirtual, JsonConverter converter, JsonSerializerOptions options, Nullable<JsonNumberHandling> parentTypeNumberHandling = null, Nullable<JsonIgnoreCondition> ignoreCondition = null) { }

	internal static JsonPropertyInfo CreatePropertyInfoForTypeInfo(Type declaredPropertyType, Type runtimePropertyType, JsonConverter converter, Nullable<JsonNumberHandling> numberHandling, JsonSerializerOptions options) { }

	[CompilerGenerated]
	internal JsonPropertyInfo get_DataExtensionProperty() { }

	[CompilerGenerated]
	internal Type get_ElementType() { }

	internal JsonTypeInfo get_ElementTypeInfo() { }

	internal GenericMethodHolder get_GenericMethods() { }

	[CompilerGenerated]
	internal bool get_HasSerialize() { }

	[CompilerGenerated]
	internal Type get_KeyType() { }

	internal JsonTypeInfo get_KeyTypeInfo() { }

	[CompilerGenerated]
	internal JsonSerializerOptions get_Options() { }

	[CompilerGenerated]
	internal JsonPropertyInfo get_PropertyInfoForTypeInfo() { }

	[CompilerGenerated]
	internal Type get_Type() { }

	private static JsonConverter GetConverter(Type type, Type parentClassType, MemberInfo memberInfo, out Type runtimeType, JsonSerializerOptions options) { }

	private static Nullable<JsonNumberHandling> GetNumberHandlingForType(Type type) { }

	private static JsonParameterInfoValues[] GetParameterInfoArray(ParameterInfo[] parameters) { }

	private void InitializeConstructorParameters(JsonParameterInfoValues[] jsonParameters, bool sourceGenMode = false) { }

	internal void InitializePropCache() { }

	private static bool IsByRefLike(Type type) { }

	private static bool IsInvalidForSerialization(Type type) { }

	private bool IsValidDataExtensionProperty(JsonPropertyInfo jsonPropertyInfo) { }

	private static bool PropertyIsOverridenAndIgnored(string currentMemberName, Type currentMemberType, bool currentMemberIsVirtual, Dictionary<String, JsonPropertyInfo> ignoredMembers) { }

	[CompilerGenerated]
	internal void set_AddMethodDelegate(object value) { }

	[CompilerGenerated]
	internal void set_CreateObject(ConstructorDelegate value) { }

	[CompilerGenerated]
	internal void set_CreateObjectWithArgs(object value) { }

	[CompilerGenerated]
	private void set_DataExtensionProperty(JsonPropertyInfo value) { }

	[CompilerGenerated]
	internal void set_ElementType(Type value) { }

	internal void set_ElementTypeInfo(JsonTypeInfo value) { }

	[CompilerGenerated]
	internal void set_HasSerialize(bool value) { }

	[CompilerGenerated]
	internal void set_KeyType(Type value) { }

	internal void set_KeyTypeInfo(JsonTypeInfo value) { }

	[CompilerGenerated]
	internal void set_NumberHandling(Nullable<JsonNumberHandling> value) { }

	[CompilerGenerated]
	internal void set_Options(JsonSerializerOptions value) { }

	[CompilerGenerated]
	private void set_ParameterCount(int value) { }

	[CompilerGenerated]
	internal void set_PropertyInfoForTypeInfo(JsonPropertyInfo value) { }

	[CompilerGenerated]
	private void set_Type(Type value) { }

	private void ValidateAndAssignDataExtensionProperty(JsonPropertyInfo jsonPropertyInfo) { }

	private static void ValidateType(Type type, Type parentClassType, MemberInfo memberInfo, JsonSerializerOptions options) { }

}

