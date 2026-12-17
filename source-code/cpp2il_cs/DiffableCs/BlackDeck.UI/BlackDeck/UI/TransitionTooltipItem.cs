namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TransitionTooltipItem : PoolElement
{
	[SerializeField]
	[Space]
	private TMP_Text label; //Field offset: 0x50
	[SerializeField]
	private DownloadImage icon; //Field offset: 0x58
	[SerializeField]
	[Space]
	private Shadow iconShadow; //Field offset: 0x60
	private Action<RectTransform> _action; //Field offset: 0x68
	[CompilerGenerated]
	private TransitionTooltipItemType <ItemType>k__BackingField; //Field offset: 0x70

	public private TransitionTooltipItemType ItemType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public TransitionTooltipItem() { }

	[CompilerGenerated]
	public TransitionTooltipItemType get_ItemType() { }

	public void OnButtonClick() { }

	public virtual void ResetElement() { }

	[CompilerGenerated]
	private void set_ItemType(TransitionTooltipItemType value) { }

	public void SetStateShadow(bool state) { }

	public void Setup(string spriteName, string text, Action<RectTransform> action, TransitionTooltipItemType type = 0) { }

}

