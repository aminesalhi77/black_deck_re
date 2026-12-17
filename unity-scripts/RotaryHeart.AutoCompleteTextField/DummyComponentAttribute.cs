using UnityEngine;

public class DummyComponentAttribute : MonoBehaviour
{
	[DummyProperty(true)]
	public string dummyEditorField3;

	public string textField;

	[DummyProperty(false)]
	public string dummyEditorField2;

	private void Start()
	{
	}

	private void Update()
	{
	}
}
