namespace SRDebugger.UI.Other;

public class LoadingSpinnerBehaviour : SRMonoBehaviour
{
	private float _dt; //Field offset: 0x30
	public int FrameCount; //Field offset: 0x34
	public float SpinDuration; //Field offset: 0x38

	public LoadingSpinnerBehaviour() { }

	private void Update() { }

}

