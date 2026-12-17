using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkChatMessageContentGuildEdit
{
	[JsonProperty("old_description")]
	private string oldDescription;

	[JsonProperty("new_description")]
	private string newDescription;

	[JsonProperty("old_icon")]
	private string oldIcon;

	[JsonProperty("new_icon")]
	private string newIcon;

	[JsonProperty("old_open")]
	private bool oldOpen;

	[JsonProperty("new_open")]
	private bool newOpen;

	[JsonProperty("old_min_rank")]
	private int oldMinRank;

	[JsonProperty("new_min_rank")]
	private int newMinRank;

	[JsonProperty("old_lang_tag")]
	private string oldLangTag;

	[JsonProperty("new_lang_tag")]
	private string newLangTag;

	[JsonProperty("old_name")]
	private string oldName;

	[JsonProperty("new_name")]
	private string newName;

	[JsonIgnore]
	public string OldDescription => null;

	[JsonIgnore]
	public string NewDescription => null;

	[JsonIgnore]
	public string OldIcon => null;

	[JsonIgnore]
	public string NewIcon => null;

	[JsonIgnore]
	public bool OldOpen => false;

	[JsonIgnore]
	public bool NewOpen => false;

	[JsonIgnore]
	public int OldMinRank => 0;

	[JsonIgnore]
	public int NewMinRank => 0;

	[JsonIgnore]
	public string OldLangTag => null;

	[JsonIgnore]
	public string NewLangTag => null;

	[JsonIgnore]
	public string OldName => null;

	[JsonIgnore]
	public string NewName => null;
}
