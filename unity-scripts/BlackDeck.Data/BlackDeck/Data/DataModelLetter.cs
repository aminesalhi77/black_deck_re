using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataModelLetter : DataModelBase, IDataModelLetter
{
	[JsonProperty("i")]
	public ObscuredString id;

	[JsonProperty("di")]
	public ObscuredString dynamicId;

	[JsonProperty("ui")]
	public ObscuredULong uniqId;

	[JsonProperty("t")]
	public LetterType type;

	[JsonProperty("ltv")]
	public int ltv;

	[JsonProperty("s")]
	public DateTime startTime;

	[JsonProperty("e")]
	public float duration;

	[JsonProperty("l")]
	public List<DataModelItem> loot;

	[JsonProperty("st")]
	public LetterState state;

	[JsonProperty("n")]
	public bool isNew;

	[JsonIgnore]
	public string picture;

	[JsonIgnore]
	public string title;

	[JsonIgnore]
	public string titleEn;

	[JsonIgnore]
	public string titleRu;

	[JsonIgnore]
	public string titleDe;

	[JsonIgnore]
	public string titleFr;

	[JsonIgnore]
	public string titleEs;

	[JsonIgnore]
	public string titleIt;

	[JsonIgnore]
	public string titlePt;

	[JsonIgnore]
	public string titleJa;

	[JsonIgnore]
	public string titleZh;

	[JsonIgnore]
	public string titleKo;

	[JsonIgnore]
	public string titleUk;

	[JsonIgnore]
	public string text;

	[JsonIgnore]
	public string textEn;

	[JsonIgnore]
	public string textRu;

	[JsonIgnore]
	public string textDe;

	[JsonIgnore]
	public string textFr;

	[JsonIgnore]
	public string textEs;

	[JsonIgnore]
	public string textIt;

	[JsonIgnore]
	public string textPt;

	[JsonIgnore]
	public string textJa;

	[JsonIgnore]
	public string textZh;

	[JsonIgnore]
	public string textKo;

	[JsonIgnore]
	public string textUk;

	[JsonIgnore]
	public bool hasDiscordInvite;

	[JsonIgnore]
	public string button;

	[JsonIgnore]
	public string buttonEn;

	[JsonIgnore]
	public string buttonRu;

	[JsonIgnore]
	public string buttonDe;

	[JsonIgnore]
	public string buttonFr;

	[JsonIgnore]
	public string buttonEs;

	[JsonIgnore]
	public string buttonIt;

	[JsonIgnore]
	public string buttonPt;

	[JsonIgnore]
	public string buttonJa;

	[JsonIgnore]
	public string buttonZh;

	[JsonIgnore]
	public string buttonKo;

	[JsonIgnore]
	public string buttonUk;

	[JsonIgnore]
	public string action;

	[JsonIgnore]
	string IDataModelLetter.DynamicId => null;

	[JsonIgnore]
	string IDataModelLetter.Id => null;

	[JsonIgnore]
	ulong IDataModelLetter.UniqId => 0uL;

	[JsonIgnore]
	LetterType IDataModelLetter.Type => LetterType.None;

	[JsonIgnore]
	int IDataModelLetter.LTV => 0;

	[JsonIgnore]
	DateTime IDataModelLetter.StartTime => default;

	[JsonIgnore]
	public DateTime EndTime => default;

	[JsonIgnore]
	float IDataModelLetter.Duration => 0f;

	[JsonIgnore]
	LetterState IDataModelLetter.State => LetterState.None;

	[JsonIgnore]
	bool IDataModelLetter.IsNew => false;

	[JsonIgnore]
	string IDataModelLetter.Picture => null;

	[JsonIgnore]
	string IDataModelLetter.Title => null;

	[JsonIgnore]
	string IDataModelLetter.TitleEn => null;

	[JsonIgnore]
	string IDataModelLetter.TitleRu => null;

	[JsonIgnore]
	string IDataModelLetter.TitleDe => null;

	[JsonIgnore]
	string IDataModelLetter.TitleFr => null;

	[JsonIgnore]
	string IDataModelLetter.TitleEs => null;

	[JsonIgnore]
	string IDataModelLetter.TitleIt => null;

	[JsonIgnore]
	string IDataModelLetter.TitlePt => null;

	[JsonIgnore]
	string IDataModelLetter.TitleJa => null;

	[JsonIgnore]
	string IDataModelLetter.TitleZh => null;

	[JsonIgnore]
	string IDataModelLetter.TitleKo => null;

	[JsonIgnore]
	string IDataModelLetter.TitleUk => null;

	[JsonIgnore]
	string IDataModelLetter.Text => null;

	[JsonIgnore]
	string IDataModelLetter.TextEn => null;

	[JsonIgnore]
	string IDataModelLetter.TextRu => null;

	[JsonIgnore]
	string IDataModelLetter.TextDe => null;

	[JsonIgnore]
	string IDataModelLetter.TextFr => null;

	[JsonIgnore]
	string IDataModelLetter.TextEs => null;

	[JsonIgnore]
	string IDataModelLetter.TextIt => null;

	[JsonIgnore]
	string IDataModelLetter.TextPt => null;

	[JsonIgnore]
	string IDataModelLetter.TextJa => null;

	[JsonIgnore]
	string IDataModelLetter.TextZh => null;

	[JsonIgnore]
	string IDataModelLetter.TextKo => null;

	[JsonIgnore]
	string IDataModelLetter.TextUk => null;

	[JsonIgnore]
	bool IDataModelLetter.HasDiscordInvite => false;

	[JsonIgnore]
	IReadOnlyList<IDataModelItem> IDataModelLetter.Loot => null;

	[JsonIgnore]
	string IDataModelLetter.Button => null;

	[JsonIgnore]
	string IDataModelLetter.ButtonEn => null;

	[JsonIgnore]
	string IDataModelLetter.ButtonRu => null;

	[JsonIgnore]
	string IDataModelLetter.ButtonDe => null;

	[JsonIgnore]
	string IDataModelLetter.ButtonFr => null;

	[JsonIgnore]
	string IDataModelLetter.ButtonEs => null;

	[JsonIgnore]
	string IDataModelLetter.ButtonIt => null;

	[JsonIgnore]
	string IDataModelLetter.ButtonPt => null;

	[JsonIgnore]
	string IDataModelLetter.ButtonJa => null;

	[JsonIgnore]
	string IDataModelLetter.ButtonZh => null;

	[JsonIgnore]
	string IDataModelLetter.ButtonKo => null;

	[JsonIgnore]
	string IDataModelLetter.ButtonUk => null;

	[JsonIgnore]
	string IDataModelLetter.Action => null;

	[JsonIgnore]
	bool IDataModelLetter.HasLoot => false;

	[ProtoMember(1, Name = "id")]
	[JsonIgnore]
	public string idProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "dynamicId")]
	[JsonIgnore]
	public string dynamicIdProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "type")]
	public int typeProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "ltv")]
	public int ltvProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(5, Name = "startTime")]
	[JsonIgnore]
	public long startTimeProto
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(6, Name = "duration")]
	public float durationProto
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[ProtoMember(7, Name = "loot")]
	[JsonIgnore]
	public List<DataModelItem> lootProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(8, Name = "state")]
	public int stateProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(9, Name = "isNew")]
	[JsonIgnore]
	public bool isNewProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[ProtoMember(10, Name = "uniqId")]
	[JsonIgnore]
	public ulong UniqIdProto
	{
		get
		{
			return 0uL;
		}
		set
		{
		}
	}

	[JsonConstructor]
	public DataModelLetter()
	{
	}

	public DataModelLetter(string dynamicId, string id, ulong uniqId, LetterType type, LetterState state, DateTime startTime, float duration, int ltv, List<DataModelItem> loot = null)
	{
	}

	public DataModelLetter(string id, ulong uniqId, LetterType type, LetterState state, DateTime startTime, float duration, int ltv, List<DataModelItem> loot = null)
	{
	}

	public DataModelLetter(IDataModelLetter sourceLetter, ulong uniqId, LetterState state, DateTime startTime, List<DataModelItem> loot)
	{
	}

	public void FillFromLetterConfig(MailLetterConfig letterConfig)
	{
	}

	public void UpdateLoot(List<DataModelItem>? updateLoot)
	{
	}

	public IEventTime GetEventTime()
	{
		return null;
	}
}
