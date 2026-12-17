namespace Spine.Unity;

[Nullable(0)]
[NullableContext(1)]
public class SpineAttachment : SpineAttributeBase
{
	public bool returnAttachmentPath; //Field offset: 0x22
	public bool currentSkinOnly; //Field offset: 0x23
	public bool placeholdersOnly; //Field offset: 0x24
	public string skinField; //Field offset: 0x28
	public string slotField; //Field offset: 0x30

	public SpineAttachment(bool currentSkinOnly = true, bool returnAttachmentPath = false, bool placeholdersOnly = false, string slotField = "", string dataField = "", string skinField = "", bool includeNone = true, bool fallbackToTextField = false) { }

}

