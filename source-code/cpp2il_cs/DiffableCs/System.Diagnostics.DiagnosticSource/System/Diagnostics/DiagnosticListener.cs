namespace System.Diagnostics;

[Nullable(0)]
[NullableContext(1)]
public class DiagnosticListener : DiagnosticSource, IDisposable
{
	private sealed class AllListenerObservable
	{
		public sealed class AllListenerSubscription
		{
			internal readonly IObserver<DiagnosticListener> Subscriber; //Field offset: 0x10
			internal AllListenerSubscription Next; //Field offset: 0x18

		}

		private AllListenerSubscription _subscriptions; //Field offset: 0x10

		internal void OnNewDiagnosticListener(DiagnosticListener diagnosticListener) { }

	}

	private sealed class DiagnosticSubscription : IDisposable
	{
		internal IObserver<KeyValuePair`2<String, Object>> Observer; //Field offset: 0x10
		internal Predicate<String> IsEnabled1Arg; //Field offset: 0x18
		internal Func<String, Object, Object, Boolean> IsEnabled3Arg; //Field offset: 0x20
		internal DiagnosticListener Owner; //Field offset: 0x28
		internal DiagnosticSubscription Next; //Field offset: 0x30

		public DiagnosticSubscription() { }

		public override void Dispose() { }

		private static DiagnosticSubscription Remove(DiagnosticSubscription subscriptions, DiagnosticSubscription subscription) { }

	}

	private static DiagnosticListener s_allListeners; //Field offset: 0x0
	private static AllListenerObservable s_allListenerObservable; //Field offset: 0x8
	private static readonly object s_allListenersLock; //Field offset: 0x10
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x10
	private DiagnosticSubscription _subscriptions; //Field offset: 0x18
	private DiagnosticListener _next; //Field offset: 0x20
	private bool _disposed; //Field offset: 0x28

	public private string Name
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private static DiagnosticListener() { }

	public DiagnosticListener(string name) { }

	public override void Dispose() { }

	[CompilerGenerated]
	public string get_Name() { }

	public bool IsEnabled() { }

	public virtual bool IsEnabled(string name) { }

	[NullableContext(2)]
	public virtual bool IsEnabled(string name, object arg1, object arg2 = null) { }

	[CompilerGenerated]
	private void set_Name(string value) { }

	public virtual string ToString() { }

	[RequiresUnreferencedCode("The type of object being written to DiagnosticSource cannot be discovered statically.")]
	public virtual void Write(string name, object value) { }

}

