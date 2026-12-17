namespace PlayFab.ExperimentationModels;

[Nullable(0)]
[NullableContext(1)]
public class TreatmentAssignment : PlayFabBaseModel
{
	public List<Variable> Variables; //Field offset: 0x10
	public List<String> Variants; //Field offset: 0x18

	public TreatmentAssignment() { }

}

