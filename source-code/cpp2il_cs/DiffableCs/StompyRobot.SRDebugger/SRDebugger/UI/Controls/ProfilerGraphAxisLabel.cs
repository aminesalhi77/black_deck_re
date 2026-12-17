namespace SRDebugger.UI.Controls;

[RequireComponent(typeof(RectTransform))]
public class ProfilerGraphAxisLabel : SRMonoBehaviourEx
{
	private float _prevFrameTime; //Field offset: 0x30
	private Nullable<Single> _queuedFrameTime; //Field offset: 0x34
	private float _yPosition; //Field offset: 0x3C
	[Nullable(1)]
	[RequiredField]
	public Text Text; //Field offset: 0x40

	public ProfilerGraphAxisLabel() { }

	public void SetValue(float frameTime, float yPosition) { }

	private void SetValueInternal(float frameTime) { }

	protected virtual void Update() { }

}

