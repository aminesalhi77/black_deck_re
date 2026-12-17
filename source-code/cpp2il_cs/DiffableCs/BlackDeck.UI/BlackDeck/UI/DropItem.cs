namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class DropItem : PoolElement
{
	[SerializeField]
	private ArtifactCard artifactCard; //Field offset: 0x50
	[SerializeField]
	private DropStat[] stats; //Field offset: 0x58
	[SerializeField]
	private GameObject lineState; //Field offset: 0x60
	[SerializeField]
	private GameObject bottomState; //Field offset: 0x68
	[SerializeField]
	private GameObject bottomLineState; //Field offset: 0x70

	public DropItem() { }

	public void Setup(IDataModelEquipment equipment, bool isLine, string customName = "") { }

}

