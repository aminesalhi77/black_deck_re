namespace Lofelt.NiceVibrations;

[AddComponentMenu("Nice Vibrations/Haptic Receiver")]
public class HapticReceiver : MonoBehaviour, ISerializationCallbackReceiver
{
	[Range(0, 5)]
	[SerializeField]
	private float _outputLevel; //Field offset: 0x20
	[SerializeField]
	private bool _hapticsEnabled; //Field offset: 0x24

	[DefaultValue(True)]
	public bool hapticsEnabled
	{
		 get { } //Length: 136
		 set { } //Length: 84
	}

	[DefaultValue(1)]
	public float outputLevel
	{
		 get { } //Length: 136
		 set { } //Length: 92
	}

	public HapticReceiver() { }

	public bool get_hapticsEnabled() { }

	public float get_outputLevel() { }

	public override void OnAfterDeserialize() { }

	private void OnApplicationFocus(bool hasFocus) { }

	public override void OnBeforeSerialize() { }

	private void OnDestroy() { }

	public void set_hapticsEnabled(bool value) { }

	public void set_outputLevel(float value) { }

	private void Start() { }

}

