using System;

namespace ProtoBuf;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
public class ProtoMemberAttribute : Attribute, IComparable, IComparable<ProtoMemberAttribute>
{
	private string name;

	private int tag;

	private MemberSerializationOptions options;

	public string Name
	{
		set
		{
		}
	}

	public bool OverwriteList
	{
		set
		{
		}
	}

	public int CompareTo(object other)
	{
		return 0;
	}

	public int CompareTo(ProtoMemberAttribute other)
	{
		return 0;
	}

	public ProtoMemberAttribute(int tag)
	{
	}

	internal ProtoMemberAttribute(int tag, bool forced)
	{
	}
}
