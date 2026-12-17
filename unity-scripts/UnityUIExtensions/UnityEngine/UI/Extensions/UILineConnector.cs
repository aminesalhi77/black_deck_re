namespace UnityEngine.UI.Extensions;

[ExecuteInEditMode]
[RequireComponent(typeof(UILineRenderer))]
[AddComponentMenu("UI/Extensions/UI Line Connector")]
public class UILineConnector : MonoBehaviour
{
	public RectTransform[] transforms;

	private Vector3[] previousPositions;

	private RectTransform canvas;

	private RectTransform rt;

	private UILineRenderer lr;

	private void Awake()
	{
	}

	private void Update()
	{
	}
}
