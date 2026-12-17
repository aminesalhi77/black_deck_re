namespace System.Runtime.CompilerServices;

internal sealed class AsyncMethodBuilderAttribute : Attribute
{
	private readonly Type BuilderType;

	public AsyncMethodBuilderAttribute(Type builderType)
	{
	}
}
