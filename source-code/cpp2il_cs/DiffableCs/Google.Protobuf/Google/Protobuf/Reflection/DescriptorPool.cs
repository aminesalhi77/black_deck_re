namespace Google.Protobuf.Reflection;

internal sealed class DescriptorPool
{
	private struct EnumValueByNameDescriptorKey : IEquatable<EnumValueByNameDescriptorKey>
	{
		private readonly string name; //Field offset: 0x0
		private readonly IDescriptor descriptor; //Field offset: 0x8

		internal EnumValueByNameDescriptorKey(EnumDescriptor descriptor, string valueName) { }

		public override bool Equals(EnumValueByNameDescriptorKey other) { }

		public virtual bool Equals(object obj) { }

		public virtual int GetHashCode() { }

	}

	private readonly IDictionary<String, IDescriptor> descriptorsByName; //Field offset: 0x10
	private readonly IDictionary<ObjectIntPair`1<IDescriptor>, FieldDescriptor> fieldsByNumber; //Field offset: 0x18
	private readonly IDictionary<ObjectIntPair`1<IDescriptor>, EnumValueDescriptor> enumValuesByNumber; //Field offset: 0x20
	private readonly IDictionary<EnumValueByNameDescriptorKey, EnumValueDescriptor> enumValuesByName; //Field offset: 0x28
	private readonly HashSet<FileDescriptor> dependencies; //Field offset: 0x30

	internal DescriptorPool(IEnumerable<FileDescriptor> dependencyFiles) { }

	[CompilerGenerated]
	internal static bool <ValidateSymbolName>g__IsAsciiDigit|11_1(char c) { }

	[CompilerGenerated]
	internal static bool <ValidateSymbolName>g__IsAsciiLetter|11_0(char c) { }

	[CompilerGenerated]
	internal static void <ValidateSymbolName>g__ThrowInvalidSymbolNameException|11_2(IDescriptor descriptor) { }

	internal void AddEnumValue(EnumValueDescriptor enumValue) { }

	internal void AddFieldByNumber(FieldDescriptor field) { }

	internal void AddPackage(string fullName, FileDescriptor file) { }

	internal void AddSymbol(IDescriptor descriptor) { }

	internal FieldDescriptor FindFieldByNumber(MessageDescriptor messageDescriptor, int number) { }

	internal T FindSymbol(string fullName) { }

	private static string GetDescriptorAlreadyAddedExceptionMessage(IDescriptor descriptor, string fullName, IDescriptor old) { }

	private void ImportPublicDependencies(FileDescriptor file) { }

	internal IDescriptor LookupSymbol(string name, IDescriptor relativeTo) { }

	private static void ValidateSymbolName(IDescriptor descriptor) { }

}

