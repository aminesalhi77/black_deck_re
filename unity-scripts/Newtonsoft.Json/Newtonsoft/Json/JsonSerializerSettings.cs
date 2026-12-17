using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.Serialization;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json;

public class JsonSerializerSettings
{
	internal const ReferenceLoopHandling DefaultReferenceLoopHandling = ReferenceLoopHandling.Error;

	internal const MissingMemberHandling DefaultMissingMemberHandling = MissingMemberHandling.Ignore;

	internal const NullValueHandling DefaultNullValueHandling = NullValueHandling.Include;

	internal const DefaultValueHandling DefaultDefaultValueHandling = DefaultValueHandling.Include;

	internal const ObjectCreationHandling DefaultObjectCreationHandling = ObjectCreationHandling.Auto;

	internal const PreserveReferencesHandling DefaultPreserveReferencesHandling = PreserveReferencesHandling.None;

	internal const ConstructorHandling DefaultConstructorHandling = ConstructorHandling.Default;

	internal const TypeNameHandling DefaultTypeNameHandling = TypeNameHandling.None;

	internal const MetadataPropertyHandling DefaultMetadataPropertyHandling = MetadataPropertyHandling.Default;

	internal static readonly StreamingContext DefaultContext;

	internal const Formatting DefaultFormatting = Formatting.None;

	internal const DateFormatHandling DefaultDateFormatHandling = DateFormatHandling.IsoDateFormat;

	internal const DateTimeZoneHandling DefaultDateTimeZoneHandling = DateTimeZoneHandling.RoundtripKind;

	internal const DateParseHandling DefaultDateParseHandling = DateParseHandling.DateTime;

	internal const FloatParseHandling DefaultFloatParseHandling = FloatParseHandling.Double;

	internal const FloatFormatHandling DefaultFloatFormatHandling = FloatFormatHandling.String;

	internal const StringEscapeHandling DefaultStringEscapeHandling = StringEscapeHandling.Default;

	internal const TypeNameAssemblyFormatHandling DefaultTypeNameAssemblyFormatHandling = TypeNameAssemblyFormatHandling.Simple;

	internal static readonly CultureInfo DefaultCulture;

	internal const bool DefaultCheckAdditionalContent = false;

	internal const string DefaultDateFormatString = "yyyy'-'MM'-'dd'T'HH':'mm':'ss.FFFFFFFK";

	internal const int DefaultMaxDepth = 64;

	internal Formatting? _formatting;

	internal DateFormatHandling? _dateFormatHandling;

	internal DateTimeZoneHandling? _dateTimeZoneHandling;

	internal DateParseHandling? _dateParseHandling;

	internal FloatFormatHandling? _floatFormatHandling;

	internal FloatParseHandling? _floatParseHandling;

	internal StringEscapeHandling? _stringEscapeHandling;

	internal CultureInfo? _culture;

	internal bool? _checkAdditionalContent;

	internal int? _maxDepth;

	internal bool _maxDepthSet;

	internal string? _dateFormatString;

	internal bool _dateFormatStringSet;

	internal TypeNameAssemblyFormatHandling? _typeNameAssemblyFormatHandling;

	internal DefaultValueHandling? _defaultValueHandling;

	internal PreserveReferencesHandling? _preserveReferencesHandling;

	internal NullValueHandling? _nullValueHandling;

	internal ObjectCreationHandling? _objectCreationHandling;

	internal MissingMemberHandling? _missingMemberHandling;

	internal ReferenceLoopHandling? _referenceLoopHandling;

	internal StreamingContext? _context;

	internal ConstructorHandling? _constructorHandling;

	internal TypeNameHandling? _typeNameHandling;

	internal MetadataPropertyHandling? _metadataPropertyHandling;

	public ReferenceLoopHandling ReferenceLoopHandling
	{
		get
		{
			return ReferenceLoopHandling.Error;
		}
		set
		{
		}
	}

	public MissingMemberHandling MissingMemberHandling => MissingMemberHandling.Ignore;

	public ObjectCreationHandling ObjectCreationHandling
	{
		get
		{
			return ObjectCreationHandling.Auto;
		}
		set
		{
		}
	}

	public NullValueHandling NullValueHandling
	{
		get
		{
			return NullValueHandling.Include;
		}
		set
		{
		}
	}

	public DefaultValueHandling DefaultValueHandling
	{
		get
		{
			return DefaultValueHandling.Include;
		}
		set
		{
		}
	}

	public IList<JsonConverter> Converters { get; set; }

	public PreserveReferencesHandling PreserveReferencesHandling
	{
		get
		{
			return PreserveReferencesHandling.None;
		}
		set
		{
		}
	}

	public TypeNameHandling TypeNameHandling => TypeNameHandling.None;

	public MetadataPropertyHandling MetadataPropertyHandling => MetadataPropertyHandling.Default;

	public TypeNameAssemblyFormatHandling TypeNameAssemblyFormatHandling => TypeNameAssemblyFormatHandling.Simple;

	public ConstructorHandling ConstructorHandling
	{
		get
		{
			return ConstructorHandling.Default;
		}
		set
		{
		}
	}

	public IContractResolver? ContractResolver { get; set; }

	public IEqualityComparer? EqualityComparer { get; }

	public Func<IReferenceResolver?>? ReferenceResolverProvider { get; }

	public ITraceWriter? TraceWriter { get; }

	public ISerializationBinder? SerializationBinder { get; }

	public EventHandler<ErrorEventArgs>? Error { get; }

	public StreamingContext Context => default;

	public Formatting Formatting
	{
		set
		{
		}
	}

	public DateFormatHandling DateFormatHandling
	{
		set
		{
		}
	}

	public DateTimeZoneHandling DateTimeZoneHandling
	{
		set
		{
		}
	}

	public DateParseHandling DateParseHandling
	{
		set
		{
		}
	}

	public StringEscapeHandling StringEscapeHandling
	{
		set
		{
		}
	}

	public CultureInfo Culture
	{
		set
		{
		}
	}

	public bool CheckAdditionalContent => false;

	static JsonSerializerSettings()
	{
	}

	[DebuggerStepThrough]
	public JsonSerializerSettings()
	{
	}
}
