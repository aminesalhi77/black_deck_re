namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SetInfoIcon : PoolElement
{
	[SerializeField]
	private DownloadImage iconImage; //Field offset: 0x50

	public SetInfoIcon() { }

	public virtual void ResetElement() { }

	public void Setup(IConfigSetEquipment configSetEquipment) { }

}

