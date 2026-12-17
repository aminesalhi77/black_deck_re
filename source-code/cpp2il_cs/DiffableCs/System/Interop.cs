//Type is in global namespace

internal static class Interop
{
	public static class NetSecurityNative
	{
		public sealed class GssApiException : Exception
		{
			private readonly Status _minorStatus; //Field offset: 0x8C

			public GssApiException(string message) { }

			public GssApiException(Status majorStatus, Status minorStatus) { }

			private static string GetGssApiDisplayStatus(Status majorStatus, Status minorStatus, string helpText) { }

			private static string GetGssApiDisplayStatus(Status status, bool isMinor) { }

		}

		public struct GssBuffer : IDisposable
		{
			internal ulong _length; //Field offset: 0x0
			internal IntPtr _data; //Field offset: 0x8

			internal int Copy(Byte[] destination, int offset) { }

			public override void Dispose() { }

			internal Byte[] ToByteArray() { }

		}

		[Flags]
		public enum GssFlags
		{
			GSS_C_DELEG_FLAG = 1,
			GSS_C_MUTUAL_FLAG = 2,
			GSS_C_REPLAY_FLAG = 4,
			GSS_C_SEQUENCE_FLAG = 8,
			GSS_C_CONF_FLAG = 16,
			GSS_C_INTEG_FLAG = 32,
			GSS_C_ANON_FLAG = 64,
			GSS_C_PROT_READY_FLAG = 128,
			GSS_C_TRANS_FLAG = 256,
			GSS_C_DCE_STYLE = 4096,
			GSS_C_IDENTIFY_FLAG = 8192,
			GSS_C_EXTENDED_ERROR_FLAG = 16384,
			GSS_C_DELEG_POLICY_FLAG = 32768,
		}

		public enum Status
		{
			GSS_S_COMPLETE = 0,
			GSS_S_CONTINUE_NEEDED = 1,
			GSS_S_BAD_MECH = 65536,
			GSS_S_BAD_NAME = 131072,
			GSS_S_BAD_NAMETYPE = 196608,
			GSS_S_BAD_BINDINGS = 262144,
			GSS_S_BAD_STATUS = 327680,
			GSS_S_BAD_SIG = 393216,
			GSS_S_NO_CRED = 458752,
			GSS_S_NO_CONTEXT = 524288,
			GSS_S_DEFECTIVE_TOKEN = 589824,
			GSS_S_DEFECTIVE_CREDENTIAL = 655360,
			GSS_S_CREDENTIALS_EXPIRED = 720896,
			GSS_S_CONTEXT_EXPIRED = 786432,
			GSS_S_FAILURE = 851968,
			GSS_S_BAD_QOP = 917504,
			GSS_S_UNAUTHORIZED = 983040,
			GSS_S_UNAVAILABLE = 1048576,
			GSS_S_DUPLICATE_ELEMENT = 1114112,
			GSS_S_NAME_NOT_MN = 1179648,
		}


		internal static Status DeleteSecContext(out Status minorStatus, ref IntPtr contextHandle) { }

		internal static Status DisplayMajorStatus(out Status minorStatus, Status statusValue, ref GssBuffer buffer) { }

		internal static Status DisplayMinorStatus(out Status minorStatus, Status statusValue, ref GssBuffer buffer) { }

		internal static Status ImportPrincipalName(out Status minorStatus, string inputName, int inputNameByteCount, out SafeGssNameHandle outputName) { }

		internal static Status ImportUserName(out Status minorStatus, string inputName, int inputNameByteCount, out SafeGssNameHandle outputName) { }

		internal static Status InitiateCredSpNego(out Status minorStatus, SafeGssNameHandle desiredName, out SafeGssCredHandle outputCredHandle) { }

		internal static Status InitiateCredWithPassword(out Status minorStatus, bool isNtlm, SafeGssNameHandle desiredName, string password, int passwordLen, out SafeGssCredHandle outputCredHandle) { }

		internal static Status InitSecContext(out Status minorStatus, SafeGssCredHandle initiatorCredHandle, ref SafeGssContextHandle contextHandle, bool isNtlmOnly, SafeGssNameHandle targetName, uint reqFlags, Byte[] inputBytes, int inputLength, ref GssBuffer token, out uint retFlags, out int isNtlmUsed) { }

		internal static Status ReleaseCred(out Status minorStatus, ref IntPtr credHandle) { }

		internal static void ReleaseGssBuffer(IntPtr bufferPtr, ulong length) { }

		internal static Status ReleaseName(out Status minorStatus, ref IntPtr inputName) { }

		private static Status Unwrap(out Status minorStatus, SafeGssContextHandle contextHandle, Byte[] inputBytes, int offset, int count, ref GssBuffer outBuffer) { }

		internal static Status UnwrapBuffer(out Status minorStatus, SafeGssContextHandle contextHandle, Byte[] inputBytes, int offset, int count, ref GssBuffer outBuffer) { }

		private static Status Wrap(out Status minorStatus, SafeGssContextHandle contextHandle, bool isEncrypt, Byte[] inputBytes, int offset, int count, ref GssBuffer outBuffer) { }

		internal static Status WrapBuffer(out Status minorStatus, SafeGssContextHandle contextHandle, bool isEncrypt, Byte[] inputBytes, int offset, int count, ref GssBuffer outBuffer) { }

	}


}

