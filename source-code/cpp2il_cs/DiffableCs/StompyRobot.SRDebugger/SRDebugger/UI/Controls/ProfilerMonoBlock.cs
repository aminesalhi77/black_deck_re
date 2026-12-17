namespace SRDebugger.UI.Controls;

[Nullable(0)]
[NullableContext(1)]
public class ProfilerMonoBlock : SRMonoBehaviourEx
{
	private float _lastRefresh; //Field offset: 0x30
	[RequiredField]
	public Text CurrentUsedText; //Field offset: 0x38
	[RequiredField]
	public GameObject NotSupportedMessage; //Field offset: 0x40
	[RequiredField]
	public Slider Slider; //Field offset: 0x48
	[RequiredField]
	public Text TotalAllocatedText; //Field offset: 0x50
	private bool _isSupported; //Field offset: 0x58

	public ProfilerMonoBlock() { }

	protected virtual void OnEnable() { }

	public void TriggerCollection() { }

	public void TriggerRefresh() { }

	protected virtual void Update() { }

}

