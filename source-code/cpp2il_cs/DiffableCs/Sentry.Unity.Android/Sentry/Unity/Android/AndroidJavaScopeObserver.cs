namespace Sentry.Unity.Android;

[Nullable(0)]
[NullableContext(1)]
internal class AndroidJavaScopeObserver : ScopeObserver
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		[Nullable(0)]
		public AndroidJavaScopeObserver <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public Breadcrumb breadcrumb; //Field offset: 0x18

		public <>c__DisplayClass3_0() { }

		internal void <AddBreadcrumbImpl>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		[Nullable(0)]
		public AndroidJavaScopeObserver <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public string key; //Field offset: 0x18
		[Nullable(0)]
		public string value; //Field offset: 0x20

		public <>c__DisplayClass4_0() { }

		internal void <SetExtraImpl>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		[Nullable(0)]
		public AndroidJavaScopeObserver <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public string key; //Field offset: 0x18
		[Nullable(0)]
		public string value; //Field offset: 0x20

		public <>c__DisplayClass5_0() { }

		internal void <SetTagImpl>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		[Nullable(0)]
		public AndroidJavaScopeObserver <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public string key; //Field offset: 0x18

		public <>c__DisplayClass6_0() { }

		internal void <UnsetTagImpl>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		[Nullable(0)]
		public SentryUser user; //Field offset: 0x10
		[Nullable(0)]
		public AndroidJavaScopeObserver <>4__this; //Field offset: 0x18

		public <>c__DisplayClass7_0() { }

		internal void <SetUserImpl>b__0() { }

	}

	private readonly IJniExecutor _jniExecutor; //Field offset: 0x20

	public AndroidJavaScopeObserver(SentryOptions options, IJniExecutor jniExecutor) { }

	[CompilerGenerated]
	private void <UnsetUserImpl>b__8_0() { }

	public virtual void AddBreadcrumbImpl(Breadcrumb breadcrumb) { }

	private AndroidJavaObject GetSentryJava() { }

	public virtual void SetExtraImpl(string key, string value) { }

	public virtual void SetTagImpl(string key, string value) { }

	public virtual void SetUserImpl(SentryUser user) { }

	public virtual void UnsetTagImpl(string key) { }

	public virtual void UnsetUserImpl() { }

}

