namespace SRDebugger.UI.Tabs;

public class ProfilerTabController : SRMonoBehaviourEx
{
	private bool _isDirty; //Field offset: 0x30
	[Nullable(1)]
	[RequiredField]
	public Toggle PinToggle; //Field offset: 0x38

	public ProfilerTabController() { }

	protected virtual void OnEnable() { }

	private void PinToggleValueChanged(bool isOn) { }

	private void Refresh() { }

	protected virtual void Start() { }

	protected virtual void Update() { }

}

