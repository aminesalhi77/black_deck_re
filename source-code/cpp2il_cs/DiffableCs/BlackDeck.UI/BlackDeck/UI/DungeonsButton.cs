namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class DungeonsButton : MonoBehaviour
{
	[SerializeField]
	private GameObject activeButton; //Field offset: 0x20
	[SerializeField]
	private GameObject lockedButton; //Field offset: 0x28
	[SerializeField]
	[Space]
	private TextMeshProUGUI lockText; //Field offset: 0x30
	private string ketEvent; //Field offset: 0x38
	private string lockTextRankCache; //Field offset: 0x40
	private string lockTextStageCache; //Field offset: 0x48
	private IFeatureRank _featureRank; //Field offset: 0x50

	public DungeonsButton() { }

	private void OnDestroy() { }

	private void Start() { }

	public void UpdateState() { }

}

