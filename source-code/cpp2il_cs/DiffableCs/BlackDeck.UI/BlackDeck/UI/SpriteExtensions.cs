namespace BlackDeck.UI;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class SpriteExtensions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<ResourceType, SpriteData> <>9__0_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<String, SpriteData> <>9__1_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal SpriteData <ToSprites>b__0_0(ResourceType resource) { }

		[NullableContext(0)]
		internal SpriteData <ToSprites>b__1_0(string spriteName) { }

	}


	[Extension]
	public static List<SpriteData> ToSprites(IReadOnlyList<ResourceType> resources) { }

	[Extension]
	public static List<SpriteData> ToSprites(IReadOnlyList<String> spriteNames) { }

}

