namespace BlackDeck.Battle;

[Nullable(0)]
[NullableContext(1)]
public class BattleCardArray
{
	[CompilerGenerated]
	private BattleCard <Card>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <LeaderSlot>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly RectTransform <RectTransform>k__BackingField; //Field offset: 0x20

	public private BattleCard Card
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool LeaderSlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	private RectTransform RectTransform
	{
		[CompilerGenerated]
		private get { } //Length: 8
	}

	public BattleCardArray(RectTransform rectTransform) { }

	public void ClearCard() { }

	[CompilerGenerated]
	public BattleCard get_Card() { }

	[CompilerGenerated]
	public bool get_LeaderSlot() { }

	[CompilerGenerated]
	private RectTransform get_RectTransform() { }

	[CompilerGenerated]
	private void set_Card(BattleCard value) { }

	[CompilerGenerated]
	public void set_LeaderSlot(bool value) { }

	public void SetCard(int slot, BattleCard card, bool isDefault = true) { }

}

