namespace Google.Protobuf.Reflection;

[DebuggerDisplay("Type = {GetType().Name,nq}, FullName = {FullName}")]
public abstract class DescriptorBase : IDescriptor
{
	[CompilerGenerated]
	private readonly FeatureSetDescriptor <Features>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <Index>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <FullName>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly FileDescriptor <File>k__BackingField; //Field offset: 0x28

	internal FeatureSetDescriptor Features
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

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

	public abstract string Name
	{
		 get { } //Length: 0
	}

	internal DescriptorBase(FileDescriptor file, string fullName, int index, FeatureSetDescriptor features) { }

	[CompilerGenerated]
	internal FeatureSetDescriptor get_Features() { }

	[CompilerGenerated]
	public override FileDescriptor get_File() { }

	[CompilerGenerated]
	public override string get_FullName() { }

	public abstract string get_Name() { }

	internal override IReadOnlyList<DescriptorBase> GetNestedDescriptorListForField(int fieldNumber) { }

}

