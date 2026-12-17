namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TempleRaidingProbabilityInfoPopUp : RulesPopUp
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IGameItemWeight, Single> <>9__7_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal float <SetProbabilityData>b__7_0(IGameItemWeight x) { }

	}

	[CompilerGenerated]
	private sealed class <TablesEnumerator>d__8 : IEnumerator<RectTransform>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private RectTransform <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public TempleRaidingProbabilityInfoPopUp <>4__this; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private RectTransform[] <>7__wrap1; //Field offset: 0x28
		private int <>7__wrap2; //Field offset: 0x30

		private override RectTransform System.Collections.Generic.IEnumerator<UnityEngine.RectTransform>.Current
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
		public <TablesEnumerator>d__8(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override RectTransform System.Collections.Generic.IEnumerator<UnityEngine.RectTransform>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private readonly List<GameObject> _items; //Field offset: 0x130
	[SerializeField]
	[Space]
	private RectTransform[] tables; //Field offset: 0x138
	[SerializeField]
	private TempleRaidingProbabilityRow rowPrefab; //Field offset: 0x140
	[SerializeField]
	private RectTransform ProbabilityBlock; //Field offset: 0x148
	private string _lootPackageId; //Field offset: 0x150
	private float _width; //Field offset: 0x158

	public TempleRaidingProbabilityInfoPopUp() { }

	protected virtual void OnOpen() { }

	public void SetProbabilityData(string lootPackageId) { }

	[IteratorStateMachine(typeof(<TablesEnumerator>d__8))]
	private IEnumerator<RectTransform> TablesEnumerator() { }

	private void UpdateSize() { }

}

