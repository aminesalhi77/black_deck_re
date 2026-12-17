namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class UISayKitAdInfoItem : MonoBehaviour
{
	public Text adTime; //Field offset: 0x20
	public Text adType; //Field offset: 0x28
	public Text adNetwork; //Field offset: 0x30
	public Text creativeId; //Field offset: 0x38

	public UISayKitAdInfoItem() { }

	public void CopyAdInfoToClipboard() { }

}

