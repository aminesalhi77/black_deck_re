namespace UnityEngine;

[AttributeUsage(384, AllowMultiple = True)]
[Nullable(0)]
[NullableContext(1)]
public class AssetReferenceUIRestriction : Attribute
{

	public AssetReferenceUIRestriction() { }

	public override bool ValidateAsset(string path) { }

	public override bool ValidateAsset(object obj) { }

}

