namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "RemoteAssetsConfig", menuName = "ScriptableObject/Configs/RemoteAssetsConfig")]
[JsonObject]
[Nullable(0)]
[NullableContext(1)]
public class ConfigRemoteAssets : BaseConfig, IConfigRemoteAssets, IEnumerable<ValueTuple`2<String, String>>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__5 : IEnumerator<ValueTuple`2<String, String>>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"local", "remote"})]
		private ValueTuple<String, String> <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public ConfigRemoteAssets <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Enumerator<String, String> <>7__wrap1; //Field offset: 0x30

		private override ValueTuple<String, String> System.Collections.Generic.IEnumerator<(System.Stringlocal,System.Stringremote)>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 12
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 92
		}

		[DebuggerHidden]
		public <GetEnumerator>d__5(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override ValueTuple<String, String> System.Collections.Generic.IEnumerator<(System.Stringlocal,System.Stringremote)>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[SerializeField]
	private AssetLocalLink[] localLinkMap; //Field offset: 0x18
	private Dictionary<String, String> _localLinkMap; //Field offset: 0x20

	private Dictionary<String, String> LocalLinkMap
	{
		private get { } //Length: 264
	}

	public ConfigRemoteAssets() { }

	private Dictionary<String, String> get_LocalLinkMap() { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__5))]
	public override IEnumerator<ValueTuple`2<String, String>> GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public override bool TryGetSpriteMock(string key, out string value) { }

}

