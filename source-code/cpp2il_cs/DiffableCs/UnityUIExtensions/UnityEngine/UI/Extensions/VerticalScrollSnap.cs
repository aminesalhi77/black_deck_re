namespace UnityEngine.UI.Extensions;

[AddComponentMenu("Layout/Extensions/Vertical Scroll Snap")]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(ScrollRect))]
public class VerticalScrollSnap : ScrollSnapBase
{
	private bool updated; //Field offset: 0x108

	public VerticalScrollSnap() { }

	public void AddChild(GameObject GO) { }

	public void AddChild(GameObject GO, bool WorldPositionStays) { }

	public void DistributePages() { }

	private bool IsRectMovingSlowerThanThreshold(float startingSpeed) { }

	private void OnEnable() { }

	public virtual void OnEndDrag(PointerEventData eventData) { }

	private void OnRectTransformDimensionsChange() { }

	public void RemoveAllChildren(out GameObject[] ChildrenRemoved) { }

	public void RemoveAllChildren(bool WorldPositionStays, out GameObject[] ChildrenRemoved) { }

	public void RemoveChild(int index, out GameObject ChildRemoved) { }

	public void RemoveChild(int index, bool WorldPositionStays, out GameObject ChildRemoved) { }

	private void SetScrollContainerPosition() { }

	private void Start() { }

	private void Update() { }

	public void UpdateLayout() { }

}

