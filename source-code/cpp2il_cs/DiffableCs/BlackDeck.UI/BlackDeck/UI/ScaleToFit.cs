namespace BlackDeck.UI;

[ExecuteInEditMode]
public class ScaleToFit : MonoBehaviour
{
	private enum FitMode
	{
		Height = 0,
		Width = 1,
	}

	[SerializeField]
	private FitMode fitMode; //Field offset: 0x20
	[SerializeField]
	private float designWidth; //Field offset: 0x24
	[SerializeField]
	private float designHeight; //Field offset: 0x28
	[Nullable(1)]
	private RectTransform _rect; //Field offset: 0x30

	public ScaleToFit() { }

	private void Awake() { }

	private void CalculateAndApplyScaling() { }

	private void LateUpdate() { }

	private void Update() { }

}

