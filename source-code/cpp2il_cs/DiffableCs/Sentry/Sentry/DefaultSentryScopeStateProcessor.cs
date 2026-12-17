namespace Sentry;

public class DefaultSentryScopeStateProcessor : ISentryScopeStateProcessor
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<String, String>, Boolean> <>9__1_0; //Field offset: 0x8
		public static Func<KeyValuePair`2<String, Object>, Boolean> <>9__1_1; //Field offset: 0x10
		public static Func<KeyValuePair`2<String, Object>, KeyValuePair`2<String, String>> <>9__1_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool <Apply>b__1_0(KeyValuePair<String, String> kv) { }

		internal bool <Apply>b__1_1(KeyValuePair<String, Object> kv) { }

		internal KeyValuePair<String, String> <Apply>b__1_2(KeyValuePair<String, Object> k) { }

	}

	[Nullable(1)]
	private static readonly Char[] TrimFilter; //Field offset: 0x0

	private static DefaultSentryScopeStateProcessor() { }

	public DefaultSentryScopeStateProcessor() { }

	[NullableContext(1)]
	public override void Apply(Scope scope, object state) { }

}

