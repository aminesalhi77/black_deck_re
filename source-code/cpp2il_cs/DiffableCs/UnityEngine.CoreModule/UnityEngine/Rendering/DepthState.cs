namespace UnityEngine.Rendering;

public struct DepthState : IEquatable<DepthState>
{
	private byte m_WriteEnabled; //Field offset: 0x0
	private sbyte m_CompareFunction; //Field offset: 0x1

	public override bool Equals(DepthState other) { }

	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

}

