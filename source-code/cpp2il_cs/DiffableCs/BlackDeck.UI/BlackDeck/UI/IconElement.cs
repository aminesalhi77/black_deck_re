namespace BlackDeck.UI;

public class IconElement : PoolElement
{
	private const float IconFrontScale = 1.5; //Field offset: 0x0
	[Nullable(1)]
	[SerializeField]
	private DownloadImage icon; //Field offset: 0x50

	public IconElement() { }

	public virtual void ResetElement() { }

	public void Setup(bool isBack, int iconNumber) { }

}

