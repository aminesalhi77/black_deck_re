namespace System.Text.Json.Serialization.Converters;

internal sealed class FSharpListConverter : IEnumerableDefaultConverter<TList, TElement>
{
	private readonly Func<IEnumerable`1<TElement>, TList> _listConstructor; //Field offset: 0x0

	[RequiresUnreferencedCode("Uses Reflection to access FSharp.Core components at runtime.")]
	public FSharpListConverter`2() { }

}

