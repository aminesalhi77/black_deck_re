namespace System.Diagnostics;

[Nullable(0)]
[NullableContext(2)]
public sealed class ActivityListener : IDisposable
{
	[CompilerGenerated]
	private Action<Activity> <ActivityStarted>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Action<Activity> <ActivityStopped>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Func<ActivitySource, Boolean> <ShouldListenTo>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private SampleActivity<String> <SampleUsingParentId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private SampleActivity<ActivityContext> <Sample>k__BackingField; //Field offset: 0x30

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public Action<Activity> ActivityStarted
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public Action<Activity> ActivityStopped
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SampleActivity<ActivityContext> Sample
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public SampleActivity<String> SampleUsingParentId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public Func<ActivitySource, Boolean> ShouldListenTo
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override void Dispose() { }

	[CompilerGenerated]
	public Action<Activity> get_ActivityStarted() { }

	[CompilerGenerated]
	public Action<Activity> get_ActivityStopped() { }

	[CompilerGenerated]
	public SampleActivity<ActivityContext> get_Sample() { }

	[CompilerGenerated]
	public SampleActivity<String> get_SampleUsingParentId() { }

	[CompilerGenerated]
	public Func<ActivitySource, Boolean> get_ShouldListenTo() { }

}

