namespace SRDebugger.UI.Other;

[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(Canvas))]
public class ConfigureCanvasFromSettings : SRMonoBehaviour
{
	private Canvas _canvas; //Field offset: 0x30
	private CanvasScaler _canvasScaler; //Field offset: 0x38
	private float _originalScale; //Field offset: 0x40
	private float _lastSetScale; //Field offset: 0x44
	private Settings _settings; //Field offset: 0x48

	public ConfigureCanvasFromSettings() { }

	private void OnDestroy() { }

	private void SettingsOnPropertyChanged(object sender, PropertyChangedEventArgs propertyChangedEventArgs) { }

	private void Start() { }

}

