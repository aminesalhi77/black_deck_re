namespace Facebook.Unity;

public class CodelessCrawler : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <GenSnapshot>d__4 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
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
		public <GenSnapshot>d__4(int <>1__state) { }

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

	private static bool isGeneratingSnapshot; //Field offset: 0x0
	private static Camera mainCamera; //Field offset: 0x8

	public CodelessCrawler() { }

	public void Awake() { }

	public void CaptureViewHierarchy(string message) { }

	private static string GenBase64Screenshot() { }

	private static void GenChild(GameObject curObj, StringBuilder builder) { }

	private IEnumerator GenSnapshot() { }

	private static string GenViewJson() { }

	private static string getClasstypeBitmaskButton() { }

	private static Vector2 getScreenCoordinate(Vector3 position, RenderMode renderMode) { }

	private static string getVisibility(GameObject gameObj) { }

	private void onActiveSceneChanged(Scene arg0, Scene arg1) { }

	private static void SendAndroid(string json) { }

	private static void SendIos(string json) { }

	private static void updateMainCamera() { }

}

