namespace Lofelt.NiceVibrations;

public class HapticClip : ScriptableObject
{
	[Nullable(1)]
	[SerializeField]
	public Byte[] json; //Field offset: 0x18
	[SerializeField]
	public GamepadRumble gamepadRumble; //Field offset: 0x20

	public HapticClip() { }

}

