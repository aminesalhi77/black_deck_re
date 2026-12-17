namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Pagination Manager")]
[Nullable(0)]
[NullableContext(1)]
public class PaginationManager : ToggleGroup
{
	private List<Toggle> m_PaginationChildren; //Field offset: 0x30
	[SerializeField]
	private ScrollSnapBase scrollSnap; //Field offset: 0x38
	private bool isAClick; //Field offset: 0x40

	public int CurrentPage
	{
		 get { } //Length: 28
	}

	protected PaginationManager() { }

	public int get_CurrentPage() { }

	public void GoToScreen(int pageNo) { }

	private void OnPageChangeEnd(int pageNo) { }

	public void ResetPaginationChildren() { }

	private void SetToggleGraphics(int pageNo) { }

	protected virtual void Start() { }

	private void ToggleClick(Toggle target) { }

	private void ToggleClick(bool toggle) { }

	private void ToggleClick(int target) { }

}

