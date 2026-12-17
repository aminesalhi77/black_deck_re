namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureDungeonsConfigProvider : IFeatureDungeonsConfigProvider
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IConfigDungeonChapter, Boolean> <>9__6_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IConfigDungeonChapter, Boolean> <>9__7_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IConfigDungeonChapter, Boolean> <>9__8_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <GetChapterFactions>b__8_0(IConfigDungeonChapter d) { }

		[NullableContext(0)]
		internal bool <GetChapterFactionsAll>b__7_0(IConfigDungeonChapter d) { }

		[NullableContext(0)]
		internal bool <GetChaptersForMap>b__6_0(IConfigDungeonChapter d) { }

	}

	private readonly IConfig _config; //Field offset: 0x10
	[Nullable(2)]
	private IConfigDungeonChapter _dungeonFactionsAll; //Field offset: 0x18
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private List<IConfigDungeonChapter> _chaptersForMap; //Field offset: 0x20
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private List<IConfigDungeonChapter> _chapterFactions; //Field offset: 0x28

	public FeatureDungeonsConfigProvider(IConfig config) { }

	public override IReadOnlyList<IConfigDungeonChapter> GetChapterFactions() { }

	public override IConfigDungeonChapter GetChapterFactionsAll() { }

	public override IReadOnlyList<IConfigDungeonChapter> GetChaptersAll() { }

	public override IReadOnlyList<IConfigDungeonChapter> GetChaptersForMap() { }

}

