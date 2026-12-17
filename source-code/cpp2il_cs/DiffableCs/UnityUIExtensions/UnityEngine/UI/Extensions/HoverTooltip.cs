namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/HoverTooltip")]
[Nullable(0)]
[NullableContext(1)]
public class HoverTooltip : MonoBehaviour
{
	public int horizontalPadding; //Field offset: 0x20
	public int verticalPadding; //Field offset: 0x24
	public Text thisText; //Field offset: 0x28
	public HorizontalLayoutGroup hlG; //Field offset: 0x30
	public RectTransform bgImage; //Field offset: 0x38
	private Image bgImageSource; //Field offset: 0x40
	private bool firstUpdate; //Field offset: 0x48
	private bool inside; //Field offset: 0x49
	private RenderMode GUIMode; //Field offset: 0x4C
	private Camera GUICamera; //Field offset: 0x50
	private Vector3 lowerLeft; //Field offset: 0x58
	private Vector3 upperRight; //Field offset: 0x64
	private float currentYScaleFactor; //Field offset: 0x70
	private float currentXScaleFactor; //Field offset: 0x74
	private float defaultYOffset; //Field offset: 0x78
	private float defaultXOffset; //Field offset: 0x7C
	private float tooltipRealHeight; //Field offset: 0x80
	private float tooltipRealWidth; //Field offset: 0x84

	public HoverTooltip() { }

	public void ActivateTooltipVisibility() { }

	public void HideTooltip() { }

	public void HideTooltipVisibility() { }

	private void LayoutInit() { }

	private void NewTooltip() { }

	public void OnScreenSpaceCamera() { }

	public void SetTooltip(string text) { }

	public void SetTooltip(String[] texts) { }

	public void SetTooltip(string text, bool test) { }

	private void Start() { }

	private void Update() { }

}

