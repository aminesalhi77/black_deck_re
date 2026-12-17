namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class RemoteConfig
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<RCAdsPlaceDTO, RCAdsPlaceDTO> <>9__10_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<RCAdsGroupDTO, RCAdsGroupDTO> <>9__10_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal RCAdsPlaceDTO <DeepCopy>b__10_0(RCAdsPlaceDTO place) { }

		[NullableContext(0)]
		internal RCAdsGroupDTO <DeepCopy>b__10_1(RCAdsGroupDTO group) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		[Nullable(0)]
		public string place; //Field offset: 0x10

		public <>c__DisplayClass6_0() { }

		[NullableContext(0)]
		internal bool <findAdsPlace>b__0(RCAdsPlaceDTO item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		[Nullable(0)]
		public string group; //Field offset: 0x10

		public <>c__DisplayClass7_0() { }

		[NullableContext(0)]
		internal bool <findAdsGroup>b__0(RCAdsGroupDTO item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		[Nullable(0)]
		public RCAdsPlaceDTO place; //Field offset: 0x10

		public <>c__DisplayClass8_0() { }

		[NullableContext(0)]
		internal bool <UpdateAdsPlaces>b__0(RCAdsPlaceDTO t) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		[Nullable(0)]
		public RCAdsGroupDTO adGroup; //Field offset: 0x10

		public <>c__DisplayClass9_0() { }

		[NullableContext(0)]
		internal bool <UpdateAdsGroups>b__0(RCAdsGroupDTO t) { }

	}

	public RCAdsPlaceDTO[] ads_places; //Field offset: 0x10
	public RCAdsGroupDTO[] ads_groups; //Field offset: 0x18
	public RCAdsSettingsDTO ads_settings; //Field offset: 0x20
	public RCRuntimeDTO runtime; //Field offset: 0x28
	public RCSettingsDTO settings; //Field offset: 0x30
	public SayKitGameConfig game_settings; //Field offset: 0x38

	public RemoteConfig() { }

	public RemoteConfig DeepCopy() { }

	public RCAdsGroupDTO findAdsGroup(string group) { }

	public RCAdsPlaceDTO findAdsPlace(string place) { }

	public void UpdateAdsGroups(RCAdsGroupDTO[] newAdsGroups) { }

	public void UpdateAdsPlaces(RCAdsPlaceDTO[] newAdsPlaces) { }

}

