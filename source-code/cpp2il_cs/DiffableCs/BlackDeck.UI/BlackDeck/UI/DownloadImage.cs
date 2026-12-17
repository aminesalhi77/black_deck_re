namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class DownloadImage : BaseElement
{
	[SerializeField]
	private Image image; //Field offset: 0x30
	[SerializeField]
	private GameObject loadingUniversalState; //Field offset: 0x38
	private IAssets _assets; //Field offset: 0x40
	private IFeatureDownloadManager _featureDownloadManager; //Field offset: 0x48
	private string _spriteName; //Field offset: 0x50
	private string _group; //Field offset: 0x58
	private bool _isSubscribe; //Field offset: 0x60
	private Action _onSetupCallback; //Field offset: 0x68

	public Image Image
	{
		 get { } //Length: 8
	}

	public Material Material
	{
		 get { } //Length: 36
	}

	public DownloadImage() { }

	public Image get_Image() { }

	public Material get_Material() { }

	public virtual void OnCreate() { }

	private void OnDownloadComplete(string spriteName) { }

	private void OnDownloadCompleteGroup(string group) { }

	public virtual void ResetElement() { }

	public void SetColor(Color color) { }

	public void SetMaterial(Material material) { }

	public void SetNativeSize() { }

	public void SetSizeDelta(Vector2 vector2) { }

	public void Setup(string spriteName, Action onSetupCallback = null) { }

	public void UpdateSizeDelta() { }

}

