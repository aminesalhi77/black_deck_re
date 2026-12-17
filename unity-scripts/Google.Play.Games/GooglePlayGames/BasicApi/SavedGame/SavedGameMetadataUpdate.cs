using System;

namespace GooglePlayGames.BasicApi.SavedGame;

public struct SavedGameMetadataUpdate
{
	public struct Builder
	{
		internal bool mDescriptionUpdated;

		internal string mNewDescription;

		internal bool mCoverImageUpdated;

		internal byte[] mNewPngCoverImage;

		internal TimeSpan? mNewPlayedTime;

		public Builder WithUpdatedDescription(string description)
		{
			return default;
		}

		public Builder WithUpdatedPngCoverImage(byte[] newPngCoverImage)
		{
			return default;
		}

		public Builder WithUpdatedPlayedTime(TimeSpan newPlayedTime)
		{
			return default;
		}

		public SavedGameMetadataUpdate Build()
		{
			return default;
		}
	}

	private readonly bool mDescriptionUpdated = false;

	private readonly string mNewDescription = null;

	private readonly bool mCoverImageUpdated = false;

	private readonly byte[] mNewPngCoverImage = null;

	private readonly TimeSpan? mNewPlayedTime = null;

	public bool IsDescriptionUpdated => false;

	public string UpdatedDescription => null;

	public bool IsCoverImageUpdated => false;

	public byte[] UpdatedPngCoverImage => null;

	public bool IsPlayedTimeUpdated => false;

	public TimeSpan? UpdatedPlayedTime => null;

	private SavedGameMetadataUpdate(Builder builder)
	{
	}
}
