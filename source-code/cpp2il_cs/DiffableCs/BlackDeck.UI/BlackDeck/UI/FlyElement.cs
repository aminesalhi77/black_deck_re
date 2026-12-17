namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class FlyElement : PoolElement
{
	[SerializeField]
	private SpriteAnimation spriteAnim; //Field offset: 0x50

	public Image Image
	{
		 get { } //Length: 28
	}

	public FlyElement() { }

	public Image get_Image() { }

	public virtual void OnGetInPool() { }

	public virtual void OnReturnToPool() { }

}

