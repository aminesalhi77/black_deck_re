namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(CanvasRenderer))]
public class SwapStateButton : DefaultButton
{
	[SerializeField]
	[Space]
	protected List<GameObject> stateObject; //Field offset: 0x128
	private bool state; //Field offset: 0x130

	public bool State
	{
		 get { } //Length: 8
	}

	public SwapStateButton() { }

	protected virtual void Awake() { }

	public bool get_State() { }

	protected virtual void OnPopulateMesh(VertexHelper vh) { }

	public virtual void SetMaterialDirty() { }

	public void SetState(bool isEnable) { }

	public virtual void SetVerticesDirty() { }

	public void SwapState(bool disableRayCast = true) { }

	public void SwapState(bool state, bool disableRayCast = true) { }

	public void SwapStateOff(bool disableRayCast = true) { }

	public void SwapStateOn() { }

}

