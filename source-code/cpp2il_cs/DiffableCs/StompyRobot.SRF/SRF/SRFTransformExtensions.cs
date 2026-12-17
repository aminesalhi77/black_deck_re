namespace SRF;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class SRFTransformExtensions
{
	[CompilerGenerated]
	private sealed class <GetChildren>d__0 : IEnumerable<Transform>, IEnumerable, IEnumerator<Transform>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private Transform <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		private Transform t; //Field offset: 0x28
		[Nullable(0)]
		public Transform <>3__t; //Field offset: 0x30
		private int <i>5__2; //Field offset: 0x38

		private override Transform System.Collections.Generic.IEnumerator<UnityEngine.Transform>.Current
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
		public <GetChildren>d__0(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Transform> System.Collections.Generic.IEnumerable<UnityEngine.Transform>.GetEnumerator() { }

		[DebuggerHidden]
		private override Transform System.Collections.Generic.IEnumerator<UnityEngine.Transform>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}


	[Extension]
	public static GameObject CreateChild(Transform t, string name) { }

	[Extension]
	public static void DestroyChildren(Transform t) { }

	[Extension]
	[IteratorStateMachine(typeof(<GetChildren>d__0))]
	public static IEnumerable<Transform> GetChildren(Transform t) { }

	[Extension]
	public static void Match(Transform t, Transform from) { }

	[Extension]
	public static void ResetLocal(Transform t) { }

	[Extension]
	public static void SetLocals(Transform t, Transform from) { }

	[Extension]
	public static void SetParentMaintainLocals(Transform t, Transform parent) { }

}

