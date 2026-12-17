namespace TapjoyUnity.Internal.SimpleJSON;

[Nullable(0)]
[NullableContext(1)]
public class JSONNumber : JSONNode
{
	private double m_Data; //Field offset: 0x10

	public virtual double AsDouble
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public virtual bool IsNumber
	{
		 get { } //Length: 8
	}

	public virtual JSONNodeType Tag
	{
		 get { } //Length: 8
	}

	public virtual string Value
	{
		 get { } //Length: 12
		 set { } //Length: 60
	}

	public JSONNumber(double aData) { }

	public JSONNumber(string aData) { }

	public virtual bool Equals(object obj) { }

	public virtual double get_AsDouble() { }

	public virtual bool get_IsNumber() { }

	public virtual JSONNodeType get_Tag() { }

	public virtual string get_Value() { }

	public virtual int GetHashCode() { }

	private static bool IsNumeric(object value) { }

	public virtual void Serialize(BinaryWriter aWriter) { }

	public virtual void set_AsDouble(double value) { }

	public virtual void set_Value(string value) { }

	internal virtual void WriteToStringBuilder(StringBuilder aSB, int aIndent, int aIndentInc, JSONTextMode aMode) { }

}

