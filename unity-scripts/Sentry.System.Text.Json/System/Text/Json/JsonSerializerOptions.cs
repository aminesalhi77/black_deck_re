using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Encodings.Web;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace System.Text.Json;

internal sealed class JsonSerializerOptions
{
	internal static class TrackedOptionsInstances
	{
		public static ConditionalWeakTable<JsonSerializerOptions?, object?>? All { get; }
	}

	private static Dictionary<Type?, JsonConverter?>? s_defaultSimpleConverters;

	private static JsonConverter?[]? s_defaultFactoryConverters;

	private readonly ConcurrentDictionary<Type?, JsonConverter?>? _converters;

	[CompilerGenerated]
	private readonly IList<JsonConverter?>? Converters__BackingField;

	internal static readonly JsonSerializerOptions? s_defaultOptions;

	private readonly ConcurrentDictionary<Type?, JsonTypeInfo?>? _classes;

	internal JsonSerializerContext? _context;

	private Func<Type?, JsonSerializerOptions?, JsonTypeInfo?>? _typeInfoCreationFunc;

	private MemberAccessor? _memberAccessorStrategy;

	private JsonNamingPolicy? _dictionaryKeyPolicy;

	private JsonNamingPolicy? _jsonPropertyNamingPolicy;

	private ReferenceHandler? _referenceHandler;

	private JavaScriptEncoder? _encoder;

	private JsonIgnoreCondition _defaultIgnoreCondition;

	private JsonNumberHandling _numberHandling;

	private int _defaultBufferSize;

	private bool _haveTypesBeenCreated;

	private bool _ignoreNullValues;

	private bool _ignoreReadOnlyProperties;

	private bool _ignoreReadonlyFields;

	private bool _includeFields;

	private bool _propertyNameCaseInsensitive;

	private bool _writeIndented;

	internal ReferenceHandlingStrategy ReferenceHandlingStrategy;

	public IList<JsonConverter> Converters
	{
		[CompilerGenerated]
		get
		{
			return Converters__BackingField;
		}
	}

	private JsonTypeInfo? _lastClass { get; set; }

	public int DefaultBufferSize => 0;

	public JavaScriptEncoder? Encoder => null;

	public JsonNamingPolicy? DictionaryKeyPolicy => null;

	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("JsonSerializerOptions.IgnoreNullValues is obsolete. To ignore null values when serializing, set DefaultIgnoreCondition to JsonIgnoreCondition.WhenWritingNull.", DiagnosticId = "SYSLIB0020", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
	public bool IgnoreNullValues => false;

	public JsonIgnoreCondition DefaultIgnoreCondition
	{
		get
		{
			return JsonIgnoreCondition.Never;
		}
		set
		{
		}
	}

	public JsonNumberHandling NumberHandling => JsonNumberHandling.Strict;

	public bool IgnoreReadOnlyProperties
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool IgnoreReadOnlyFields
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool IncludeFields
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	internal int EffectiveMaxDepth { get; }

	public JsonNamingPolicy? PropertyNamingPolicy => null;

	public bool PropertyNameCaseInsensitive => false;

	public bool WriteIndented
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public ReferenceHandler? ReferenceHandler
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal MemberAccessor MemberAccessorStrategy => null;

	internal bool IsInitializedForReflectionSerializer { get; set; }

	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	private void RootBuiltInConverters()
	{
	}

	private static Dictionary<Type?, JsonConverter?>? GetDefaultSimpleConverters()
	{
		return null;
	}

	internal JsonConverter? DetermineConverter(Type? parentClassType, Type? runtimePropertyType, MemberInfo? memberInfo)
	{
		return null;
	}

	internal JsonConverter? GetConverterInternal(Type? typeToConvert)
	{
		return null;
	}

	private JsonConverter? GetConverterFromAttribute(JsonConverterAttribute? converterAttribute, Type? typeToConvert, Type? classTypeAttributeIsOn, MemberInfo? memberInfo)
	{
		return null;
	}

	internal bool TryGetDefaultSimpleConverter(Type? typeToConvert, [NotNullWhen(true)] out JsonConverter? converter)
	{
		converter = null;
		return false;
	}

	private static Attribute? GetAttributeThatCanHaveMultiple(Type? classType, Type? attributeType, MemberInfo? memberInfo)
	{
		return null;
	}

	internal static Attribute? GetAttributeThatCanHaveMultiple(Type? classType, Type? attributeType)
	{
		return null;
	}

	private static Attribute? GetAttributeThatCanHaveMultiple(Type? attributeType, Type? classType, MemberInfo? memberInfo, object?[]? attributes)
	{
		return null;
	}

	private static void TrackOptionsInstance(JsonSerializerOptions? options)
	{
	}

	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	internal void InitializeForReflectionSerializer()
	{
	}

	internal JsonTypeInfo? GetOrAddClass(Type? type)
	{
		return null;
	}

	internal JsonTypeInfo? GetClassFromContextOrCreate(Type? type)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal JsonTypeInfo? GetOrAddClassForRootType(Type? type)
	{
		return null;
	}

	internal bool TryGetClass(Type? type, [NotNullWhen(true)] out JsonTypeInfo? jsonTypeInfo)
	{
		jsonTypeInfo = null;
		return false;
	}

	internal bool TypeIsCached(Type? type)
	{
		return false;
	}

	internal JsonWriterOptions GetWriterOptions()
	{
		return default;
	}

	internal void VerifyMutable()
	{
	}
}
