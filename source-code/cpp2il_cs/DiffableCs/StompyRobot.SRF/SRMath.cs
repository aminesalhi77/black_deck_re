//Type is in global namespace

public static class SRMath
{
	internal enum EaseType
	{
		Linear = 0,
		QuadEaseOut = 1,
		QuadEaseIn = 2,
		QuadEaseInOut = 3,
		QuadEaseOutIn = 4,
		ExpoEaseOut = 5,
		ExpoEaseIn = 6,
		ExpoEaseInOut = 7,
		ExpoEaseOutIn = 8,
		CubicEaseOut = 9,
		CubicEaseIn = 10,
		CubicEaseInOut = 11,
		CubicEaseOutIn = 12,
		QuartEaseOut = 13,
		QuartEaseIn = 14,
		QuartEaseInOut = 15,
		QuartEaseOutIn = 16,
		QuintEaseOut = 17,
		QuintEaseIn = 18,
		QuintEaseInOut = 19,
		QuintEaseOutIn = 20,
		CircEaseOut = 21,
		CircEaseIn = 22,
		CircEaseInOut = 23,
		CircEaseOutIn = 24,
		SineEaseOut = 25,
		SineEaseIn = 26,
		SineEaseInOut = 27,
		SineEaseOutIn = 28,
		ElasticEaseOut = 29,
		ElasticEaseIn = 30,
		ElasticEaseInOut = 31,
		ElasticEaseOutIn = 32,
		BounceEaseOut = 33,
		BounceEaseIn = 34,
		BounceEaseInOut = 35,
		BounceEaseOutIn = 36,
		BackEaseOut = 37,
		BackEaseIn = 38,
		BackEaseInOut = 39,
		BackEaseOutIn = 40,
	}

	private static class TweenFunctions
	{

		public static float BackEaseIn(float t, float b, float c, float d) { }

		public static float BackEaseInOut(float t, float b, float c, float d) { }

		public static float BackEaseOut(float t, float b, float c, float d) { }

		public static float BackEaseOutIn(float t, float b, float c, float d) { }

		public static float BounceEaseIn(float t, float b, float c, float d) { }

		public static float BounceEaseInOut(float t, float b, float c, float d) { }

		public static float BounceEaseOut(float t, float b, float c, float d) { }

		public static float BounceEaseOutIn(float t, float b, float c, float d) { }

		public static float CircEaseIn(float t, float b, float c, float d) { }

		public static float CircEaseInOut(float t, float b, float c, float d) { }

		public static float CircEaseOut(float t, float b, float c, float d) { }

		public static float CircEaseOutIn(float t, float b, float c, float d) { }

		public static float CubicEaseIn(float t, float b, float c, float d) { }

		public static float CubicEaseInOut(float t, float b, float c, float d) { }

		public static float CubicEaseOut(float t, float b, float c, float d) { }

		public static float CubicEaseOutIn(float t, float b, float c, float d) { }

		public static float ElasticEaseIn(float t, float b, float c, float d) { }

		public static float ElasticEaseInOut(float t, float b, float c, float d) { }

		public static float ElasticEaseOut(float t, float b, float c, float d) { }

		public static float ElasticEaseOutIn(float t, float b, float c, float d) { }

		public static float ExpoEaseIn(float t, float b, float c, float d) { }

		public static float ExpoEaseInOut(float t, float b, float c, float d) { }

		public static float ExpoEaseOut(float t, float b, float c, float d) { }

		public static float ExpoEaseOutIn(float t, float b, float c, float d) { }

		public static float Linear(float t, float b, float c, float d) { }

		public static float QuadEaseIn(float t, float b, float c, float d) { }

		public static float QuadEaseInOut(float t, float b, float c, float d) { }

		public static float QuadEaseOut(float t, float b, float c, float d) { }

		public static float QuadEaseOutIn(float t, float b, float c, float d) { }

		public static float QuartEaseIn(float t, float b, float c, float d) { }

		public static float QuartEaseInOut(float t, float b, float c, float d) { }

		public static float QuartEaseOut(float t, float b, float c, float d) { }

		public static float QuartEaseOutIn(float t, float b, float c, float d) { }

		public static float QuintEaseIn(float t, float b, float c, float d) { }

		public static float QuintEaseInOut(float t, float b, float c, float d) { }

		public static float QuintEaseOut(float t, float b, float c, float d) { }

		public static float QuintEaseOutIn(float t, float b, float c, float d) { }

		public static float SineEaseIn(float t, float b, float c, float d) { }

		public static float SineEaseInOut(float t, float b, float c, float d) { }

		public static float SineEaseOut(float t, float b, float c, float d) { }

		public static float SineEaseOutIn(float t, float b, float c, float d) { }

	}


	public static float Angle(Vector2 direction) { }

	public static float Average(float v1, float v2) { }

	public static float Ease(float from, float to, float t, EaseType type) { }

	public static float FacingNormalized(Vector3 dir1, Vector3 dir2) { }

	public static float LerpUnclamped(float from, float to, float t) { }

	public static Vector3 LerpUnclamped(Vector3 from, Vector3 to, float t) { }

	public static float NearestAngle(float to, float angle1, float angle2) { }

	public static float SmoothClamp(float value, float min, float max, float scrollMax, EaseType easeType = 5) { }

	public static float SpringLerp(float strength, float deltaTime) { }

	public static float SpringLerp(float from, float to, float strength, float deltaTime) { }

	public static Vector3 SpringLerp(Vector3 from, Vector3 to, float strength, float deltaTime) { }

	public static Quaternion SpringLerp(Quaternion from, Quaternion to, float strength, float deltaTime) { }

	public static int Wrap(int max, int value) { }

	public static float Wrap(float max, float value) { }

	public static float WrapAngle(float angle) { }

}

