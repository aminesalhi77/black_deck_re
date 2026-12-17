namespace UnityEngine.UI;

[AddComponentMenu("UI/Extensions/Extensions Toggle Group")]
[DisallowMultipleComponent]
[Nullable(0)]
[NullableContext(1)]
public class ExtensionsToggleGroup : UIBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<ExtensionsToggle> <>9__18_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<ExtensionsToggle, Boolean> <>9__19_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <ActiveToggles>b__19_0(ExtensionsToggle x) { }

		internal bool <AnyTogglesOn>b__18_0(ExtensionsToggle x) { }

	}

	[NullableContext(0)]
	internal class ToggleGroupEvent : UnityEvent<Boolean>
	{

		public ToggleGroupEvent() { }

	}

	[SerializeField]
	private bool m_AllowSwitchOff; //Field offset: 0x20
	private List<ExtensionsToggle> m_Toggles; //Field offset: 0x28
	public ToggleGroupEvent onToggleGroupChanged; //Field offset: 0x30
	public ToggleGroupEvent onToggleGroupToggleChanged; //Field offset: 0x38
	[CompilerGenerated]
	private ExtensionsToggle <SelectedToggle>k__BackingField; //Field offset: 0x40

	public bool AllowSwitchOff
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public private ExtensionsToggle SelectedToggle
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	protected ExtensionsToggleGroup() { }

	public IEnumerable<ExtensionsToggle> ActiveToggles() { }

	public bool AnyTogglesOn() { }

	public bool get_AllowSwitchOff() { }

	[CompilerGenerated]
	public ExtensionsToggle get_SelectedToggle() { }

	public void HasAToggleFlipped(bool value) { }

	public void HasTheGroupToggle(bool value) { }

	private void NotifyToggleChanged(bool isOn) { }

	public void NotifyToggleOn(ExtensionsToggle toggle) { }

	public void RegisterToggle(ExtensionsToggle toggle) { }

	public void set_AllowSwitchOff(bool value) { }

	[CompilerGenerated]
	private void set_SelectedToggle(ExtensionsToggle value) { }

	public void SetAllTogglesOff() { }

	public void UnregisterToggle(ExtensionsToggle toggle) { }

	private void ValidateToggleIsInGroup(ExtensionsToggle toggle) { }

}

