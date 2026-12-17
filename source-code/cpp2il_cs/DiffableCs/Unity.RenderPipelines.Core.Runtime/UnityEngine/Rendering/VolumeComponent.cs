namespace UnityEngine.Rendering;

[Nullable(0)]
[NullableContext(1)]
public class VolumeComponent : ScriptableObject
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<FieldInfo, Int32> <>9__10_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <FindParameters>b__10_0(FieldInfo t) { }

	}

	[NullableContext(0)]
	internal sealed class Indent : PropertyAttribute
	{
		public readonly int relativeAmount; //Field offset: 0x10

		public Indent(int relativeAmount = 1) { }

	}

	public bool active; //Field offset: 0x18
	[CompilerGenerated]
	private string <displayName>k__BackingField; //Field offset: 0x20
	internal readonly List<VolumeParameter> parameterList; //Field offset: 0x28
	private ReadOnlyCollection<VolumeParameter> m_ParameterReadOnlyCollection; //Field offset: 0x30

	public string displayName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ReadOnlyCollection<VolumeParameter> parameters
	{
		 get { } //Length: 116
	}

	public VolumeComponent() { }

	public bool AnyPropertiesIsOverridden() { }

	internal static void FindParameters(object o, List<VolumeParameter> parameters, Func<FieldInfo, Boolean> filter = null) { }

	[CompilerGenerated]
	public string get_displayName() { }

	public ReadOnlyCollection<VolumeParameter> get_parameters() { }

	public virtual int GetHashCode() { }

	protected override void OnDestroy() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public override void Override(VolumeComponent state, float interpFactor) { }

	public void Release() { }

	[CompilerGenerated]
	protected void set_displayName(string value) { }

	public void SetAllOverridesTo(bool state) { }

	internal void SetOverridesTo(IEnumerable<VolumeParameter> enumerable, bool state) { }

}

