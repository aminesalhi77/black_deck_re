namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Selection Box")]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(Canvas))]
public class SelectionBox : MonoBehaviour
{
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
	internal class SelectionEvent : UnityEvent<IBoxSelectable[]>
	{

		public SelectionEvent() { }

	}

	public Color color; //Field offset: 0x20
	public Sprite art; //Field offset: 0x30
	private Vector2 origin; //Field offset: 0x38
	public RectTransform selectionMask; //Field offset: 0x40
	private RectTransform boxRect; //Field offset: 0x48
	private IBoxSelectable[] selectables; //Field offset: 0x50
	private MonoBehaviour[] selectableGroup; //Field offset: 0x58
	private IBoxSelectable clickedBeforeDrag; //Field offset: 0x60
	private IBoxSelectable clickedAfterDrag; //Field offset: 0x68
	public SelectionEvent onSelectionChange; //Field offset: 0x70

	public SelectionBox() { }

	private void ApplyPreSelections() { }

	private void ApplySingleClickDeselection() { }

	private void BeginSelection() { }

	private void CreateBoxRect() { }

	private void DragSelection() { }

	private void EndSelection() { }

	public IBoxSelectable[] GetAllSelected() { }

	private Camera GetScreenPointCamera(RectTransform rectTransform) { }

	private Vector2 GetScreenPointOfSelectable(IBoxSelectable selectable) { }

	private IBoxSelectable GetSelectableAtMousePosition() { }

	private bool PointIsValidAgainstSelectionMask(Vector2 screenPoint) { }

	private void ResetBoxRect() { }

	private void SetSelectableGroup(IEnumerable<MonoBehaviour> behaviourCollection) { }

	private void Start() { }

	private void Update() { }

	private void ValidateCanvas() { }

}

