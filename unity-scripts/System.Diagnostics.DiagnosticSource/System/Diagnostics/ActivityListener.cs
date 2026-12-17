using System.Runtime.CompilerServices;

namespace System.Diagnostics;

public sealed class ActivityListener : IDisposable
{
	[CompilerGenerated]
	private Action<Activity?>? ActivityStarted__BackingField;

	[CompilerGenerated]
	private Action<Activity?>? ActivityStopped__BackingField;

	[CompilerGenerated]
	private Func<ActivitySource?, bool>? ShouldListenTo__BackingField;

	[CompilerGenerated]
	private SampleActivity<string?>? SampleUsingParentId__BackingField;

	public Action<Activity>? ActivityStarted
	{
		[CompilerGenerated]
		get
		{
			return ActivityStarted__BackingField;
		}
	}

	public Action<Activity>? ActivityStopped
	{
		[CompilerGenerated]
		get
		{
			return ActivityStopped__BackingField;
		}
	}

	public Func<ActivitySource, bool>? ShouldListenTo
	{
		[CompilerGenerated]
		get
		{
			return ShouldListenTo__BackingField;
		}
	}

	public SampleActivity<string>? SampleUsingParentId
	{
		[CompilerGenerated]
		get
		{
			return SampleUsingParentId__BackingField;
		}
	}

	public SampleActivity<ActivityContext>? Sample { get; }

	public void Dispose()
	{
	}
}
