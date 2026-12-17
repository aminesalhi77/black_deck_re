namespace Google.Protobuf.Reflection;

internal sealed class PackageDescriptor : IDescriptor
{
	[CompilerGenerated]
	private readonly string <Name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <FullName>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly FileDescriptor <File>k__BackingField; //Field offset: 0x20

	public override FileDescriptor File
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override string FullName
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override string Name
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal PackageDescriptor(string name, string fullName, FileDescriptor file) { }

	[CompilerGenerated]
	public override FileDescriptor get_File() { }

	[CompilerGenerated]
	public override string get_FullName() { }

	[CompilerGenerated]
	public override string get_Name() { }

}

