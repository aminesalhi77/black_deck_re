namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class UISayKitVersionItem : MonoBehaviour
{
	public Text titleText; //Field offset: 0x20
	public Text descriptionText; //Field offset: 0x28
	public Button selectButton; //Field offset: 0x30
	private bool _initialized; //Field offset: 0x38

	public UISayKitVersionItem() { }

	private void OnSelectButtonClicked() { }

	private void Start() { }

}

