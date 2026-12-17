namespace BlackDeck;

[CreateAssetMenu(fileName = "ConfigMailLetter", menuName = "ScriptableObject/Mail/Letter/ConfigMailLetter", order = 1)]
[Nullable(0)]
[NullableContext(1)]
public class MailLetterConfig : ScriptableObject
{
	[DefaultValue(null)]
	public string id; //Field offset: 0x18
	[DefaultValue(null)]
	public string text; //Field offset: 0x20
	[DefaultValue(null)]
	public string title; //Field offset: 0x28
	[DefaultValue(null)]
	public string type; //Field offset: 0x30
	[DefaultValue(null)]
	public string user_ids; //Field offset: 0x38
	[Space]
	[Space]
	public float duration; //Field offset: 0x40
	[DefaultValue(null)]
	public string start_date; //Field offset: 0x48
	[DefaultValue(null)]
	public string end_date; //Field offset: 0x50
	[DefaultValue(null)]
	[Space]
	[Space]
	public string migration_version; //Field offset: 0x58
	[DefaultValue(null)]
	public string migration_versions; //Field offset: 0x60
	[DefaultValue(null)]
	public string versions; //Field offset: 0x68
	[DefaultValue(null)]
	public string versions_condition; //Field offset: 0x70
	[Space]
	[Space]
	public bool is_inactive; //Field offset: 0x78
	public bool is_banned; //Field offset: 0x79
	[DefaultValue(null)]
	public string action; //Field offset: 0x80
	[DefaultValue(null)]
	public string button; //Field offset: 0x88
	public int ltv; //Field offset: 0x90
	[DefaultValue(null)]
	public string segment; //Field offset: 0x98
	[DefaultValue(null)]
	public string platform; //Field offset: 0xA0
	[DefaultValue(null)]
	public string picture; //Field offset: 0xA8
	public bool has_discord_invite; //Field offset: 0xB0
	[Space]
	[Space]
	public List<MailLootConfig> loot; //Field offset: 0xB8
	[DefaultValue(null)]
	[Space]
	[Space]
	public string title_en; //Field offset: 0xC0
	[DefaultValue(null)]
	public string title_ru; //Field offset: 0xC8
	[DefaultValue(null)]
	public string title_de; //Field offset: 0xD0
	[DefaultValue(null)]
	public string title_fr; //Field offset: 0xD8
	[DefaultValue(null)]
	public string title_es; //Field offset: 0xE0
	[DefaultValue(null)]
	public string title_it; //Field offset: 0xE8
	[DefaultValue(null)]
	public string title_pt; //Field offset: 0xF0
	[DefaultValue(null)]
	public string title_ja; //Field offset: 0xF8
	[DefaultValue(null)]
	public string title_zh; //Field offset: 0x100
	[DefaultValue(null)]
	public string title_ko; //Field offset: 0x108
	[DefaultValue(null)]
	public string title_uk; //Field offset: 0x110
	[DefaultValue(null)]
	[Space]
	[Space]
	public string text_en; //Field offset: 0x118
	[DefaultValue(null)]
	public string text_ru; //Field offset: 0x120
	[DefaultValue(null)]
	public string text_de; //Field offset: 0x128
	[DefaultValue(null)]
	public string text_fr; //Field offset: 0x130
	[DefaultValue(null)]
	public string text_es; //Field offset: 0x138
	[DefaultValue(null)]
	public string text_it; //Field offset: 0x140
	[DefaultValue(null)]
	public string text_pt; //Field offset: 0x148
	[DefaultValue(null)]
	public string text_ja; //Field offset: 0x150
	[DefaultValue(null)]
	public string text_zh; //Field offset: 0x158
	[DefaultValue(null)]
	public string text_ko; //Field offset: 0x160
	[DefaultValue(null)]
	public string text_uk; //Field offset: 0x168
	[DefaultValue(null)]
	[Space]
	[Space]
	public string button_en; //Field offset: 0x170
	[DefaultValue(null)]
	public string button_ru; //Field offset: 0x178
	[DefaultValue(null)]
	public string button_de; //Field offset: 0x180
	[DefaultValue(null)]
	public string button_fr; //Field offset: 0x188
	[DefaultValue(null)]
	public string button_es; //Field offset: 0x190
	[DefaultValue(null)]
	public string button_it; //Field offset: 0x198
	[DefaultValue(null)]
	public string button_pt; //Field offset: 0x1A0
	[DefaultValue(null)]
	public string button_ja; //Field offset: 0x1A8
	[DefaultValue(null)]
	public string button_zh; //Field offset: 0x1B0
	[DefaultValue(null)]
	public string button_ko; //Field offset: 0x1B8
	[DefaultValue(null)]
	public string button_uk; //Field offset: 0x1C0

	public MailLetterConfig() { }

}

