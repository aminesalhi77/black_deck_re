namespace UnityEngine.Rendering;

[AttributeUsage(AttributeTargets::Field (256))]
[Nullable(0)]
[NullableContext(1)]
public sealed class ReloadAttribute : Attribute
{
	[NullableContext(0)]
	internal enum Package
	{
		Builtin = 0,
		Root = 1,
		BuiltinExtra = 2,
	}


	public ReloadAttribute(String[] paths, Package package = 1) { }

	public ReloadAttribute(string path, Package package = 1) { }

	public ReloadAttribute(string pathFormat, int rangeMin, int rangeMax, Package package = 1) { }

}

