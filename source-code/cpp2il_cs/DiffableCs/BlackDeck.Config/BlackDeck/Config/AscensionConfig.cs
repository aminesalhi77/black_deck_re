namespace BlackDeck.Config;

public class AscensionConfig : IConfigAscension
{
	public float StrengthMultiplier; //Field offset: 0x10
	public float AccuracyModifier; //Field offset: 0x14
	public float SpellBlockModifier; //Field offset: 0x18
	public float CritChanceModifier; //Field offset: 0x1C
	public float CritDamageModifier; //Field offset: 0x20
	public float AntiCritChanceModifier; //Field offset: 0x24
	public float AntiCritDamageModifier; //Field offset: 0x28

	private override float BlackDeck.IConfigAscension.AccuracyModifier
	{
		private get { } //Length: 8
	}

	private override float BlackDeck.IConfigAscension.AntiCritChanceModifier
	{
		private get { } //Length: 8
	}

	private override float BlackDeck.IConfigAscension.AntiCritDamageModifier
	{
		private get { } //Length: 8
	}

	private override float BlackDeck.IConfigAscension.CritChanceModifier
	{
		private get { } //Length: 8
	}

	private override float BlackDeck.IConfigAscension.CritDamageModifier
	{
		private get { } //Length: 8
	}

	private override float BlackDeck.IConfigAscension.SpellBlockModifier
	{
		private get { } //Length: 8
	}

	private override float BlackDeck.IConfigAscension.StrengthMultiplier
	{
		private get { } //Length: 8
	}

	public AscensionConfig() { }

	private override float BlackDeck.IConfigAscension.get_AccuracyModifier() { }

	private override float BlackDeck.IConfigAscension.get_AntiCritChanceModifier() { }

	private override float BlackDeck.IConfigAscension.get_AntiCritDamageModifier() { }

	private override float BlackDeck.IConfigAscension.get_CritChanceModifier() { }

	private override float BlackDeck.IConfigAscension.get_CritDamageModifier() { }

	private override float BlackDeck.IConfigAscension.get_SpellBlockModifier() { }

	private override float BlackDeck.IConfigAscension.get_StrengthMultiplier() { }

}

