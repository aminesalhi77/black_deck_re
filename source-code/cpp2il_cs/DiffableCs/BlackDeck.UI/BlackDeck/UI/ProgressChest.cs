namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ProgressChest : PoolElement
{
	[SerializeField]
	private TMP_Text countText; //Field offset: 0x50
	[SerializeField]
	private DownloadImage chestIcon; //Field offset: 0x58
	[SerializeField]
	private GameObject lightState; //Field offset: 0x60
	[SerializeField]
	private DefaultButton button; //Field offset: 0x68
	private IFeaturePackage _featurePackage; //Field offset: 0x70
	private string _chest; //Field offset: 0x78
	private bool _isCountTextNotNull; //Field offset: 0x80
	private bool _isChestIconNotNull; //Field offset: 0x81
	private bool _isLightNotNull; //Field offset: 0x82
	private bool _isButtonNotNull; //Field offset: 0x83

	public string Chest
	{
		 get { } //Length: 8
	}

	public ProgressChest() { }

	public string get_Chest() { }

	public void OnChestTap() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public void SetLightState(bool isLightState) { }

	public void Setup(string chest, string text = "", bool isButton = true) { }

}

