namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class IconTab : PoolElement
{
	[SerializeField]
	private SwapStateButton button; //Field offset: 0x50
	[SerializeField]
	private DownloadImage icon; //Field offset: 0x58

	public SwapStateButton Button
	{
		 get { } //Length: 8
	}

	public IconTab() { }

	public SwapStateButton get_Button() { }

	public virtual void ResetElement() { }

	public void Setup(string spriteName) { }

}

