namespace SRF;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
public class Hierarchy
{
	private static readonly Char[] Seperator; //Field offset: 0x0
	private static readonly Dictionary<String, Transform> Cache; //Field offset: 0x8

	[Obsolete("Use static Get() instead")]
	public Transform Item
	{
		 get { } //Length: 84
	}

	private static Hierarchy() { }

	public Hierarchy() { }

	public static Transform Get(string key) { }

	public Transform get_Item(string key) { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	public static void RuntimeInitialize() { }

}

