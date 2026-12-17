namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataModelLetter : DataModelBase, IDataModelLetter
{
	[JsonProperty("i")]
	public ObscuredString id; //Field offset: 0x10
	[JsonProperty("di")]
	public ObscuredString dynamicId; //Field offset: 0x18
	[JsonProperty("ui")]
	public ObscuredULong uniqId; //Field offset: 0x20
	[JsonProperty("t")]
	public LetterType type; //Field offset: 0x48
	[JsonProperty("ltv")]
	public int ltv; //Field offset: 0x4C
	[JsonProperty("s")]
	public DateTime startTime; //Field offset: 0x50
	[JsonProperty("e")]
	public float duration; //Field offset: 0x58
	[JsonProperty("l")]
	public List<DataModelItem> loot; //Field offset: 0x60
	[JsonProperty("st")]
	public LetterState state; //Field offset: 0x68
	[JsonProperty("n")]
	public bool isNew; //Field offset: 0x6C
	[JsonIgnore]
	public string picture; //Field offset: 0x70
	[JsonIgnore]
	public string title; //Field offset: 0x78
	[JsonIgnore]
	public string titleEn; //Field offset: 0x80
	[JsonIgnore]
	public string titleRu; //Field offset: 0x88
	[JsonIgnore]
	public string titleDe; //Field offset: 0x90
	[JsonIgnore]
	public string titleFr; //Field offset: 0x98
	[JsonIgnore]
	public string titleEs; //Field offset: 0xA0
	[JsonIgnore]
	public string titleIt; //Field offset: 0xA8
	[JsonIgnore]
	public string titlePt; //Field offset: 0xB0
	[JsonIgnore]
	public string titleJa; //Field offset: 0xB8
	[JsonIgnore]
	public string titleZh; //Field offset: 0xC0
	[JsonIgnore]
	public string titleKo; //Field offset: 0xC8
	[JsonIgnore]
	public string titleUk; //Field offset: 0xD0
	[JsonIgnore]
	public string text; //Field offset: 0xD8
	[JsonIgnore]
	public string textEn; //Field offset: 0xE0
	[JsonIgnore]
	public string textRu; //Field offset: 0xE8
	[JsonIgnore]
	public string textDe; //Field offset: 0xF0
	[JsonIgnore]
	public string textFr; //Field offset: 0xF8
	[JsonIgnore]
	public string textEs; //Field offset: 0x100
	[JsonIgnore]
	public string textIt; //Field offset: 0x108
	[JsonIgnore]
	public string textPt; //Field offset: 0x110
	[JsonIgnore]
	public string textJa; //Field offset: 0x118
	[JsonIgnore]
	public string textZh; //Field offset: 0x120
	[JsonIgnore]
	public string textKo; //Field offset: 0x128
	[JsonIgnore]
	public string textUk; //Field offset: 0x130
	[JsonIgnore]
	public bool hasDiscordInvite; //Field offset: 0x138
	[JsonIgnore]
	public string button; //Field offset: 0x140
	[JsonIgnore]
	public string buttonEn; //Field offset: 0x148
	[JsonIgnore]
	public string buttonRu; //Field offset: 0x150
	[JsonIgnore]
	public string buttonDe; //Field offset: 0x158
	[JsonIgnore]
	public string buttonFr; //Field offset: 0x160
	[JsonIgnore]
	public string buttonEs; //Field offset: 0x168
	[JsonIgnore]
	public string buttonIt; //Field offset: 0x170
	[JsonIgnore]
	public string buttonPt; //Field offset: 0x178
	[JsonIgnore]
	public string buttonJa; //Field offset: 0x180
	[JsonIgnore]
	public string buttonZh; //Field offset: 0x188
	[JsonIgnore]
	public string buttonKo; //Field offset: 0x190
	[JsonIgnore]
	public string buttonUk; //Field offset: 0x198
	[JsonIgnore]
	public string action; //Field offset: 0x1A0

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.Action
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.Button
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.ButtonDe
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.ButtonEn
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.ButtonEs
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.ButtonFr
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.ButtonIt
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.ButtonJa
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.ButtonKo
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.ButtonPt
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.ButtonRu
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.ButtonUk
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.ButtonZh
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override float BlackDeck.IDataModelLetter.Duration
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.DynamicId
	{
		private get { } //Length: 12
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelLetter.HasDiscordInvite
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelLetter.HasLoot
	{
		private get { } //Length: 84
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.Id
	{
		private get { } //Length: 12
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelLetter.IsNew
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override IReadOnlyList<IDataModelItem> BlackDeck.IDataModelLetter.Loot
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelLetter.LTV
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.Picture
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override DateTime BlackDeck.IDataModelLetter.StartTime
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override LetterState BlackDeck.IDataModelLetter.State
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.Text
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.TextDe
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.TextEn
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.TextEs
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.TextFr
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.TextIt
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.TextJa
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.TextKo
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.TextPt
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.TextRu
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.TextUk
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.TextZh
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.Title
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.TitleDe
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.TitleEn
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.TitleEs
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.TitleFr
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.TitleIt
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.TitleJa
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.TitleKo
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.TitlePt
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.TitleRu
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.TitleUk
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelLetter.TitleZh
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override LetterType BlackDeck.IDataModelLetter.Type
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override ulong BlackDeck.IDataModelLetter.UniqId
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	[ProtoMember(6, Name = "duration")]
	public float durationProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "dynamicId")]
	public string dynamicIdProto
	{
		 get { } //Length: 12
		 set { } //Length: 40
	}

	[JsonIgnore]
	public override DateTime EndTime
	{
		 get { } //Length: 164
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "id")]
	public string idProto
	{
		 get { } //Length: 12
		 set { } //Length: 40
	}

	[JsonIgnore]
	[ProtoMember(9, Name = "isNew")]
	public bool isNewProto
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(7, Name = "loot")]
	public List<DataModelItem> lootProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "ltv")]
	public int ltvProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(5, Name = "startTime")]
	public long startTimeProto
	{
		 get { } //Length: 88
		 set { } //Length: 48
	}

	[JsonIgnore]
	[ProtoMember(8, Name = "state")]
	public int stateProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "type")]
	public int typeProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(10, Name = "uniqId")]
	public ulong UniqIdProto
	{
		 get { } //Length: 48
		 set { } //Length: 68
	}

	public DataModelLetter(IDataModelLetter sourceLetter, ulong uniqId, LetterState state, DateTime startTime, List<DataModelItem> loot) { }

	public DataModelLetter(string id, ulong uniqId, LetterType type, LetterState state, DateTime startTime, float duration, int ltv, List<DataModelItem> loot = null) { }

	public DataModelLetter(string dynamicId, string id, ulong uniqId, LetterType type, LetterState state, DateTime startTime, float duration, int ltv, List<DataModelItem> loot = null) { }

	[JsonConstructor]
	public DataModelLetter() { }

	private override string BlackDeck.IDataModelLetter.get_Action() { }

	private override string BlackDeck.IDataModelLetter.get_Button() { }

	private override string BlackDeck.IDataModelLetter.get_ButtonDe() { }

	private override string BlackDeck.IDataModelLetter.get_ButtonEn() { }

	private override string BlackDeck.IDataModelLetter.get_ButtonEs() { }

	private override string BlackDeck.IDataModelLetter.get_ButtonFr() { }

	private override string BlackDeck.IDataModelLetter.get_ButtonIt() { }

	private override string BlackDeck.IDataModelLetter.get_ButtonJa() { }

	private override string BlackDeck.IDataModelLetter.get_ButtonKo() { }

	private override string BlackDeck.IDataModelLetter.get_ButtonPt() { }

	private override string BlackDeck.IDataModelLetter.get_ButtonRu() { }

	private override string BlackDeck.IDataModelLetter.get_ButtonUk() { }

	private override string BlackDeck.IDataModelLetter.get_ButtonZh() { }

	private override float BlackDeck.IDataModelLetter.get_Duration() { }

	private override string BlackDeck.IDataModelLetter.get_DynamicId() { }

	private override bool BlackDeck.IDataModelLetter.get_HasDiscordInvite() { }

	private override bool BlackDeck.IDataModelLetter.get_HasLoot() { }

	private override string BlackDeck.IDataModelLetter.get_Id() { }

	private override bool BlackDeck.IDataModelLetter.get_IsNew() { }

	private override IReadOnlyList<IDataModelItem> BlackDeck.IDataModelLetter.get_Loot() { }

	private override int BlackDeck.IDataModelLetter.get_LTV() { }

	private override string BlackDeck.IDataModelLetter.get_Picture() { }

	private override DateTime BlackDeck.IDataModelLetter.get_StartTime() { }

	private override LetterState BlackDeck.IDataModelLetter.get_State() { }

	private override string BlackDeck.IDataModelLetter.get_Text() { }

	private override string BlackDeck.IDataModelLetter.get_TextDe() { }

	private override string BlackDeck.IDataModelLetter.get_TextEn() { }

	private override string BlackDeck.IDataModelLetter.get_TextEs() { }

	private override string BlackDeck.IDataModelLetter.get_TextFr() { }

	private override string BlackDeck.IDataModelLetter.get_TextIt() { }

	private override string BlackDeck.IDataModelLetter.get_TextJa() { }

	private override string BlackDeck.IDataModelLetter.get_TextKo() { }

	private override string BlackDeck.IDataModelLetter.get_TextPt() { }

	private override string BlackDeck.IDataModelLetter.get_TextRu() { }

	private override string BlackDeck.IDataModelLetter.get_TextUk() { }

	private override string BlackDeck.IDataModelLetter.get_TextZh() { }

	private override string BlackDeck.IDataModelLetter.get_Title() { }

	private override string BlackDeck.IDataModelLetter.get_TitleDe() { }

	private override string BlackDeck.IDataModelLetter.get_TitleEn() { }

	private override string BlackDeck.IDataModelLetter.get_TitleEs() { }

	private override string BlackDeck.IDataModelLetter.get_TitleFr() { }

	private override string BlackDeck.IDataModelLetter.get_TitleIt() { }

	private override string BlackDeck.IDataModelLetter.get_TitleJa() { }

	private override string BlackDeck.IDataModelLetter.get_TitleKo() { }

	private override string BlackDeck.IDataModelLetter.get_TitlePt() { }

	private override string BlackDeck.IDataModelLetter.get_TitleRu() { }

	private override string BlackDeck.IDataModelLetter.get_TitleUk() { }

	private override string BlackDeck.IDataModelLetter.get_TitleZh() { }

	private override LetterType BlackDeck.IDataModelLetter.get_Type() { }

	private override ulong BlackDeck.IDataModelLetter.get_UniqId() { }

	public void FillFromLetterConfig(MailLetterConfig letterConfig) { }

	public float get_durationProto() { }

	public string get_dynamicIdProto() { }

	public override DateTime get_EndTime() { }

	public string get_idProto() { }

	public bool get_isNewProto() { }

	public List<DataModelItem> get_lootProto() { }

	public int get_ltvProto() { }

	public long get_startTimeProto() { }

	public int get_stateProto() { }

	public int get_typeProto() { }

	public ulong get_UniqIdProto() { }

	public IEventTime GetEventTime() { }

	public void set_durationProto(float value) { }

	public void set_dynamicIdProto(string value) { }

	public void set_idProto(string value) { }

	public void set_isNewProto(bool value) { }

	public void set_lootProto(List<DataModelItem> value) { }

	public void set_ltvProto(int value) { }

	public void set_startTimeProto(long value) { }

	public void set_stateProto(int value) { }

	public void set_typeProto(int value) { }

	public void set_UniqIdProto(ulong value) { }

	public void UpdateLoot(List<DataModelItem> updateLoot) { }

}

