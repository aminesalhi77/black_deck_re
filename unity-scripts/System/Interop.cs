using System;
using Microsoft.Win32.SafeHandles;

internal static class Interop
{
	internal static class NetSecurityNative
	{
		internal sealed class GssApiException : Exception
		{
			private readonly Status _minorStatus;

			public GssApiException(string message)
			{
			}

			public GssApiException(Status majorStatus, Status minorStatus)
			{
			}

			private static string GetGssApiDisplayStatus(Status majorStatus, Status minorStatus, string helpText)
			{
				return null;
			}

			private static string GetGssApiDisplayStatus(Status status, bool isMinor)
			{
				return null;
			}
		}

		internal struct GssBuffer : IDisposable
		{
			internal ulong _length;

			internal IntPtr _data;

			internal int Copy(byte[] destination, int offset)
			{
				return 0;
			}

			internal byte[] ToByteArray()
			{
				return null;
			}

			public void Dispose()
			{
			}
		}

		internal enum Status : uint
		{
			GSS_S_COMPLETE = 0u,
			GSS_S_CONTINUE_NEEDED = 1u,
			GSS_S_BAD_MECH = 65536u,
			GSS_S_BAD_NAME = 131072u,
			GSS_S_BAD_NAMETYPE = 196608u,
			GSS_S_BAD_BINDINGS = 262144u,
			GSS_S_BAD_STATUS = 327680u,
			GSS_S_BAD_SIG = 393216u,
			GSS_S_NO_CRED = 458752u,
			GSS_S_NO_CONTEXT = 524288u,
			GSS_S_DEFECTIVE_TOKEN = 589824u,
			GSS_S_DEFECTIVE_CREDENTIAL = 655360u,
			GSS_S_CREDENTIALS_EXPIRED = 720896u,
			GSS_S_CONTEXT_EXPIRED = 786432u,
			GSS_S_FAILURE = 851968u,
			GSS_S_BAD_QOP = 917504u,
			GSS_S_UNAUTHORIZED = 983040u,
			GSS_S_UNAVAILABLE = 1048576u,
			GSS_S_DUPLICATE_ELEMENT = 1114112u,
			GSS_S_NAME_NOT_MN = 1179648u
		}

		[Flags]
		internal enum GssFlags : uint
		{
			GSS_C_DELEG_FLAG = 1u,
			GSS_C_MUTUAL_FLAG = 2u,
			GSS_C_REPLAY_FLAG = 4u,
			GSS_C_SEQUENCE_FLAG = 8u,
			GSS_C_CONF_FLAG = 0x10u,
			GSS_C_INTEG_FLAG = 0x20u,
			GSS_C_ANON_FLAG = 0x40u,
			GSS_C_PROT_READY_FLAG = 0x80u,
			GSS_C_TRANS_FLAG = 0x100u,
			GSS_C_DCE_STYLE = 0x1000u,
			GSS_C_IDENTIFY_FLAG = 0x2000u,
			GSS_C_EXTENDED_ERROR_FLAG = 0x4000u,
			GSS_C_DELEG_POLICY_FLAG = 0x8000u
		}

		internal static void ReleaseGssBuffer(IntPtr bufferPtr, ulong length)
		{
		}

		internal static Status DisplayMinorStatus(out Status minorStatus, Status statusValue, ref GssBuffer buffer)
		{
			minorStatus = default;
			return Status.GSS_S_COMPLETE;
		}

		internal static Status DisplayMajorStatus(out Status minorStatus, Status statusValue, ref GssBuffer buffer)
		{
			minorStatus = default;
			return Status.GSS_S_COMPLETE;
		}

		internal static Status ImportUserName(out Status minorStatus, string inputName, int inputNameByteCount, out SafeGssNameHandle outputName)
		{
			minorStatus = default;
			outputName = null;
			return Status.GSS_S_COMPLETE;
		}

		internal static Status ImportPrincipalName(out Status minorStatus, string inputName, int inputNameByteCount, out SafeGssNameHandle outputName)
		{
			minorStatus = default;
			outputName = null;
			return Status.GSS_S_COMPLETE;
		}

		internal static Status ReleaseName(out Status minorStatus, ref IntPtr inputName)
		{
			minorStatus = default;
			return Status.GSS_S_COMPLETE;
		}

		internal static Status InitiateCredSpNego(out Status minorStatus, SafeGssNameHandle desiredName, out SafeGssCredHandle outputCredHandle)
		{
			minorStatus = default;
			outputCredHandle = null;
			return Status.GSS_S_COMPLETE;
		}

		internal static Status InitiateCredWithPassword(out Status minorStatus, bool isNtlm, SafeGssNameHandle desiredName, string password, int passwordLen, out SafeGssCredHandle outputCredHandle)
		{
			minorStatus = default;
			outputCredHandle = null;
			return Status.GSS_S_COMPLETE;
		}

		internal static Status ReleaseCred(out Status minorStatus, ref IntPtr credHandle)
		{
			minorStatus = default;
			return Status.GSS_S_COMPLETE;
		}

		internal static Status InitSecContext(out Status minorStatus, SafeGssCredHandle initiatorCredHandle, ref SafeGssContextHandle contextHandle, bool isNtlmOnly, SafeGssNameHandle targetName, uint reqFlags, byte[] inputBytes, int inputLength, ref GssBuffer token, out uint retFlags, out int isNtlmUsed)
		{
			minorStatus = default;
			retFlags = default;
			isNtlmUsed = default;
			return Status.GSS_S_COMPLETE;
		}

		internal static Status DeleteSecContext(out Status minorStatus, ref IntPtr contextHandle)
		{
			minorStatus = default;
			return Status.GSS_S_COMPLETE;
		}

		private static Status Wrap(out Status minorStatus, SafeGssContextHandle contextHandle, bool isEncrypt, byte[] inputBytes, int offset, int count, ref GssBuffer outBuffer)
		{
			minorStatus = default;
			return Status.GSS_S_COMPLETE;
		}

		private static Status Unwrap(out Status minorStatus, SafeGssContextHandle contextHandle, byte[] inputBytes, int offset, int count, ref GssBuffer outBuffer)
		{
			minorStatus = default;
			return Status.GSS_S_COMPLETE;
		}

		internal static Status WrapBuffer(out Status minorStatus, SafeGssContextHandle contextHandle, bool isEncrypt, byte[] inputBytes, int offset, int count, ref GssBuffer outBuffer)
		{
			minorStatus = default;
			return Status.GSS_S_COMPLETE;
		}

		internal static Status UnwrapBuffer(out Status minorStatus, SafeGssContextHandle contextHandle, byte[] inputBytes, int offset, int count, ref GssBuffer outBuffer)
		{
			minorStatus = default;
			return Status.GSS_S_COMPLETE;
		}
	}
}
