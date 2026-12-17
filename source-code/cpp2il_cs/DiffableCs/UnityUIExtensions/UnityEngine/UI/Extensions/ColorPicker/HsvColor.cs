namespace UnityEngine.UI.Extensions.ColorPicker;

public struct HsvColor
{
	public double H; //Field offset: 0x0
	public double S; //Field offset: 0x8
	public double V; //Field offset: 0x10

	public float NormalizedH
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	public float NormalizedS
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public float NormalizedV
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public HsvColor(double h, double s, double v) { }

	public float get_NormalizedH() { }

	public float get_NormalizedS() { }

	public float get_NormalizedV() { }

	public void set_NormalizedH(float value) { }

	public void set_NormalizedS(float value) { }

	public void set_NormalizedV(float value) { }

	[NullableContext(1)]
	public virtual string ToString() { }

}

