namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Tooltip/Tooltip")]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(RectTransform))]
public class ToolTip : MonoBehaviour
{
	private static ToolTip instance; //Field offset: 0x0
	private Text _text; //Field offset: 0x20
	private RectTransform _rectTransform; //Field offset: 0x28
	private RectTransform canvasRectTransform; //Field offset: 0x30
	[Tooltip("The canvas used by the tooltip as positioning and scaling reference. Should usually be the root Canvas of the hierarchy this component is in")]
	public Canvas canvas; //Field offset: 0x38
	[Tooltip("Sets if tooltip triggers will run ForceUpdateCanvases and refresh the tooltip's layout group (if any) when hovered, in order to prevent momentousness misplacement sometimes caused by ContentSizeFitters")]
	public bool tooltipTriggersCanForceCanvasUpdate; //Field offset: 0x40
	private LayoutGroup _layoutGroup; //Field offset: 0x48
	private bool _inside; //Field offset: 0x50
	private float width; //Field offset: 0x54
	private float height; //Field offset: 0x58
	public float YShift; //Field offset: 0x5C
	public float xShift; //Field offset: 0x60
	[HideInInspector]
	public RenderMode guiMode; //Field offset: 0x64
	private Camera _guiCamera; //Field offset: 0x68
	private Vector3 screenLowerLeft; //Field offset: 0x70
	private Vector3 screenUpperRight; //Field offset: 0x7C
	private Vector3 shiftingVector; //Field offset: 0x88
	private Vector3 baseTooltipPos; //Field offset: 0x94
	private Vector3 newTTPos; //Field offset: 0xA0
	private Vector3 adjustedNewTTPos; //Field offset: 0xAC
	private Vector3 adjustedTTLocalPos; //Field offset: 0xB8
	private Vector3 shifterForBorders; //Field offset: 0xC4
	private float borderTest; //Field offset: 0xD0

	public Camera GuiCamera
	{
		 get { } //Length: 128
	}

	public static ToolTip Instance
	{
		 get { } //Length: 212
	}

	public ToolTip() { }

	public void Awake() { }

	public void ContextualTooltipUpdate(bool refreshCanvasesBeforeGettingSize = false) { }

	public Camera get_GuiCamera() { }

	public static ToolTip get_Instance() { }

	public void HideTooltip() { }

	public void OnScreenSpaceCamera(bool refreshCanvasesBeforeGettingSize = false) { }

	public void OnScreenSpaceOverlay(bool refreshCanvasesBeforeGettingSize = false) { }

	public void RefreshTooltipSize() { }

	private void Reset() { }

	public void SetTooltip(string ttext) { }

	public void SetTooltip(string ttext, Vector3 basePos, bool refreshCanvasesBeforeGetSize = false) { }

	private void Update() { }

}

