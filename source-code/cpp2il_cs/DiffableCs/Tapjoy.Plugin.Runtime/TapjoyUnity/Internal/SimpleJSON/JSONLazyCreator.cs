namespace TapjoyUnity.Internal.SimpleJSON;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
internal class JSONLazyCreator : JSONNode
{
	private JSONNode m_Node; //Field offset: 0x10
	private string m_Key; //Field offset: 0x18

	public virtual JSONArray AsArray
	{
		 get { } //Length: 96
	}

	public virtual bool AsBool
	{
		 get { } //Length: 100
		 set { } //Length: 104
	}

	public virtual double AsDouble
	{
		 get { } //Length: 100
		 set { } //Length: 104
	}

	public virtual float AsFloat
	{
		 get { } //Length: 100
		 set { } //Length: 104
	}

	public virtual int AsInt
	{
		 get { } //Length: 100
		 set { } //Length: 104
	}

	public virtual JSONObject AsObject
	{
		 get { } //Length: 96
	}

	public virtual JSONNode Item
	{
		 get { } //Length: 88
		 set { } //Length: 132
	}

	public virtual JSONNode Item
	{
		 get { } //Length: 104
		 set { } //Length: 140
	}

	public virtual JSONNodeType Tag
	{
		 get { } //Length: 8
	}

	public JSONLazyCreator(JSONNode aNode) { }

	public JSONLazyCreator(JSONNode aNode, string aKey) { }

	public virtual void Add(JSONNode aItem) { }

	public virtual void Add(string aKey, JSONNode aItem) { }

	public virtual bool Equals(object obj) { }

	public virtual JSONArray get_AsArray() { }

	public virtual bool get_AsBool() { }

	public virtual double get_AsDouble() { }

	public virtual float get_AsFloat() { }

	public virtual int get_AsInt() { }

	public virtual JSONObject get_AsObject() { }

	public virtual JSONNode get_Item(int aIndex) { }

	public virtual JSONNode get_Item(string aKey) { }

	public virtual JSONNodeType get_Tag() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(JSONLazyCreator a, object b) { }

	public static bool op_Inequality(JSONLazyCreator a, object b) { }

	private void Set(JSONNode aVal) { }

	public virtual void set_AsBool(bool value) { }

	public virtual void set_AsDouble(double value) { }

	public virtual void set_AsFloat(float value) { }

	public virtual void set_AsInt(int value) { }

	public virtual void set_Item(string aKey, JSONNode value) { }

	public virtual void set_Item(int aIndex, JSONNode value) { }

	internal virtual void WriteToStringBuilder(StringBuilder aSB, int aIndent, int aIndentInc, JSONTextMode aMode) { }

}

