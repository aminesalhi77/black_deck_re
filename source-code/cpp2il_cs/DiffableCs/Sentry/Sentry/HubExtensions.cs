namespace Sentry;

[EditorBrowsable(EditorBrowsableState::Never (1))]
[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class HubExtensions
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		[Nullable(0)]
		public Breadcrumb breadcrumb; //Field offset: 0x10
		[Nullable(0)]
		public SentryHint hint; //Field offset: 0x18

		public <>c__DisplayClass6_0() { }

		internal void <AddBreadcrumb>b__0(Scope s) { }

	}


	[Extension]
	public static void AddBreadcrumb(IHub hub, string message, string category = null, string type = null, IDictionary<String, String> data = null, BreadcrumbLevel level = 0) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Extension]
	[NullableContext(2)]
	public static void AddBreadcrumb(IHub hub, ISystemClock clock, string message, string category = null, string type = null, IDictionary<String, String> data = null, BreadcrumbLevel level = 0) { }

	[Extension]
	public static void AddBreadcrumb(IHub hub, Breadcrumb breadcrumb, SentryHint hint = null) { }

	[Extension]
	internal static SentryId CaptureExceptionInternal(IHub hub, Exception ex) { }

	[Extension]
	public static ITransactionTracer StartTransaction(IHub hub, ITransactionContext context) { }

	[Extension]
	public static ITransactionTracer StartTransaction(IHub hub, string name, string operation) { }

}

