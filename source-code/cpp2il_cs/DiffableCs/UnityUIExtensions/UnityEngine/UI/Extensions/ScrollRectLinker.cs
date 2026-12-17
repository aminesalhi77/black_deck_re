namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/ScrollRectLinker")]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(ScrollRect))]
public class ScrollRectLinker : MonoBehaviour
{
	public bool clamp; //Field offset: 0x20
	[SerializeField]
	private ScrollRect controllingScrollRect; //Field offset: 0x28
	private ScrollRect scrollRect; //Field offset: 0x30

	public ScrollRectLinker() { }

	private void Awake() { }

	private void MirrorPos(Vector2 scrollPos) { }

}

