namespace Helpshift;

[Nullable(0)]
[NullableContext(1)]
public class HelpshiftLoginEventProxy : AndroidJavaProxy
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, Object>, String> <>9__3_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, Object>, String> <>9__3_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <onLoginFailure>b__3_0(KeyValuePair<String, Object> kvp) { }

		[NullableContext(0)]
		internal string <onLoginFailure>b__3_1(KeyValuePair<String, Object> kvp) { }

	}

	private IHelpshiftUserLoginEventListener helpshiftUserLoginEventListener; //Field offset: 0x20

	public HelpshiftLoginEventProxy(IHelpshiftUserLoginEventListener helpshiftUserLoginEventListener) { }

	private void onLoginFailure(string reason, string error) { }

	private void onLoginSuccess() { }

}

