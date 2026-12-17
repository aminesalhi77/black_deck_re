namespace TapjoyUnity.Internal.SimpleJSON;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
public abstract class JSONNode
{
	[CompilerGenerated]
	private sealed class <get_Children>d__29 : IEnumerable<JSONNode>, IEnumerable, IEnumerator<JSONNode>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private JSONNode <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20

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
		public <get_Children>d__29(int <>1__state) { }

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
	private sealed class <get_DeepChildren>d__31 : IEnumerable<JSONNode>, IEnumerable, IEnumerator<JSONNode>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private JSONNode <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		public JSONNode <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<JSONNode> <>7__wrap1; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<JSONNode> <>7__wrap2; //Field offset: 0x38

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
		public <get_DeepChildren>d__31(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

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

	internal static StringBuilder m_EscapeBuilder; //Field offset: 0x0

	public override JSONArray AsArray
	{
		 get { } //Length: 120
	}

	public override bool AsBool
	{
		 get { } //Length: 184
		 set { } //Length: 120
	}

	public override double AsDouble
	{
		 get { } //Length: 56
		 set { } //Length: 60
	}

	public override float AsFloat
	{
		 get { } //Length: 32
		 set { } //Length: 20
	}

	public override int AsInt
	{
		 get { } //Length: 52
		 set { } //Length: 24
	}

	public override JSONObject AsObject
	{
		 get { } //Length: 120
	}

	public override IEnumerable<JSONNode> Children
	{
		[IteratorStateMachine(typeof(<get_Children>d__29))]
		 get { } //Length: 104
	}

	public override int Count
	{
		 get { } //Length: 8
	}

	public IEnumerable<JSONNode> DeepChildren
	{
		[IteratorStateMachine(typeof(<get_DeepChildren>d__31))]
		 get { } //Length: 124
	}

	public override bool IsArray
	{
		 get { } //Length: 8
	}

	public override bool IsBoolean
	{
		 get { } //Length: 8
	}

	public override bool IsNull
	{
		 get { } //Length: 8
	}

	public override bool IsNumber
	{
		 get { } //Length: 8
	}

	public override bool IsObject
	{
		 get { } //Length: 8
	}

	public override bool IsString
	{
		 get { } //Length: 8
	}

	public override JSONNode Item
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	public override JSONNode Item
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	public abstract JSONNodeType Tag
	{
		 get { } //Length: 0
	}

	public override string Value
	{
		 get { } //Length: 64
		 set { } //Length: 4
	}

	private static JSONNode() { }

	protected JSONNode() { }

	public override void Add(JSONNode aItem) { }

	public override void Add(string aKey, JSONNode aItem) { }

	public static JSONNode Deserialize(BinaryReader aReader) { }

	public virtual bool Equals(object obj) { }

	internal static string Escape(string aText) { }

	public override JSONArray get_AsArray() { }

	public override bool get_AsBool() { }

	public override double get_AsDouble() { }

	public override float get_AsFloat() { }

	public override int get_AsInt() { }

	public override JSONObject get_AsObject() { }

	[IteratorStateMachine(typeof(<get_Children>d__29))]
	public override IEnumerable<JSONNode> get_Children() { }

	public override int get_Count() { }

	[IteratorStateMachine(typeof(<get_DeepChildren>d__31))]
	public IEnumerable<JSONNode> get_DeepChildren() { }

	public override bool get_IsArray() { }

	public override bool get_IsBoolean() { }

	public override bool get_IsNull() { }

	public override bool get_IsNumber() { }

	public override bool get_IsObject() { }

	public override bool get_IsString() { }

	public override JSONNode get_Item(string aKey) { }

	public override JSONNode get_Item(int aIndex) { }

	public abstract JSONNodeType get_Tag() { }

	public override string get_Value() { }

	public virtual int GetHashCode() { }

	public static JSONNode LoadFromBase64(string aBase64) { }

	public static JSONNode LoadFromCompressedBase64(string aBase64) { }

	public static JSONNode LoadFromCompressedFile(string aFileName) { }

	public static JSONNode LoadFromCompressedStream(Stream aData) { }

	public static JSONNode LoadFromFile(string aFileName) { }

	public static JSONNode LoadFromStream(Stream aData) { }

	public static bool op_Equality(JSONNode a, object b) { }

	public static int op_Implicit(JSONNode d) { }

	public static JSONNode op_Implicit(int n) { }

	public static JSONNode op_Implicit(float n) { }

	public static float op_Implicit(JSONNode d) { }

	public static JSONNode op_Implicit(double n) { }

	public static string op_Implicit(JSONNode d) { }

	public static JSONNode op_Implicit(string s) { }

	public static JSONNode op_Implicit(bool b) { }

	public static double op_Implicit(JSONNode d) { }

	public static bool op_Implicit(JSONNode d) { }

	public static bool op_Inequality(JSONNode a, object b) { }

	public static JSONNode Parse(string aJSON) { }

	private static void ParseElement(JSONNode ctx, string token, string tokenName, bool quoted) { }

	public override JSONNode Remove(JSONNode aNode) { }

	public override JSONNode Remove(string aKey) { }

	public override JSONNode Remove(int aIndex) { }

	public string SaveToBase64() { }

	public string SaveToCompressedBase64() { }

	public void SaveToCompressedFile(string aFileName) { }

	public void SaveToCompressedStream(Stream aData) { }

	public void SaveToFile(string aFileName) { }

	public void SaveToStream(Stream aData) { }

	public override void Serialize(BinaryWriter aWriter) { }

	public override void set_AsBool(bool value) { }

	public override void set_AsDouble(double value) { }

	public override void set_AsFloat(float value) { }

	public override void set_AsInt(int value) { }

	public override void set_Item(int aIndex, JSONNode value) { }

	public override void set_Item(string aKey, JSONNode value) { }

	public override void set_Value(string value) { }

	public virtual string ToString() { }

	public override string ToString(int aIndent) { }

	internal abstract void WriteToStringBuilder(StringBuilder aSB, int aIndent, int aIndentInc, JSONTextMode aMode) { }

}

