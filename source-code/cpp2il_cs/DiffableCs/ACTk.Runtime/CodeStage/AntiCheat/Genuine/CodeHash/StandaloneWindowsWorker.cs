namespace CodeStage.AntiCheat.Genuine.CodeHash;

[Nullable(0)]
[NullableContext(1)]
internal class StandaloneWindowsWorker : BaseWorker
{

	public StandaloneWindowsWorker() { }

	public virtual void Execute() { }

	private void GenerateHashThread(object folder) { }

	public static BuildHashes GetBuildHashes(string buildPath, FileFilter[] fileFilters, SHA1Wrapper sha1) { }

}

