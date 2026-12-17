namespace UnityEngine.Rendering;

[Nullable(0)]
[NullableContext(1)]
internal class DebugActionDesc
{
	public string axisTrigger; //Field offset: 0x10
	public List<String[]> buttonTriggerList; //Field offset: 0x18
	public List<KeyCode[]> keyTriggerList; //Field offset: 0x20
	public DebugActionRepeatMode repeatMode; //Field offset: 0x28
	public float repeatDelay; //Field offset: 0x2C

	public DebugActionDesc() { }

}

