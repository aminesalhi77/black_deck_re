//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
public class SayPromo : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<SayPromoResponseLine, String> <>9__13_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<SayPromoResponseLine, Boolean> <>9__16_0; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public static Action<String, String> <>9__19_0; //Field offset: 0x18
		[Nullable(0)]
		public static Func<String, String> <>9__24_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <GetCachedExternalIds>b__24_0(string filePath) { }

		[NullableContext(0)]
		internal bool <IsAvailable>b__16_0(SayPromoResponseLine sayPromoResponseLine) { }

		internal void <TrackImpression>b__19_0(string data, string error) { }

		[NullableContext(0)]
		internal string <UpdateCachedCreatives>b__13_0(SayPromoResponseLine line) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		[Nullable(0)]
		public string responseData; //Field offset: 0x10
		[Nullable(0)]
		public string requestError; //Field offset: 0x18

		public <>c__DisplayClass10_0() { }

		internal void <InitRoutine>b__0(string data, string error) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		[Nullable(0)]
		public Task task; //Field offset: 0x10

		public <>c__DisplayClass11_0() { }

		internal bool <GetCrossPromoData>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		public bool downloadingError; //Field offset: 0x10
		[Nullable(0)]
		public Byte[] downloadingData; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Action<Byte[], String> <>9__0; //Field offset: 0x20

		public <>c__DisplayClass15_0() { }

		internal void <DownloadCrossPromoCreatives>b__0(Byte[] data, string error) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_1
	{
		[Nullable(0)]
		public Task task; //Field offset: 0x10

		public <>c__DisplayClass15_1() { }

		internal bool <DownloadCrossPromoCreatives>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		[Nullable(0)]
		public Task task; //Field offset: 0x10

		public <>c__DisplayClass19_0() { }

		internal bool <TrackImpression>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <ClickRoutine>d__21 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public string clickUrl; //Field offset: 0x20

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
		public <ClickRoutine>d__21(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class <DownloadCrossPromoCreatives>d__15 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		private <>c__DisplayClass15_0 <>8__1; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private SayPromoResponseLine[] <>7__wrap1; //Field offset: 0x28
		private int <>7__wrap2; //Field offset: 0x30
		[Nullable(0)]
		private SayPromoResponseLine <line>5__4; //Field offset: 0x38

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
		public <DownloadCrossPromoCreatives>d__15(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class <GetCrossPromoData>d__11 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Action<String, String> onCompleted; //Field offset: 0x20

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
		public <GetCrossPromoData>d__11(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class <InitRoutine>d__10 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		private <>c__DisplayClass10_0 <>8__1; //Field offset: 0x20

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
		public <InitRoutine>d__10(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class <ProcessingCrossPromoResponse>d__12 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public string responseData; //Field offset: 0x20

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
		public <ProcessingCrossPromoResponse>d__12(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class <TrackImpression>d__19 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18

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
		public <TrackImpression>d__19(int <>1__state) { }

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

	private static SayPromo _instance; //Field offset: 0x0
	private static bool _wasInitialized; //Field offset: 0x8
	private static bool _isClickProcessing; //Field offset: 0x9
	private static string _skadData; //Field offset: 0x10
	private static int _currentLine; //Field offset: 0x18
	private static SayPromoResponseLine[] _lines; //Field offset: 0x20
	private static bool _isInitialized; //Field offset: 0x28
	private static List<String> _cachedExternalIds; //Field offset: 0x30

	private static SayPromo() { }

	public SayPromo() { }

	private static void CheckAppInstalledAndCachedCreatives() { }

	public static void Click() { }

	[IteratorStateMachine(typeof(<ClickRoutine>d__21))]
	private static IEnumerator ClickRoutine(string clickUrl) { }

	[IteratorStateMachine(typeof(<DownloadCrossPromoCreatives>d__15))]
	private static IEnumerator DownloadCrossPromoCreatives() { }

	private static string GenerateClickId() { }

	private static string GetCachedExternalIds() { }

	[IteratorStateMachine(typeof(<GetCrossPromoData>d__11))]
	private static IEnumerator GetCrossPromoData(Action<String, String> onCompleted) { }

	private static string GetUrl() { }

	private static void HandleError(string errorMessage, string extra = "") { }

	public static void Init() { }

	[IteratorStateMachine(typeof(<InitRoutine>d__10))]
	private static IEnumerator InitRoutine() { }

	private static bool IsAvailable() { }

	private static void NextLine() { }

	[IteratorStateMachine(typeof(<ProcessingCrossPromoResponse>d__12))]
	private static IEnumerator ProcessingCrossPromoResponse(string responseData) { }

	private static void RemoveCachedCreatives(bool checkPreviousSaving, string externalId = "") { }

	public static void Show(VideoPlayer videoPlayer) { }

	[IteratorStateMachine(typeof(<TrackImpression>d__19))]
	private static IEnumerator TrackImpression() { }

	private static void UpdateCachedCreatives() { }

}

