namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ImageElement : PoolElement
{
	[SerializeField]
	private DownloadImage image; //Field offset: 0x50

	public ImageElement() { }

	public virtual void ResetElement() { }

	public void Setup(string sprite, float width, float height) { }

}

