namespace UnityEngine.Localization.Tables;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class StringTable : DetailedLocalizationTable<StringTableEntry>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<Char, Char> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal char <GenerateCharacterSet>b__0_0(char c) { }

	}


	public StringTable() { }

	internal IEnumerable<Char> CollectLiteralCharacters() { }

	public virtual StringTableEntry CreateTableEntry() { }

	public string GenerateCharacterSet() { }

}

