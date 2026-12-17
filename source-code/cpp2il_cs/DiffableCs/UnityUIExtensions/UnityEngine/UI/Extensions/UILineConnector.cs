namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/UI Line Connector")]
[ExecuteInEditMode]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(UILineRenderer))]
public class UILineConnector : MonoBehaviour
{
	public RectTransform[] transforms; //Field offset: 0x20
	private Vector3[] previousPositions; //Field offset: 0x28
	private RectTransform canvas; //Field offset: 0x30
	private RectTransform rt; //Field offset: 0x38
	private UILineRenderer lr; //Field offset: 0x40

	public UILineConnector() { }

	private void Awake() { }

	private void Update() { }

}

