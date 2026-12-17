namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class PerfomanceManager
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<TagItem> <>9__22_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <CheckTimeTags>b__22_0(TagItem t) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_0
	{
		[Nullable(0)]
		public string tagName; //Field offset: 0x10

		public <>c__DisplayClass18_0() { }

		internal bool <StartTag>b__0(TagItem t) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		[Nullable(0)]
		public string tagName; //Field offset: 0x10

		public <>c__DisplayClass19_0() { }

		internal bool <EndTag>b__0(TagItem t) { }

		internal bool <EndTag>b__1(TagItem t) { }

	}

	[CompilerGenerated]
	private sealed class <StartFPSRoutine>d__14 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		public int enabled; //Field offset: 0x20
		public int minFPSRate; //Field offset: 0x24
		public int minSpikes; //Field offset: 0x28

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		[DebuggerHidden]
		public <StartFPSRoutine>d__14(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private static int _enabled; //Field offset: 0x0
	public static float MinFPSRate; //Field offset: 0x4
	public static int MinSpikes; //Field offset: 0x8
	private static float _deltaTime; //Field offset: 0xC
	private static int _screenSpikes; //Field offset: 0x10
	private static int _screenTimestamp; //Field offset: 0x14
	private static string _screenName; //Field offset: 0x18
	private static int _appFrameRate; //Field offset: 0x20
	private static List<TagItem> _tagList; //Field offset: 0x28
	public static List<String> LastTrackedTags; //Field offset: 0x30
	private static string _lastTrackedFPS; //Field offset: 0x38
	public static string GameContext; //Field offset: 0x40

	private static PerfomanceManager() { }

	public PerfomanceManager() { }

	private static void CheckTimeTags() { }

	public static void EndTag(string tagName) { }

	public static string GetLastFPS() { }

	private static void SaveFPS(int fps) { }

	private static void SaveNewTag(string tagName, TagItem tag, int duration) { }

	[IteratorStateMachine(typeof(<StartFPSRoutine>d__14))]
	public static IEnumerator StartFPSRoutine(int enabled, int minFPSRate, int minSpikes) { }

	public static void StartTag(string tagName, string extra) { }

	public static void StartTimeTag(string tagName, int seconds, string extra) { }

	public static void Update() { }

	private static void UpdateParameters(int minFPSRate, int minSpikes) { }

	public static void UpdateScreen(string screenName) { }

	private static void UpdateSpikes() { }

}

