namespace System.Text.Json.Serialization.Converters;

internal sealed class FSharpMapConverter : DictionaryDefaultConverter<TMap, TKey, TValue>
{
	private readonly Func<IEnumerable`1<Tuple`2<TKey, TValue>>, TMap> _mapConstructor; //Field offset: 0x0

	internal virtual bool CanHaveIdMetadata
	{
		internal get { } //Length: 8
	}

	[RequiresUnreferencedCode("Uses Reflection to access FSharp.Core components at runtime.")]
	public FSharpMapConverter`3() { }

	internal virtual bool get_CanHaveIdMetadata() { }

}

