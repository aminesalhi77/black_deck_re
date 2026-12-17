namespace System.Text.Json.Serialization.Converters;

internal sealed class FSharpSetConverter : IEnumerableDefaultConverter<TSet, TElement>
{
	private readonly Func<IEnumerable`1<TElement>, TSet> _setConstructor; //Field offset: 0x0

	[RequiresUnreferencedCode("Uses Reflection to access FSharp.Core components at runtime.")]
	public FSharpSetConverter`2() { }

}

