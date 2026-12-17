namespace UnityEngine.Rendering;

public struct RenderQueueRange : IEquatable<RenderQueueRange>
{
	public static readonly int minimumBound; //Field offset: 0x0
	public static readonly int maximumBound; //Field offset: 0x4
	private int m_LowerBound; //Field offset: 0x0
	private int m_UpperBound; //Field offset: 0x4

	public static RenderQueueRange all
	{
		 get { } //Length: 8
	}

	private static RenderQueueRange() { }

	public override bool Equals(RenderQueueRange other) { }

	public virtual bool Equals(object obj) { }

	public static RenderQueueRange get_all() { }

	public virtual int GetHashCode() { }

}

