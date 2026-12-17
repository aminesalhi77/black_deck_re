namespace System.Diagnostics;

internal sealed class DiagNode
{
	public T Value; //Field offset: 0x0
	public DiagNode<T> Next; //Field offset: 0x0

	public DiagNode`1(T value) { }

}

