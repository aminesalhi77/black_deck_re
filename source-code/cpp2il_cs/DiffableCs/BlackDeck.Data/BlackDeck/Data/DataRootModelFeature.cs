namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataRootModelFeature : DataRootModelBase
{
	[JsonProperty("NeedShowWindow")]
	public Dictionary<LockFeature, Boolean> NeedShowWindow; //Field offset: 0x10
	[JsonProperty("UnlockFeatures")]
	public Dictionary<UnlockFeature, ObscuredBool> UnlockFeatures; //Field offset: 0x18
	[JsonProperty("NewFeature")]
	public Dictionary<LockFeature, ObscuredBool> NewFeature; //Field offset: 0x20

	[JsonIgnore]
	[ProtoMember(1, Name = "NeedShowWindow")]
	public IDictionary<Int32, Boolean> NeedShowWindowProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "NewFeature")]
	public IDictionary<Int32, Boolean> NewFeatureProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "UnlockFeatures")]
	public IDictionary<Int32, Boolean> UnlockFeaturesProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	public DataRootModelFeature() { }

	internal void FeatureOpenAddRange(List<LockFeature> features) { }

	public IDictionary<Int32, Boolean> get_NeedShowWindowProto() { }

	public IDictionary<Int32, Boolean> get_NewFeatureProto() { }

	public IDictionary<Int32, Boolean> get_UnlockFeaturesProto() { }

	public bool IsNewFeature(LockFeature lockFeature) { }

	public void set_NeedShowWindowProto(IDictionary<Int32, Boolean> value) { }

	public void set_NewFeatureProto(IDictionary<Int32, Boolean> value) { }

	public void set_UnlockFeaturesProto(IDictionary<Int32, Boolean> value) { }

	public void SetNewFeature(LockFeature lockFeature, bool newValue) { }

}

