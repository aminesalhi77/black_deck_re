namespace System.Reflection;

[ClassInterface(ClassInterfaceType::None (0))]
[ComDefaultInterface(typeof(_Module))]
[ComVisible(True)]
internal class RuntimeModule : Module
{
	internal IntPtr _impl; //Field offset: 0x10
	internal Assembly assembly; //Field offset: 0x18
	internal string fqname; //Field offset: 0x20
	internal string name; //Field offset: 0x28
	internal string scopename; //Field offset: 0x30
	internal bool is_resource; //Field offset: 0x38
	internal int token; //Field offset: 0x3C

	public virtual Assembly Assembly
	{
		 get { } //Length: 8
	}

	public virtual string FullyQualifiedName
	{
		 get { } //Length: 8
	}

	public virtual Guid ModuleVersionId
	{
		 get { } //Length: 16
	}

	public virtual string Name
	{
		 get { } //Length: 8
	}

	public virtual string ScopeName
	{
		 get { } //Length: 8
	}

	public RuntimeModule() { }

	public virtual Assembly get_Assembly() { }

	public virtual string get_FullyQualifiedName() { }

	public virtual Guid get_ModuleVersionId() { }

	public virtual string get_Name() { }

	public virtual string get_ScopeName() { }

	public virtual Object[] GetCustomAttributes(bool inherit) { }

	public virtual Object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	private static void GetGuidInternal(IntPtr module, Byte[] guid) { }

	internal virtual Guid GetModuleVersionId() { }

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	internal RuntimeAssembly GetRuntimeAssembly() { }

	public virtual bool IsDefined(Type attributeType, bool inherit) { }

	public virtual bool IsResource() { }

	internal static IntPtr[] ptrs_from_types(Type[] types) { }

	internal static Exception resolve_token_exception(string name, int metadataToken, ResolveTokenError error, string tokenType) { }

	internal static MemberInfo ResolveMember(Module module, IntPtr monoModule, int metadataToken, Type[] genericTypeArguments, Type[] genericMethodArguments) { }

	public virtual MemberInfo ResolveMember(int metadataToken, Type[] genericTypeArguments, Type[] genericMethodArguments) { }

	internal static MemberInfo ResolveMemberToken(IntPtr module, int token, IntPtr[] type_args, IntPtr[] method_args, out ResolveTokenError error) { }

}

