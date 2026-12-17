using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Reflection;

[Serializable]
[StructLayout((LayoutKind)0)]
[ClassInterface(ClassInterfaceType.None)]
[ComVisible(true)]
[ComDefaultInterface(typeof(_Module))]
internal class RuntimeModule : Module
{
	internal IntPtr _impl;

	internal Assembly assembly;

	internal string fqname;

	internal string name;

	internal string scopename;

	internal bool is_resource;

	internal int token;

	public override Assembly Assembly => null;

	public override string Name => null;

	public override string ScopeName => null;

	public override Guid ModuleVersionId => default;

	public override string FullyQualifiedName => null;

	public override bool IsResource()
	{
		return false;
	}

	public override object[] GetCustomAttributes(bool inherit)
	{
		return null;
	}

	public override object[] GetCustomAttributes(Type attributeType, bool inherit)
	{
		return null;
	}

	public override bool IsDefined(Type attributeType, bool inherit)
	{
		return false;
	}

	public override MemberInfo ResolveMember(int metadataToken, Type[] genericTypeArguments, Type[] genericMethodArguments)
	{
		return null;
	}

	internal static MemberInfo ResolveMember(Module module, IntPtr monoModule, int metadataToken, Type[] genericTypeArguments, Type[] genericMethodArguments)
	{
		return null;
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	internal RuntimeAssembly GetRuntimeAssembly()
	{
		return null;
	}

	internal override Guid GetModuleVersionId()
	{
		return default;
	}

	internal static Exception resolve_token_exception(string name, int metadataToken, ResolveTokenError error, string tokenType)
	{
		return null;
	}

	internal static IntPtr[] ptrs_from_types(Type[] types)
	{
		return null;
	}

	private static void GetGuidInternal(IntPtr module, byte[] guid)
	{
	}

	internal static MemberInfo ResolveMemberToken(IntPtr module, int token, IntPtr[] type_args, IntPtr[] method_args, out ResolveTokenError error)
	{
		error = default;
		return null;
	}
}
