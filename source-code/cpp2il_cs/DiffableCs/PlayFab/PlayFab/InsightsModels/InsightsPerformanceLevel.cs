namespace PlayFab.InsightsModels;

public class InsightsPerformanceLevel : PlayFabBaseModel
{
	public int ActiveEventExports; //Field offset: 0x10
	public int CacheSizeMB; //Field offset: 0x14
	public int Concurrency; //Field offset: 0x18
	public double CreditsPerMinute; //Field offset: 0x20
	public int EventsPerSecond; //Field offset: 0x28
	public int Level; //Field offset: 0x2C
	public int MaxMemoryPerQueryMB; //Field offset: 0x30
	public int VirtualCpuCores; //Field offset: 0x34

	public InsightsPerformanceLevel() { }

}

