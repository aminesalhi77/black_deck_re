namespace Spine;

[Extension]
public static class HashSetExtensions
{

	[Extension]
	[NullableContext(1)]
	public static bool AddAll(HashSet<T> set, T[] addSet) { }

}

