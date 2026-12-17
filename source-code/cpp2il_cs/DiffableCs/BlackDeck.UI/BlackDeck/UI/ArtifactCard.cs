namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ArtifactCard : PoolElement
{
	[SerializeField]
	private DownloadImage icon; //Field offset: 0x50
	[SerializeField]
	private RarityFrame rarityFrame; //Field offset: 0x58
	[SerializeField]
	private StarsPanel starsPanel; //Field offset: 0x60
	[SerializeField]
	private DownloadImage setIcon; //Field offset: 0x68
	[SerializeField]
	private TMP_Text levelText; //Field offset: 0x70
	[SerializeField]
	private CanvasGroup levelState; //Field offset: 0x78
	[SerializeField]
	private GameObject disabledState; //Field offset: 0x80
	private IFeatureEquipmentCollection _featureEquipmentCollection; //Field offset: 0x88
	private bool _isSetStartScale; //Field offset: 0x90
	private Vector3 _startScale; //Field offset: 0x94

	public ArtifactCard() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public void SetDisabledState(bool isDisabledState) { }

	public void SetRarityColor(Color color) { }

	public void SetScale(Vector3 vector3) { }

	public void Setup(IDataModelEquipment dataEquipment) { }

	public void Setup(IDataModelEquipment dataEquipment, string customName) { }

}

