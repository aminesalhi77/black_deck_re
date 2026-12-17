namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ArtifactInfoPopUp : InfoPopUp
{
	[SerializeField]
	private ArtifactInfo artifactInfo; //Field offset: 0x1B8

	public ArtifactInfoPopUp() { }

	protected virtual List<GameObject> GetTapGameObjects() { }

	public void Setup(IDataModelEquipment equipment, RectTransform rect) { }

	public void Setup(IDataModelEquipment equipment, IDeckCard deckCard, RectTransform rect) { }

}

