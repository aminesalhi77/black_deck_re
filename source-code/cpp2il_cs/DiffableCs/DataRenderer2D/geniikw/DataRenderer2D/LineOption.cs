namespace geniikw.DataRenderer2D;

public struct LineOption
{
	internal enum LineJointOption
	{
		round = 0,
		intersect = 1,
	}

	internal enum Mode
	{
		Normal = 0,
		Loop = 1,
		RoundEdge = 2,
	}

	[Range(0, 1)]
	public float startRatio; //Field offset: 0x0
	[Range(0, 1)]
	public float endRatio; //Field offset: 0x4
	public Mode mode; //Field offset: 0x8
	[Range(0.1, 100)]
	public float divideLength; //Field offset: 0xC
	[Range(5, 180)]
	public float divideAngle; //Field offset: 0x10
	[Nullable(1)]
	public Gradient color; //Field offset: 0x18
	public LineJointOption jointOption; //Field offset: 0x20

	public static LineOption Default
	{
		 get { } //Length: 160
	}

	public float DivideAngle
	{
		 get { } //Length: 32
	}

	public float DivideLength
	{
		 get { } //Length: 36
	}

	public static LineOption get_Default() { }

	public float get_DivideAngle() { }

	public float get_DivideLength() { }

}

