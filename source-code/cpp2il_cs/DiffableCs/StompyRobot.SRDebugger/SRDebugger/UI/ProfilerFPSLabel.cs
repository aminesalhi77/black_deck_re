namespace SRDebugger.UI;

[Nullable(0)]
[NullableContext(1)]
public class ProfilerFPSLabel : SRMonoBehaviourEx
{
	private float _nextUpdate; //Field offset: 0x30
	[Import]
	private IProfilerService _profilerService; //Field offset: 0x38
	public float UpdateFrequency; //Field offset: 0x40
	[RequiredField]
	[SerializeField]
	private Text _text; //Field offset: 0x48

	public ProfilerFPSLabel() { }

	private void Refresh() { }

	protected virtual void Update() { }

}

