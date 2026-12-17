namespace Unity.Profiling;

[IsReadOnly]
public struct ProfilerCounterValue
{

	public T Value
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	[NullableContext(1)]
	public ProfilerCounterValue`1(ProfilerCategory category, string name, ProfilerMarkerDataUnit dataUnit) { }

	public T get_Value() { }

	public void set_Value(T value) { }

}

