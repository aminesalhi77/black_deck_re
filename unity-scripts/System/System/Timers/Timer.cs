using System.ComponentModel;
using System.Threading;

namespace System.Timers;

[DefaultEvent("Elapsed")]
[DefaultProperty("Interval")]
public class Timer : Component, ISupportInitialize
{
	private double interval;

	private bool enabled;

	private bool initializing;

	private bool delayedEnable;

	private ElapsedEventHandler onIntervalElapsed;

	private bool autoReset;

	private ISynchronizeInvoke synchronizingObject;

	private bool disposed;

	private System.Threading.Timer timer;

	private TimerCallback callback;

	private object cookie;

	[Category("Behavior")]
	[TimersDescription("Indicates whether the timer will be restarted when it is enabled.")]
	[DefaultValue(true)]
	public bool AutoReset
	{
		set
		{
		}
	}

	[DefaultValue(false)]
	[Category("Behavior")]
	[TimersDescription("Indicates whether the timer is enabled to fire events at a defined interval.")]
	public bool Enabled
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[Category("Behavior")]
	[SettingsBindable(true)]
	[DefaultValue(100.0)]
	[TimersDescription("The number of milliseconds between timer events.")]
	public double Interval
	{
		set
		{
		}
	}

	public override ISite Site
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[TimersDescription("The object used to marshal the event handler calls issued when an interval has elapsed.")]
	[DefaultValue(null)]
	[Browsable(false)]
	public ISynchronizeInvoke SynchronizingObject => null;

	[TimersDescription("Occurs when the Interval has elapsed.")]
	[Category("Behavior")]
	public event ElapsedEventHandler Elapsed
	{
		add
		{
		}
		remove
		{
		}
	}

	private static int CalculateRoundedInterval(double interval, bool argumentCheck = false)
	{
		return 0;
	}

	private void UpdateTimer()
	{
	}

	public void BeginInit()
	{
	}

	public void Close()
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	public void EndInit()
	{
	}

	private void MyTimerCallback(object state)
	{
	}
}
