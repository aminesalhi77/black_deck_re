namespace UnityEngine.UI.Extensions;

public class Circle
{
	[SerializeField]
	private float xAxis; //Field offset: 0x10
	[SerializeField]
	private float yAxis; //Field offset: 0x14
	[SerializeField]
	private int steps; //Field offset: 0x18

	public int Steps
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float X
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float Y
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Circle(float radius) { }

	public Circle(float radius, int steps) { }

	public Circle(float xAxis, float yAxis) { }

	public Circle(float xAxis, float yAxis, int steps) { }

	public Vector2 Evaluate(float t) { }

	public void Evaluate(float t, out Vector2 eval) { }

	public int get_Steps() { }

	public float get_X() { }

	public float get_Y() { }

	public void set_Steps(int value) { }

	public void set_X(float value) { }

	public void set_Y(float value) { }

}

