namespace SRDebugger.UI.Controls;

[Nullable(0)]
[NullableContext(1)]
public class ProfilerEnableControl : SRMonoBehaviourEx
{
	private bool _previousState; //Field offset: 0x30
	[RequiredField]
	public Text ButtonText; //Field offset: 0x38
	[RequiredField]
	public Button EnableButton; //Field offset: 0x40
	[RequiredField]
	public Text Text; //Field offset: 0x48

	public ProfilerEnableControl() { }

	protected virtual void Start() { }

	public void ToggleProfiler() { }

	protected virtual void Update() { }

	protected void UpdateLabels() { }

}

