namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/PPIViewer")]
[RequireComponent(typeof(Text))]
public class PPIViewer : MonoBehaviour
{
	[Nullable(1)]
	private Text label; //Field offset: 0x20

	public PPIViewer() { }

	private void Awake() { }

	private void Start() { }

}

