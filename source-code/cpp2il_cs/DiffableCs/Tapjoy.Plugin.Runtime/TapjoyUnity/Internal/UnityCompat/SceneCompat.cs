namespace TapjoyUnity.Internal.UnityCompat;

[Nullable(0)]
[NullableContext(1)]
public struct SceneCompat
{
	internal static readonly SceneCompat NONE; //Field offset: 0x0
	private readonly int _hashCode; //Field offset: 0x0
	private readonly bool _valid; //Field offset: 0x4
	private readonly Nullable<Int32> _buildIndex; //Field offset: 0x8
	private readonly string _name; //Field offset: 0x10
	private readonly string _path; //Field offset: 0x18

	internal int buildIndex
	{
		internal get { } //Length: 80
	}

	internal string name
	{
		internal get { } //Length: 8
	}

	internal string path
	{
		internal get { } //Length: 8
	}

	private static SceneCompat() { }

	public SceneCompat(object scene, bool valid, int buildIndex, string name, string path) { }

	internal int get_buildIndex() { }

	internal string get_name() { }

	internal string get_path() { }

	public virtual int GetHashCode() { }

	internal bool IsValid() { }

}

