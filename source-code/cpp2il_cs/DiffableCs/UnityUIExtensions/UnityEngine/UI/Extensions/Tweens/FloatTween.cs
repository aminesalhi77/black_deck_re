namespace UnityEngine.UI.Extensions.Tweens;

public struct FloatTween : ITweenValue
{
	internal class FloatFinishCallback : UnityEvent
	{

		public FloatFinishCallback() { }

	}

	internal class FloatTweenCallback : UnityEvent<Single>
	{

		public FloatTweenCallback() { }

	}

	private float m_StartFloat; //Field offset: 0x0
	private float m_TargetFloat; //Field offset: 0x4
	private float m_Duration; //Field offset: 0x8
	private bool m_IgnoreTimeScale; //Field offset: 0xC
	[Nullable(1)]
	private FloatTweenCallback m_Target; //Field offset: 0x10
	[Nullable(1)]
	private FloatFinishCallback m_Finish; //Field offset: 0x18

	public override float duration
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public override bool ignoreTimeScale
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public float startFloat
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float targetFloat
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[NullableContext(1)]
	public void AddOnChangedCallback(UnityAction<Single> callback) { }

	[NullableContext(1)]
	public void AddOnFinishCallback(UnityAction callback) { }

	public override void Finished() { }

	public override float get_duration() { }

	public override bool get_ignoreTimeScale() { }

	public float get_startFloat() { }

	public float get_targetFloat() { }

	public float GetDuration() { }

	public bool GetIgnoreTimescale() { }

	public void set_duration(float value) { }

	public void set_ignoreTimeScale(bool value) { }

	public void set_startFloat(float value) { }

	public void set_targetFloat(float value) { }

	public override void TweenValue(float floatPercentage) { }

	public override bool ValidTarget() { }

}

