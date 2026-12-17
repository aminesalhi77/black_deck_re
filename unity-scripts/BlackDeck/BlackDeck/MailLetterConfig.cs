using System;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

namespace BlackDeck;

[Serializable]
[CreateAssetMenu(fileName = "ConfigMailLetter", menuName = "ScriptableObject/Mail/Letter/ConfigMailLetter", order = 1)]
public class MailLetterConfig : ScriptableObject
{
	[DefaultValue(null)]
	public string id;

	[DefaultValue(null)]
	public string text;

	[DefaultValue(null)]
	public string title;

	[DefaultValue(null)]
	public string type;

	[DefaultValue(null)]
	public string user_ids;

	[Space]
	[Space]
	public float duration;

	[DefaultValue(null)]
	public string start_date;

	[DefaultValue(null)]
	public string end_date;

	[Space]
	[DefaultValue(null)]
	[Space]
	public string migration_version;

	[DefaultValue(null)]
	public string migration_versions;

	[DefaultValue(null)]
	public string versions;

	[DefaultValue(null)]
	public string versions_condition;

	[Space]
	[Space]
	public bool is_inactive;

	public bool is_banned;

	[DefaultValue(null)]
	public string action;

	[DefaultValue(null)]
	public string button;

	public int ltv;

	[DefaultValue(null)]
	public string segment;

	[DefaultValue(null)]
	public string platform;

	[DefaultValue(null)]
	public string picture;

	public bool has_discord_invite;

	[Space]
	[Space]
	public List<MailLootConfig> loot;

	[Space]
	[DefaultValue(null)]
	[Space]
	public string title_en;

	[DefaultValue(null)]
	public string title_ru;

	[DefaultValue(null)]
	public string title_de;

	[DefaultValue(null)]
	public string title_fr;

	[DefaultValue(null)]
	public string title_es;

	[DefaultValue(null)]
	public string title_it;

	[DefaultValue(null)]
	public string title_pt;

	[DefaultValue(null)]
	public string title_ja;

	[DefaultValue(null)]
	public string title_zh;

	[DefaultValue(null)]
	public string title_ko;

	[DefaultValue(null)]
	public string title_uk;

	[DefaultValue(null)]
	[Space]
	[Space]
	public string text_en;

	[DefaultValue(null)]
	public string text_ru;

	[DefaultValue(null)]
	public string text_de;

	[DefaultValue(null)]
	public string text_fr;

	[DefaultValue(null)]
	public string text_es;

	[DefaultValue(null)]
	public string text_it;

	[DefaultValue(null)]
	public string text_pt;

	[DefaultValue(null)]
	public string text_ja;

	[DefaultValue(null)]
	public string text_zh;

	[DefaultValue(null)]
	public string text_ko;

	[DefaultValue(null)]
	public string text_uk;

	[DefaultValue(null)]
	[Space]
	[Space]
	public string button_en;

	[DefaultValue(null)]
	public string button_ru;

	[DefaultValue(null)]
	public string button_de;

	[DefaultValue(null)]
	public string button_fr;

	[DefaultValue(null)]
	public string button_es;

	[DefaultValue(null)]
	public string button_it;

	[DefaultValue(null)]
	public string button_pt;

	[DefaultValue(null)]
	public string button_ja;

	[DefaultValue(null)]
	public string button_zh;

	[DefaultValue(null)]
	public string button_ko;

	[DefaultValue(null)]
	public string button_uk;
}
