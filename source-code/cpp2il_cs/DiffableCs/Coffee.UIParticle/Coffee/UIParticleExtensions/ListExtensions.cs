namespace Coffee.UIParticleExtensions;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class ListExtensions
{

	[Extension]
	public static bool AnyFast(List<T> self) { }

	[Extension]
	public static bool AnyFast(List<T> self, Predicate<T> predicate) { }

	[Extension]
	public static int CountFast(List<Boolean> self) { }

	[Extension]
	public static bool SequenceEqualFast(List<Boolean> self, List<Boolean> value) { }

}

