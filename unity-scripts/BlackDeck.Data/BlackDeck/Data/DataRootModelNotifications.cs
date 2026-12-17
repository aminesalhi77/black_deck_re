using System;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public class DataRootModelNotifications : DataRootModelBase, IDataModelNotifications
{
	[JsonProperty("IsDisable")]
	public bool IsDisable;

	[JsonProperty("DisabledSent")]
	public bool DisabledSent;

	[JsonProperty("Timezone")]
	public int Timezone;

	[JsonProperty("Language")]
	public string Language;

	[JsonProperty("PushToken")]
	public string PushToken;

	[JsonIgnore]
	[ProtoMember(1, Name = "IsDisable")]
	public bool IsDisableProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "DisabledSent")]
	[JsonIgnore]
	public bool DisabledSentProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "Timezone")]
	[JsonIgnore]
	public int TimezoneProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(4, Name = "Language")]
	[JsonIgnore]
	public string LanguageProto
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
	[ProtoMember(5, Name = "PushToken")]
	public string PushTokenProto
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
	bool IDataModelNotifications.IsDisable => false;

	[JsonIgnore]
	bool IDataModelNotifications.DisabledSent => false;

	[JsonIgnore]
	int IDataModelNotifications.Timezone => 0;

	[JsonIgnore]
	string IDataModelNotifications.Language => null;

	[JsonIgnore]
	string IDataModelNotifications.PushToken => null;
}
