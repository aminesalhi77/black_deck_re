namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class WheelOfFortuneReward : BaseElement
{
	[SerializeField]
	private UIShadow shadow; //Field offset: 0x30
	[SerializeField]
	private DownloadImage icon; //Field offset: 0x38
	[SerializeField]
	private TMP_Text label; //Field offset: 0x40
	[SerializeField]
	private Vector2 effectDistance; //Field offset: 0x48

	public WheelOfFortuneReward() { }

	public virtual void ResetElement() { }

	public void Setup(string spriteName, string text) { }

	public void UpdateShadow() { }

}

