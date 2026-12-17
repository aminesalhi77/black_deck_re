namespace BlackDeck.Battle;

[Nullable(0)]
[NullableContext(1)]
public class BattleCard : IBattleCard
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass31_0
	{
		[Nullable(0)]
		public string effect; //Field offset: 0x10

		public <>c__DisplayClass31_0() { }

		[NullableContext(0)]
		internal bool <GetEffects>b__0(IBattleCardAbilityBase e) { }

	}

	private int _battleCardID; //Field offset: 0x10
	[CompilerGenerated]
	private IDeckCard <DeckCard>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IBattleCardState <State>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <BattleCardIDStr>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private int <SlotID>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IBattleLogics <BattleLogics>k__BackingField; //Field offset: 0x38

	public private override int BattleCardID
	{
		 get { } //Length: 8
		private set { } //Length: 160
	}

	public private override string BattleCardIDStr
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override IBattleLogics BattleLogics
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IConfigCard Config
	{
		 get { } //Length: 164
	}

	public private override IDeckCard DeckCard
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public internal override int SlotID
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public override IBattleCardState State
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattleCard(IDeckCard deckCard, IBattleLogics battleLogics) { }

	public override void CardTransformation(IBattleCardEffect effect, IConfigAbilityTransformation transformationConfig) { }

	public void CreateController(RectTransform rectTransform, bool isDefault = true) { }

	private IDeckCard CreateTransformationDeckCard(IDeckCard statsDeckCard, IDeckCard skillsDeckCard, string cardName, string skinId) { }

	public void DestroyController() { }

	public override int get_BattleCardID() { }

	[CompilerGenerated]
	public override string get_BattleCardIDStr() { }

	[CompilerGenerated]
	public override IBattleLogics get_BattleLogics() { }

	public override IConfigCard get_Config() { }

	[CompilerGenerated]
	public override IDeckCard get_DeckCard() { }

	[CompilerGenerated]
	public override int get_SlotID() { }

	[CompilerGenerated]
	public override IBattleCardState get_State() { }

	public override string GetEffectName() { }

	private List<String> GetEffects() { }

	public override bool IsMatchesTag(string targetTag) { }

	public override bool IsMatchesTags(IReadOnlyList<IAbilitiesTargetTags> targetTags) { }

	public override bool IsMatchesTags(List<String> where, IReadOnlyList<IAbilitiesTargetTags> targetTags) { }

	private void set_BattleCardID(int value) { }

	[CompilerGenerated]
	private void set_BattleCardIDStr(string value) { }

	[CompilerGenerated]
	private void set_DeckCard(IDeckCard value) { }

	[CompilerGenerated]
	internal void set_SlotID(int value) { }

}

