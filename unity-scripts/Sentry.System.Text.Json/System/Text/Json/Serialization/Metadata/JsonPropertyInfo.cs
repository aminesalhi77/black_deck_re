using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization.Metadata;

[EditorBrowsable(EditorBrowsableState.Never)]
[DebuggerDisplay("MemberInfo={MemberInfo}")]
internal abstract class JsonPropertyInfo
{
	internal static readonly JsonPropertyInfo s_missingProperty;

	private JsonTypeInfo _runtimeTypeInfo;

	internal ConverterStrategy ConverterStrategy;

	[CompilerGenerated]
	private MemberInfo MemberInfo__BackingField;

	[CompilerGenerated]
	private Type RuntimePropertyType__BackingField;

	[CompilerGenerated]
	private string ClrName__BackingField;

	internal abstract JsonConverter ConverterBase { get; set; }

	internal Type DeclaredPropertyType { get; set; }

	internal bool HasGetter { get; set; }

	internal bool HasSetter { get; set; }

	internal bool IgnoreDefaultValuesOnRead { get; private set; }

	internal bool IgnoreDefaultValuesOnWrite { get; private set; }

	internal bool IsForTypeInfo { get; set; }

	internal string NameAsString { get; set; }

	internal byte[] NameAsUtf8Bytes { get; set; }

	internal byte[] EscapedNameSection { get; set; }

	internal JsonSerializerOptions Options { get; set; }

	internal int Order { get; set; }

	internal Type DeclaringType { get; set; }

	internal MemberInfo? MemberInfo
	{
		[CompilerGenerated]
		get
		{
			return MemberInfo__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MemberInfo__BackingField = value;
		}
	}

	internal JsonTypeInfo RuntimeTypeInfo
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal Type? RuntimePropertyType
	{
		[CompilerGenerated]
		get
		{
			return RuntimePropertyType__BackingField;
		}
		[CompilerGenerated]
		set
		{
			RuntimePropertyType__BackingField = value;
		}
	}

	internal bool ShouldSerialize { get; set; }

	internal bool ShouldDeserialize { set; }

	internal bool IsIgnored { get; set; }

	internal bool SrcGen_HasJsonInclude { get; }

	internal bool SrcGen_IsExtensionData { get; }

	internal bool SrcGen_IsPublic { get; }

	internal JsonNumberHandling? NumberHandling { get; set; }

	internal bool PropertyTypeCanBeNull { get; set; }

	internal MemberTypes MemberType { get; set; }

	internal string? ClrName
	{
		[CompilerGenerated]
		get
		{
			return ClrName__BackingField;
		}
		[CompilerGenerated]
		set
		{
			ClrName__BackingField = value;
		}
	}

	internal bool IsVirtual { get; set; }

	internal abstract object? DefaultValue { get; }

	internal JsonPropertyInfo()
	{
	}

	internal static JsonPropertyInfo GetPropertyPlaceholder()
	{
		return null;
	}

	internal static JsonPropertyInfo CreateIgnoredPropertyPlaceholder(MemberInfo memberInfo, Type memberType, bool isVirtual, JsonSerializerOptions options)
	{
		return null;
	}

	internal virtual void GetPolicies(JsonIgnoreCondition? ignoreCondition, JsonNumberHandling? declaringTypeNumberHandling)
	{
	}

	private void DeterminePropertyName()
	{
	}

	internal void DetermineSerializationCapabilities(JsonIgnoreCondition? ignoreCondition)
	{
	}

	internal void DetermineIgnoreCondition(JsonIgnoreCondition? ignoreCondition)
	{
	}

	internal void DetermineNumberHandlingForTypeInfo(JsonNumberHandling? numberHandling)
	{
	}

	internal void DetermineNumberHandlingForProperty(JsonNumberHandling? propertyNumberHandling, JsonNumberHandling? declaringTypeNumberHandling)
	{
	}

	private bool NumberHandingIsApplicable()
	{
		return false;
	}

	internal static TAttribute GetAttribute<TAttribute>(MemberInfo memberInfo) where TAttribute : notnull, Attribute
	{
		return null;
	}

	internal abstract bool GetMemberAndWriteJson(object obj, ref WriteStack state, Utf8JsonWriter writer);

	internal abstract bool GetMemberAndWriteJsonExtensionData(object obj, ref WriteStack state, Utf8JsonWriter writer);

	internal virtual void Initialize(Type parentClassType, Type declaredPropertyType, Type runtimePropertyType, ConverterStrategy runtimeClassType, MemberInfo memberInfo, bool isVirtual, JsonConverter converter, JsonIgnoreCondition? ignoreCondition, JsonNumberHandling? parentTypeNumberHandling, JsonSerializerOptions options)
	{
	}

	internal abstract void InitializeForTypeInfo(Type declaredType, JsonTypeInfo runtimeTypeInfo, JsonConverter converter, JsonSerializerOptions options);
}
internal sealed class JsonPropertyInfo<T> : JsonPropertyInfo
{
	private bool _converterIsExternalAndPolymorphic;

	private bool _propertyTypeEqualsTypeToConvert;

	internal Func<object, T> Get { get; set; }

	internal Action<object, T> Set { set; }

	internal override object DefaultValue => null;

	public JsonConverter<T> Converter { get; internal set; }

	internal override JsonConverter ConverterBase
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal override void Initialize(Type parentClassType, Type declaredPropertyType, Type runtimePropertyType, ConverterStrategy runtimeClassType, MemberInfo memberInfo, bool isVirtual, JsonConverter converter, JsonIgnoreCondition? ignoreCondition, JsonNumberHandling? parentTypeNumberHandling, JsonSerializerOptions options)
	{
	}

	internal override void InitializeForTypeInfo(Type declaredType, JsonTypeInfo runtimeTypeInfo, JsonConverter converter, JsonSerializerOptions options)
	{
	}

	internal override bool GetMemberAndWriteJson(object obj, ref WriteStack state, Utf8JsonWriter writer)
	{
		return false;
	}

	internal override bool GetMemberAndWriteJsonExtensionData(object obj, ref WriteStack state, Utf8JsonWriter writer)
	{
		return false;
	}
}
