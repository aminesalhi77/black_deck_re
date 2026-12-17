namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardBooster : MonoBehaviour
{
	[SerializeField]
	private CanvasGroup canvasGroup; //Field offset: 0x20
	[SerializeField]
	private TMP_Text boosterLabel; //Field offset: 0x28

	public CardBooster() { }

	public void Hide() { }

	public void Setup(IConfigLootFactorMiniGame busterConfig) { }

	public void Show() { }

}

