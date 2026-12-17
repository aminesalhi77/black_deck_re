using System.Collections.Generic;
using System.Diagnostics;
using System.Text.Json.Serialization;

namespace System.Text.Json;

[DebuggerDisplay("Path:{JsonPath()} Current: ConverterStrategy.{Current.JsonTypeInfo.PropertyInfoForTypeInfo.ConverterStrategy}, {Current.JsonTypeInfo.Type.Name}")]
internal struct ReadStack
{
	internal static readonly char[] SpecialCharacters;

	public ReadStackFrame Current;

	private ReadStackFrame[] _stack;

	private int _count;

	private int _continuationCount;

	private List<ArgumentState> _ctorArgStateCache;

	public long BytesConsumed;

	public bool ReadAhead;

	public ReferenceResolver ReferenceResolver;

	public bool SupportContinuation;

	public bool UseFastPath;
}
