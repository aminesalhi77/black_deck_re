namespace SRDebugger.UI.Other;

public class ErrorNotifier : MonoBehaviour
{
	private const float DisplayTime = 6; //Field offset: 0x0
	[Nullable(1)]
	[SerializeField]
	private Animator _animator; //Field offset: 0x20
	private int _triggerHash; //Field offset: 0x28
	private float _hideTime; //Field offset: 0x2C
	private bool _isShowing; //Field offset: 0x30
	private bool _queueWarning; //Field offset: 0x31

	public bool IsVisible
	{
		 get { } //Length: 8
	}

	public ErrorNotifier() { }

	private void Awake() { }

	public bool get_IsVisible() { }

	public void ShowErrorWarning() { }

	private void Update() { }

}

