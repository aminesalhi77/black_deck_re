namespace Crosstales.BWF.Provider;

[ExecuteInEditMode]
public abstract class BaseProvider : MonoBehaviour, IProvider
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Source, Int32> <>9__11_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <get_RegexCount>b__11_0(Source src) { }

	}

	protected static bool loggedUnsupportedPlatform; //Field offset: 0x0
	[Header("Regex Options")]
	[Tooltip("Option1 (default: RegexOptions.IgnoreCase).")]
	public RegexOptions RegexOption1; //Field offset: 0x20
	[Tooltip("Option2 (default: RegexOptions.CultureInvariant).")]
	public RegexOptions RegexOption2; //Field offset: 0x24
	[Tooltip("Option3 (default: RegexOptions.None).")]
	public RegexOptions RegexOption3; //Field offset: 0x28
	[Tooltip("Option4 (default: RegexOptions.None).")]
	public RegexOptions RegexOption4; //Field offset: 0x2C
	[Tooltip("Option5 (default: RegexOptions.None).")]
	public RegexOptions RegexOption5; //Field offset: 0x30
	[ContextMenuItem("Create Source", "createSource")]
	[Header("Sources")]
	[Nullable(1)]
	[Tooltip("All sources for this provider.")]
	public List<Source> Sources; //Field offset: 0x38
	[Header("Load Behaviour")]
	[Tooltip("Clears all existing bad words on 'Load' (default: true).")]
	public bool ClearOnLoad; //Field offset: 0x40
	[Nullable(1)]
	protected readonly List<String> coRoutines; //Field offset: 0x48
	protected bool loading; //Field offset: 0x50
	[CompilerGenerated]
	private bool <isReady>k__BackingField; //Field offset: 0x51

	public override bool isReady
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public int RegexCount
	{
		 get { } //Length: 276
	}

	protected BaseProvider() { }

	private void Awake() { }

	protected void createSource() { }

	[CompilerGenerated]
	public override bool get_isReady() { }

	public int get_RegexCount() { }

	protected abstract void init() { }

	public abstract void Load() { }

	protected void logNoResourcesAdded() { }

	public abstract void Save() { }

	[CompilerGenerated]
	public override void set_isReady(bool value) { }

}

