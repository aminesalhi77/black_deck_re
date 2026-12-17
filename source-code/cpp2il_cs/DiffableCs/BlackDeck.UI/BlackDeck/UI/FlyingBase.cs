namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public abstract class FlyingBase : PoolElement
{
	[SerializeField]
	private DownloadImage image; //Field offset: 0x50

	protected FlyingBase() { }

	public virtual void ResetElement() { }

	public void SetSprite(string spriteName) { }

}

