namespace TapjoyUnity.Internal.SimpleJSON;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
public class JSONObject : JSONNode, IEnumerable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		[Nullable(0)]
		public JSONNode aNode; //Field offset: 0x10

		public <>c__DisplayClass17_0() { }

		[NullableContext(0)]
		internal bool <Remove>b__0(KeyValuePair<String, JSONNode> k) { }

	}

	[CompilerGenerated]
	private sealed class <get_Children>d__19 : IEnumerable<JSONNode>, IEnumerable, IEnumerator<JSONNode>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private JSONNode <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		public JSONObject <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Enumerator<String, JSONNode> <>7__wrap1; //Field offset: 0x30

		private override JSONNode System.Collections.Generic.IEnumerator<TapjoyUnity.Internal.SimpleJSON.JSONNode>.Current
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
		public <get_Children>d__19(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<JSONNode> System.Collections.Generic.IEnumerable<TapjoyUnity.Internal.SimpleJSON.JSONNode>.GetEnumerator() { }

		[DebuggerHidden]
		private override JSONNode System.Collections.Generic.IEnumerator<TapjoyUnity.Internal.SimpleJSON.JSONNode>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <GetEnumerator>d__20 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public JSONObject <>4__this; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Enumerator<String, JSONNode> <>7__wrap1; //Field offset: 0x28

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
		public <GetEnumerator>d__20(int <>1__state) { }

		private void <>m__Finally1() { }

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

	private Dictionary<String, JSONNode> m_Dict; //Field offset: 0x10
	public bool inline; //Field offset: 0x18

	public virtual IEnumerable<JSONNode> Children
	{
		[IteratorStateMachine(typeof(<get_Children>d__19))]
		 get { } //Length: 124
	}

	public virtual int Count
	{
		 get { } //Length: 80
	}

	public virtual bool IsObject
	{
		 get { } //Length: 8
	}

	public virtual JSONNode Item
	{
		 get { } //Length: 192
		 set { } //Length: 292
	}

	public virtual JSONNode Item
	{
		 get { } //Length: 160
		 set { } //Length: 308
	}

	public virtual JSONNodeType Tag
	{
		 get { } //Length: 8
	}

	public JSONObject() { }

	public virtual void Add(string aKey, JSONNode aItem) { }

	[IteratorStateMachine(typeof(<get_Children>d__19))]
	public virtual IEnumerable<JSONNode> get_Children() { }

	public virtual int get_Count() { }

	public virtual bool get_IsObject() { }

	public virtual JSONNode get_Item(string aKey) { }

	public virtual JSONNode get_Item(int aIndex) { }

	public virtual JSONNodeType get_Tag() { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__20))]
	public override IEnumerator GetEnumerator() { }

	public virtual JSONNode Remove(string aKey) { }

	public virtual JSONNode Remove(int aIndex) { }

	public virtual JSONNode Remove(JSONNode aNode) { }

	public virtual void Serialize(BinaryWriter aWriter) { }

	public virtual void set_Item(string aKey, JSONNode value) { }

	public virtual void set_Item(int aIndex, JSONNode value) { }

	internal virtual void WriteToStringBuilder(StringBuilder aSB, int aIndent, int aIndentInc, JSONTextMode aMode) { }

}

