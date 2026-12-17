namespace TapjoyUnity.Internal.SimpleJSON;

[Nullable(0)]
[NullableContext(1)]
public class JSONString : JSONNode
{
	private string m_Data; //Field offset: 0x10

	public virtual bool IsString
	{
		 get { } //Length: 8
	}

	public virtual JSONNodeType Tag
	{
		 get { } //Length: 8
	}

	public virtual string Value
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public JSONString(string aData) { }

	public virtual bool Equals(object obj) { }

	public virtual bool get_IsString() { }

	public virtual JSONNodeType get_Tag() { }

	public virtual string get_Value() { }

	public virtual int GetHashCode() { }

	public virtual void Serialize(BinaryWriter aWriter) { }

	public virtual void set_Value(string value) { }

	internal virtual void WriteToStringBuilder(StringBuilder aSB, int aIndent, int aIndentInc, JSONTextMode aMode) { }

}

