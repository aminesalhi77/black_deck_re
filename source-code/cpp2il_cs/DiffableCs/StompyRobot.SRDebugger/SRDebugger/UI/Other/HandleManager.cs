namespace SRDebugger.UI.Other;

[Nullable(0)]
[NullableContext(1)]
public class HandleManager : SRMonoBehaviour
{
	private bool _hasSet; //Field offset: 0x30
	public GameObject BottomHandle; //Field offset: 0x38
	public GameObject BottomLeftHandle; //Field offset: 0x40
	public GameObject BottomRightHandle; //Field offset: 0x48
	public PinAlignment DefaultAlignment; //Field offset: 0x50
	public GameObject LeftHandle; //Field offset: 0x58
	public GameObject RightHandle; //Field offset: 0x60
	public GameObject TopHandle; //Field offset: 0x68
	public GameObject TopLeftHandle; //Field offset: 0x70
	public GameObject TopRightHandle; //Field offset: 0x78

	public HandleManager() { }

	private void SetActive(GameObject obj, bool active) { }

	public void SetAlignment(PinAlignment alignment) { }

	private void Start() { }

}

