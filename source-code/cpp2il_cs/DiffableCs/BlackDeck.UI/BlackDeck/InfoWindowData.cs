namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class InfoWindowData : WindowData
{
	private string _label; //Field offset: 0x10
	private string _info; //Field offset: 0x18
	private bool _localize; //Field offset: 0x20

	public string Info
	{
		 get { } //Length: 8
	}

	public string Label
	{
		 get { } //Length: 8
	}

	public bool Localize
	{
		 get { } //Length: 8
	}

	public InfoWindowData(string label, string info, bool localize) { }

	public string get_Info() { }

	public string get_Label() { }

	public bool get_Localize() { }

}

