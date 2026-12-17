namespace ProtoBuf;

[AttributeUsage(384, AllowMultiple = False, Inherited = True)]
public class ProtoMemberAttribute : Attribute, IComparable, IComparable<ProtoMemberAttribute>
{
	private string name; //Field offset: 0x10
	private int tag; //Field offset: 0x18
	private MemberSerializationOptions options; //Field offset: 0x1C

	public string Name
	{
		 set { } //Length: 8
	}

	public bool OverwriteList
	{
		 set { } //Length: 32
	}

	public ProtoMemberAttribute(int tag) { }

	internal ProtoMemberAttribute(int tag, bool forced) { }

	public override int CompareTo(object other) { }

	public override int CompareTo(ProtoMemberAttribute other) { }

	public void set_Name(string value) { }

	public void set_OverwriteList(bool value) { }

}

