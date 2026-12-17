namespace UnityEngine.Localization.Pseudo;

[Nullable(0)]
[NullableContext(1)]
public class Encapsulator : IPseudoLocalizationMethod
{
	[SerializeField]
	private string m_Start; //Field offset: 0x10
	[SerializeField]
	private string m_End; //Field offset: 0x18

	public string End
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string Start
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Encapsulator() { }

	public string get_End() { }

	public string get_Start() { }

	public void set_End(string value) { }

	public void set_Start(string value) { }

	public override void Transform(Message message) { }

}

