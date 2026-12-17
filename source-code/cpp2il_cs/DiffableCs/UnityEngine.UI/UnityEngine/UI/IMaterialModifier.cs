namespace UnityEngine.UI;

[NullableContext(1)]
public interface IMaterialModifier
{

	public Material GetModifiedMaterial(Material baseMaterial) { }

}

