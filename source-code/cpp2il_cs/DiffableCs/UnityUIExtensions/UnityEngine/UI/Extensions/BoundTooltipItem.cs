namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Bound Tooltip/Bound Tooltip Item")]
[Nullable(0)]
[NullableContext(1)]
public class BoundTooltipItem : MonoBehaviour
{
	private static BoundTooltipItem instance; //Field offset: 0x0
	public Text TooltipText; //Field offset: 0x20
	public Vector3 ToolTipOffset; //Field offset: 0x28

	public static BoundTooltipItem Instance
	{
		 get { } //Length: 212
	}

	public bool IsActive
	{
		 get { } //Length: 32
	}

	public BoundTooltipItem() { }

	private void Awake() { }

	public static BoundTooltipItem get_Instance() { }

	public bool get_IsActive() { }

	public void HideTooltip() { }

	public void ShowTooltip(string text, Vector3 pos) { }

}

