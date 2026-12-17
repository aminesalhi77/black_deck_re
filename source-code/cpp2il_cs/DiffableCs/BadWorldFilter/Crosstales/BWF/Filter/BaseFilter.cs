namespace Crosstales.BWF.Filter;

[Nullable(0)]
[NullableContext(1)]
public abstract class BaseFilter : IFilter
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, Source>, String> <>9__5_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, Source>, Source> <>9__5_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <get_Sources>b__5_0(KeyValuePair<String, Source> x) { }

		[NullableContext(0)]
		internal Source <get_Sources>b__5_1(KeyValuePair<String, Source> y) { }

	}

	public bool DisableOrdering; //Field offset: 0x10
	protected readonly Dictionary<String, Source> sources; //Field offset: 0x18
	protected readonly List<String> getAllResult; //Field offset: 0x20

	public abstract bool isReady
	{
		 get { } //Length: 0
	}

	public override List<Source> Sources
	{
		 get { } //Length: 576
	}

	public BaseFilter(bool disableOrdering) { }

	public abstract bool Contains(string text, String[] sourceNames) { }

	public abstract bool get_isReady() { }

	public override List<Source> get_Sources() { }

	public abstract List<String> GetAll(string text, String[] sourceNames) { }

	protected static void logContains() { }

	protected static void logFilterNotReady() { }

	protected static void logGetAll() { }

	protected static void logReplaceAll() { }

	protected static void logResourceNotFound(string res) { }

	public override string Mark(string text, bool replace = false, string prefix = "<b><color=red>", string postfix = "</color></b>", String[] sourceNames) { }

	public abstract string ReplaceAll(string text, bool markOnly = false, string prefix = "", string postfix = "", String[] sourceNames) { }

	public override string Unmark(string text, string prefix = "<b><color=red>", string postfix = "</color></b>") { }

}

