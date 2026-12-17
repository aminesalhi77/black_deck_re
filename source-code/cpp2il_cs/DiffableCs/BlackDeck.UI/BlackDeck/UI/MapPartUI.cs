namespace BlackDeck.UI;

public class MapPartUI : PoolElement
{
	[Nullable(1)]
	[SerializeField]
	private DownloadImage image; //Field offset: 0x50

	public MapPartUI() { }

	public virtual void ResetElement() { }

	public void Setup(int index) { }

}

