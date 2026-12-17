using System.IO;
using System.Text;

namespace TapjoyUnity.Internal.SimpleJSON;

public class JSONNull : JSONNode
{
	public override JSONNodeType Tag => (JSONNodeType)0;

	public override bool IsNull => false;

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

	public override bool AsBool
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override void Serialize(BinaryWriter aWriter)
	{
	}

	internal override void WriteToStringBuilder(StringBuilder aSB, int aIndent, int aIndentInc, JSONTextMode aMode)
	{
	}
}
