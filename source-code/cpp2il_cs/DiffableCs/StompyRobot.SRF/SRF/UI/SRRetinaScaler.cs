namespace SRF.UI;

[AddComponentMenu("SRF/UI/Retina Scaler")]
[RequireComponent(typeof(CanvasScaler))]
public class SRRetinaScaler : SRMonoBehaviour
{
	[SerializeField]
	private bool _disablePixelPerfect; //Field offset: 0x30
	[SerializeField]
	private int _designDpi; //Field offset: 0x34
	private float _lastDpi; //Field offset: 0x38

	public SRRetinaScaler() { }

	private void ApplyScaling() { }

	private void Start() { }

	private void Update() { }

}

