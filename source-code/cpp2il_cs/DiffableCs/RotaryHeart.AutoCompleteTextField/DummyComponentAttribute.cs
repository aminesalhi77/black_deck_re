//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
public class DummyComponentAttribute : MonoBehaviour
{
	[DummyProperty(True)]
	public string dummyEditorField3; //Field offset: 0x20
	public string textField; //Field offset: 0x28
	[DummyProperty(False)]
	public string dummyEditorField2; //Field offset: 0x30

	public DummyComponentAttribute() { }

	private void Start() { }

	private void Update() { }

}

