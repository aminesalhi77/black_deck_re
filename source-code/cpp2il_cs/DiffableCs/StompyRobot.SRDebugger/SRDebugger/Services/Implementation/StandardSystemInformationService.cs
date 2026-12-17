namespace SRDebugger.Services.Implementation;

[Nullable(0)]
[NullableContext(1)]
[Service(typeof(ISystemInformationService))]
public class StandardSystemInformationService : ISystemInformationService
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<Object> <>9__6_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<Object> <>9__6_1; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<Object> <>9__6_2; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<Object> <>9__6_3; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<Object> <>9__6_4; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<Object> <>9__6_5; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<Object> <>9__6_6; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<Object> <>9__6_7; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<Object> <>9__6_8; //Field offset: 0x48

		private static <>c() { }

		public <>c() { }

		internal object <CreateDefaultSet>b__6_0() { }

		internal object <CreateDefaultSet>b__6_1() { }

		internal object <CreateDefaultSet>b__6_2() { }

		internal object <CreateDefaultSet>b__6_3() { }

		internal object <CreateDefaultSet>b__6_4() { }

		internal object <CreateDefaultSet>b__6_5() { }

		internal object <CreateDefaultSet>b__6_6() { }

		internal object <CreateDefaultSet>b__6_7() { }

		internal object <CreateDefaultSet>b__6_8() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		[Nullable(0)]
		public InfoEntry info; //Field offset: 0x10

		public <>c__DisplayClass4_0() { }

		[NullableContext(0)]
		internal bool <Add>b__0(InfoEntry p) { }

	}

	private readonly Dictionary<String, IList`1<InfoEntry>> _info; //Field offset: 0x10

	public StandardSystemInformationService() { }

	public override void Add(InfoEntry info, string category = "Default") { }

	private void CreateDefaultSet() { }

	public override Dictionary<String, Dictionary`2<String, Object>> CreateReport(bool includePrivate = false) { }

	public override IEnumerable<String> GetCategories() { }

	private static string GetCloudManifestPrettyName(string name) { }

	public override IList<InfoEntry> GetInfo(string category) { }

}

