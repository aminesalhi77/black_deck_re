namespace geniikw.DataRenderer2D;

public struct Point
{
	public Vector3 position; //Field offset: 0x0
	public Vector3 previousControlOffset; //Field offset: 0xC
	public Vector3 nextControlOffset; //Field offset: 0x18
	[Range(0, 100)]
	public float width; //Field offset: 0x24

	public Vector3 NextControlPosition
	{
		 get { } //Length: 32
	}

	public Vector3 PreviousControlPoisition
	{
		 get { } //Length: 32
	}

	public static Point Zero
	{
		 get { } //Length: 108
	}

	public Point(Vector3 pos, Vector3 next, Vector3 prev, float width = 2) { }

	public Vector3 get_NextControlPosition() { }

	public Vector3 get_PreviousControlPoisition() { }

	public static Point get_Zero() { }

}

