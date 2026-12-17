using System;
using System.Collections.Generic;

namespace Cysharp.Threading.Tasks;

public static class EnumerableAsyncExtensions
{
	public static IEnumerable<UniTask<TR?>>? Select<T, TR>(this IEnumerable<T> source, Func<T, UniTask<TR>> selector)
	{
		return null;
	}
}
