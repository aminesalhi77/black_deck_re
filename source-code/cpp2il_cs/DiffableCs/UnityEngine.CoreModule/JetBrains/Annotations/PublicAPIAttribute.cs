namespace JetBrains.Annotations;

[AttributeUsage(AttributeTargets::All (32767), Inherited = False)]
[MeansImplicitUse(ImplicitUseTargetFlags::WithMembers (3))]
public sealed class PublicAPIAttribute : Attribute
{

	public PublicAPIAttribute() { }

}

