namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SummonChip3dWindow : BaseWindow
{
	[SerializeField]
	private Summon3dChipWidget summon3dChipWidget; //Field offset: 0x118
	[SerializeField]
	private Vector2 sizeDelta; //Field offset: 0x120

	public Summon3dChipWidget Summon3dChipWidget
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public SummonChip3dWindow() { }

	public Summon3dChipWidget get_Summon3dChipWidget() { }

	public virtual WindowType get_WindowType() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

}

