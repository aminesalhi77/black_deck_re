using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization.Metadata;

[EditorBrowsable(EditorBrowsableState.Never)]
internal abstract class JsonTypeInfo<T> : JsonTypeInfo
{
	private Action<Utf8JsonWriter, T> _serialize;

	public Action<Utf8JsonWriter, T>? SerializeHandler
	{
		get
		{
			return null;
		}
		private protected set
		{
		}
	}

	internal JsonTypeInfo(Type type, JsonSerializerOptions options)
		: base(null, null, dummy: false)
	{
	}
}
[DebuggerDisplay("ConverterStrategy.{ConverterStrategy}, {Type.Name}")]
internal class JsonTypeInfo
{
	internal delegate object? ConstructorDelegate();

	private sealed class ParameterLookupKey
	{
		public string? Name { get; }

		public Type? Type { get; }

		public ParameterLookupKey(string? name, Type? type)
		{
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public override bool Equals([NotNullWhen(true)] object? obj)
		{
			return false;
		}
	}

	private sealed class ParameterLookupValue
	{
		public string? DuplicateName { get; set; }

		public JsonPropertyInfo? JsonPropertyInfo { get; }

		public ParameterLookupValue(JsonPropertyInfo? jsonPropertyInfo)
		{
		}
	}

	internal static readonly Type? ObjectType;

	internal JsonPropertyDictionary<JsonParameterInfo?>? ParameterCache;

	internal JsonPropertyDictionary<JsonPropertyInfo?>? PropertyCache;

	internal Func<JsonSerializerContext?, JsonPropertyInfo?[]?>? PropInitFunc;

	private JsonTypeInfo? _elementTypeInfo;

	private JsonTypeInfo? _keyTypeInfo;

	[CompilerGenerated]
	private JsonSerializerOptions? Options__BackingField;

	[CompilerGenerated]
	private Type? Type__BackingField;

	[CompilerGenerated]
	private JsonPropertyInfo? PropertyInfoForTypeInfo__BackingField;

	private GenericMethodHolder? _genericMethods;

	private int ParameterCount { set; }

	internal ConstructorDelegate? CreateObject { set; }

	internal object? CreateObjectWithArgs { set; }

	internal object? AddMethodDelegate { set; }

	internal JsonPropertyInfo? DataExtensionProperty { get; private set; }

	internal bool HasSerialize { get; set; }

	internal JsonTypeInfo? ElementTypeInfo
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal Type? ElementType { get; set; }

	internal JsonTypeInfo? KeyTypeInfo
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal Type? KeyType { get; set; }

	internal JsonSerializerOptions Options
	{
		[CompilerGenerated]
		get
		{
			return Options__BackingField;
		}
		[CompilerGenerated]
		set
		{
			Options__BackingField = value;
		}
	}

	internal Type Type
	{
		[CompilerGenerated]
		get
		{
			return Type__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			Type__BackingField = value;
		}
	}

	internal JsonPropertyInfo PropertyInfoForTypeInfo
	{
		[CompilerGenerated]
		get
		{
			return PropertyInfoForTypeInfo__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PropertyInfoForTypeInfo__BackingField = value;
		}
	}

	internal GenericMethodHolder GenericMethods => null;

	internal JsonNumberHandling? NumberHandling { set; }

	internal static JsonPropertyInfo? AddProperty(MemberInfo? memberInfo, Type? memberType, Type? parentClassType, bool isVirtual, JsonNumberHandling? parentTypeNumberHandling, JsonSerializerOptions? options)
	{
		return null;
	}

	internal static JsonPropertyInfo? CreateProperty(Type? declaredPropertyType, Type? runtimePropertyType, MemberInfo? memberInfo, Type? parentClassType, bool isVirtual, JsonConverter? converter, JsonSerializerOptions? options, JsonNumberHandling? parentTypeNumberHandling = null, JsonIgnoreCondition? ignoreCondition = null)
	{
		return null;
	}

	internal static JsonPropertyInfo? CreatePropertyInfoForTypeInfo(Type? declaredPropertyType, Type? runtimePropertyType, JsonConverter? converter, JsonNumberHandling? numberHandling, JsonSerializerOptions? options)
	{
		return null;
	}

	internal void InitializePropCache()
	{
	}

	internal JsonTypeInfo(Type? type, JsonSerializerOptions? options, bool dummy)
	{
	}

	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	internal JsonTypeInfo(Type? type, JsonSerializerOptions? options)
	{
	}

	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	internal JsonTypeInfo(Type? type, JsonConverter? converter, Type? runtimeType, JsonSerializerOptions? options)
	{
	}

	private void CacheMember(Type? declaringType, Type? memberType, MemberInfo? memberInfo, bool isVirtual, JsonNumberHandling? typeNumberHandling, ref bool propertyOrderSpecified, ref Dictionary<string?, JsonPropertyInfo?>? ignoredMembers)
	{
	}

	private void CacheMember(JsonPropertyInfo? jsonPropertyInfo, JsonPropertyDictionary<JsonPropertyInfo?>? propertyCache, ref Dictionary<string?, JsonPropertyInfo?>? ignoredMembers)
	{
	}

	private void InitializeConstructorParameters(JsonParameterInfoValues?[]? jsonParameters, bool sourceGenMode = false)
	{
	}

	private static JsonParameterInfoValues?[]? GetParameterInfoArray(ParameterInfo?[]? parameters)
	{
		return null;
	}

	private static bool PropertyIsOverridenAndIgnored(string? currentMemberName, Type? currentMemberType, bool currentMemberIsVirtual, Dictionary<string?, JsonPropertyInfo?>? ignoredMembers)
	{
		return false;
	}

	private void ValidateAndAssignDataExtensionProperty(JsonPropertyInfo? jsonPropertyInfo)
	{
	}

	private bool IsValidDataExtensionProperty(JsonPropertyInfo? jsonPropertyInfo)
	{
		return false;
	}

	private static JsonParameterInfo? CreateConstructorParameter(JsonParameterInfoValues? parameterInfo, JsonPropertyInfo? jsonPropertyInfo, bool sourceGenMode, JsonSerializerOptions? options)
	{
		return null;
	}

	private static JsonConverter? GetConverter(Type? type, Type? parentClassType, MemberInfo? memberInfo, out Type? runtimeType, JsonSerializerOptions? options)
	{
		runtimeType = null;
		return null;
	}

	private static void ValidateType(Type? type, Type? parentClassType, MemberInfo? memberInfo, JsonSerializerOptions? options)
	{
	}

	private static bool IsInvalidForSerialization(Type? type)
	{
		return false;
	}

	private static bool IsByRefLike(Type? type)
	{
		return false;
	}

	private static JsonNumberHandling? GetNumberHandlingForType(Type? type)
	{
		return null;
	}
}
