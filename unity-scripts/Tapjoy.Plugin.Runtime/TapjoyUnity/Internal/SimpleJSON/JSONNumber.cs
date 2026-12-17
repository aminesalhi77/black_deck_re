using System.IO;
using System.Text;

namespace TapjoyUnity.Internal.SimpleJSON;

public class JSONNumber : JSONNode
{
	private double m_Data;

	public override JSONNodeType Tag => (JSONNodeType)0;

	public override bool IsNumber => false;

	public override string Value
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public override double AsDouble
	{
		get
		{
			return 0.0;
		}
		set
		{
		}
	}

	public JSONNumber(double aData)
	{
	}

	public JSONNumber(string aData)
	{
	}

	public override void Serialize(BinaryWriter aWriter)
	{
	}

	internal override void WriteToStringBuilder(StringBuilder aSB, int aIndent, int aIndentInc, JSONTextMode aMode)
	{
	}

	private static bool IsNumeric(object value)
	{
		return false;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
