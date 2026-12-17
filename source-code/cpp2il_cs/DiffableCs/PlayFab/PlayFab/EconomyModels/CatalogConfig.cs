namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class CatalogConfig : PlayFabBaseModel
{
	public List<EntityKey> AdminEntities; //Field offset: 0x10
	public CatalogSpecificConfig Catalog; //Field offset: 0x18
	public List<DeepLinkFormat> DeepLinkFormats; //Field offset: 0x20
	public List<DisplayPropertyIndexInfo> DisplayPropertyIndexInfos; //Field offset: 0x28
	public FileConfig File; //Field offset: 0x30
	public ImageConfig Image; //Field offset: 0x38
	public bool IsCatalogEnabled; //Field offset: 0x40
	public List<String> Platforms; //Field offset: 0x48
	public List<EntityKey> ReviewerEntities; //Field offset: 0x50
	public UserGeneratedContentSpecificConfig UserGeneratedContent; //Field offset: 0x58

	public CatalogConfig() { }

}

