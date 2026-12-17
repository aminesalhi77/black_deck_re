namespace Cysharp.Threading.Tasks.Internal;

internal static class RuntimeHelpersAbstraction
{
	private static class WellKnownNoReferenceContainsType
	{
		public static readonly bool IsWellKnownType; //Field offset: 0x0

		private static WellKnownNoReferenceContainsType`1() { }

	}


	[NullableContext(2)]
	public static bool IsWellKnownNoReferenceContainsType() { }

	[NullableContext(1)]
	private static bool WellKnownNoReferenceContainsTypeInitialize(Type t) { }

}

