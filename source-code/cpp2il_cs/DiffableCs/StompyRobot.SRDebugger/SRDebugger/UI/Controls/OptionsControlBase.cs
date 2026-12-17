namespace SRDebugger.UI.Controls;

[Nullable(0)]
[NullableContext(1)]
public abstract class OptionsControlBase : SRMonoBehaviourEx
{
	private bool _selectionModeEnabled; //Field offset: 0x30
	[RequiredField]
	public Toggle SelectionModeToggle; //Field offset: 0x38
	public OptionDefinition Option; //Field offset: 0x40

	public bool IsSelected
	{
		 get { } //Length: 28
		 set { } //Length: 220
	}

	public bool SelectionModeEnabled
	{
		 get { } //Length: 8
		 set { } //Length: 256
	}

	protected OptionsControlBase() { }

	protected virtual void Awake() { }

	public bool get_IsSelected() { }

	public bool get_SelectionModeEnabled() { }

	protected virtual void OnEnable() { }

	public override void Refresh() { }

	public void set_IsSelected(bool value) { }

	public void set_SelectionModeEnabled(bool value) { }

}

