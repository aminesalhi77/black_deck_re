namespace Cysharp.Threading.Tasks;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class EnumerableAsyncExtensions
{

	[Extension]
	[NullableContext(2)]
	public static IEnumerable<UniTask`1<TR>> Select(IEnumerable<T> source, Func<T, UniTask`1<TR>> selector) { }

}

