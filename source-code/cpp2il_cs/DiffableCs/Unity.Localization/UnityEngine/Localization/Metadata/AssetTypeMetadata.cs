namespace UnityEngine.Localization.Metadata;

[HideInInspector]
[Nullable(0)]
[NullableContext(1)]
internal class AssetTypeMetadata : SharedTableCollectionMetadata
{
	[HideInInspector]
	[SerializeField]
	internal string m_TypeString; //Field offset: 0x20
	[CompilerGenerated]
	private Type <Type>k__BackingField; //Field offset: 0x28

	public Type Type
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public AssetTypeMetadata() { }

	[CompilerGenerated]
	public Type get_Type() { }

	public virtual void OnAfterDeserialize() { }

	public virtual void OnBeforeSerialize() { }

	[CompilerGenerated]
	public void set_Type(Type value) { }

}

