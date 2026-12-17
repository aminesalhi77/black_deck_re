namespace SRF.UI;

[AddComponentMenu("SRF/UI/Inherit Colour")]
[ExecuteInEditMode]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(Graphic))]
public class InheritColour : SRMonoBehaviour
{
	private Graphic _graphic; //Field offset: 0x30
	public Graphic From; //Field offset: 0x38

	private Graphic Graphic
	{
		private get { } //Length: 168
	}

	public InheritColour() { }

	private Graphic get_Graphic() { }

	private void Refresh() { }

	private void Start() { }

	private void Update() { }

}

