namespace CodeStage.AntiCheat.Genuine.CodeHash;

[Nullable(0)]
[NullableContext(1)]
internal class AndroidWorker : BaseWorker
{
	[Nullable(0)]
	[Obfuscation(Exclude = True, ApplyToMembers = False)]
	private class CodeHashGeneratorCallback : AndroidJavaProxy
	{
		private readonly AndroidWorker parent; //Field offset: 0x20

		public CodeHashGeneratorCallback(AndroidWorker parent) { }

		[Obfuscation(Exclude = True)]
		public void OnError(string errorMessage) { }

		[Obfuscation(Exclude = True)]
		public void OnSuccess(string buildPath, String[] paths, String[] hashes, string summaryHash) { }

	}


	public AndroidWorker() { }

	public virtual void Execute() { }

	private String[] GenerateStringArrayFromFilters(FileFilter[] filters) { }

}

