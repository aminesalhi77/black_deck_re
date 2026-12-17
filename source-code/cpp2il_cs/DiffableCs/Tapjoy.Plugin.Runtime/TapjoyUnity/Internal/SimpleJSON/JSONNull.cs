namespace TapjoyUnity.Internal.SimpleJSON;

[Nullable(0)]
[NullableContext(1)]
public class JSONNull : JSONNode
{

	public virtual bool AsBool
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	public virtual bool IsNull
	{
		 get { } //Length: 8
	}

	public virtual JSONNodeType Tag
	{
		 get { } //Length: 8
	}

	public virtual string Value
	{
		 get { } //Length: 64
		 set { } //Length: 4
	}

	public JSONNull() { }

	public virtual bool Equals(object obj) { }

	public virtual bool get_AsBool() { }

	public virtual bool get_IsNull() { }

	public virtual JSONNodeType get_Tag() { }

	public virtual string get_Value() { }

	public virtual int GetHashCode() { }

	public virtual void Serialize(BinaryWriter aWriter) { }

	public virtual void set_AsBool(bool value) { }

	public virtual void set_Value(string value) { }

	internal virtual void WriteToStringBuilder(StringBuilder aSB, int aIndent, int aIndentInc, JSONTextMode aMode) { }

}

