namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public class DataRootModelNotifications : DataRootModelBase, IDataModelNotifications
{
	[JsonProperty("IsDisable")]
	public bool IsDisable; //Field offset: 0x10
	[JsonProperty("DisabledSent")]
	public bool DisabledSent; //Field offset: 0x11
	[JsonProperty("Timezone")]
	public int Timezone; //Field offset: 0x14
	[JsonProperty("Language")]
	public string Language; //Field offset: 0x18
	[JsonProperty("PushToken")]
	public string PushToken; //Field offset: 0x20

	[JsonIgnore]
	private override bool BlackDeck.IDataModelNotifications.DisabledSent
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelNotifications.IsDisable
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelNotifications.Language
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelNotifications.PushToken
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelNotifications.Timezone
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "DisabledSent")]
	public bool DisabledSentProto
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "IsDisable")]
	public bool IsDisableProto
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "Language")]
	public string LanguageProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(5, Name = "PushToken")]
	public string PushTokenProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "Timezone")]
	public int TimezoneProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DataRootModelNotifications() { }

	private override bool BlackDeck.IDataModelNotifications.get_DisabledSent() { }

	private override bool BlackDeck.IDataModelNotifications.get_IsDisable() { }

	private override string BlackDeck.IDataModelNotifications.get_Language() { }

	private override string BlackDeck.IDataModelNotifications.get_PushToken() { }

	private override int BlackDeck.IDataModelNotifications.get_Timezone() { }

	public bool get_DisabledSentProto() { }

	public bool get_IsDisableProto() { }

	public string get_LanguageProto() { }

	public string get_PushTokenProto() { }

	public int get_TimezoneProto() { }

	public void set_DisabledSentProto(bool value) { }

	public void set_IsDisableProto(bool value) { }

	public void set_LanguageProto(string value) { }

	public void set_PushTokenProto(string value) { }

	public void set_TimezoneProto(int value) { }

}

