using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelFeature : DataRootModelBase
{
	[JsonProperty("NeedShowWindow")]
	public Dictionary<ConfigEnums.LockFeature, bool> NeedShowWindow;

	[JsonProperty("UnlockFeatures")]
	public Dictionary<ConfigEnums.UnlockFeature, ObscuredBool> UnlockFeatures;

	[JsonProperty("NewFeature")]
	public Dictionary<ConfigEnums.LockFeature, ObscuredBool> NewFeature;

	[JsonIgnore]
	[ProtoMember(1, Name = "NeedShowWindow")]
	public IDictionary<int, bool> NeedShowWindowProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "UnlockFeatures")]
	[JsonIgnore]
	public IDictionary<int, bool> UnlockFeaturesProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "NewFeature")]
	[JsonIgnore]
	public IDictionary<int, bool> NewFeatureProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal void FeatureOpenAddRange(List<ConfigEnums.LockFeature> features)
	{
	}

	public bool IsNewFeature(ConfigEnums.LockFeature lockFeature)
	{
		return false;
	}

	public void SetNewFeature(ConfigEnums.LockFeature lockFeature, bool newValue)
	{
	}
}
