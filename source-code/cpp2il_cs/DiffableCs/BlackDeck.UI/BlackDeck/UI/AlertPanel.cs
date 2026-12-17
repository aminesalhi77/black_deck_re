namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class AlertPanel : BaseElement
{
	[SerializeField]
	private Alert alert; //Field offset: 0x30
	[SerializeField]
	[Space]
	private List<AlertType> alertTypes; //Field offset: 0x38
	[SerializeField]
	private List<String> alertsByName; //Field offset: 0x40
	private bool _isListening; //Field offset: 0x48
	private bool _needUpdate; //Field offset: 0x49
	private IFeatureAlerts _featureAlerts; //Field offset: 0x50

	public override IEnumerable<AlertType> AlertTypes
	{
		 get { } //Length: 8
	}

	public bool HasAlert
	{
		 get { } //Length: 24
	}

	public AlertPanel() { }

	public override IEnumerable<AlertType> get_AlertTypes() { }

	public bool get_HasAlert() { }

	private int GetCounter() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public virtual void ResetElement() { }

	public void SetDirty() { }

	public void Setup(String[] alerts) { }

	private void Setup() { }

	private void Update() { }

	private void UpdateAlert() { }

}

