namespace System.Net;

internal class BaseLoggingObject
{

	internal BaseLoggingObject() { }

	internal override void Dump(Byte[] buffer) { }

	internal override void Dump(Byte[] buffer, int length) { }

	internal override void Dump(Byte[] buffer, int offset, int length) { }

	internal override void Dump(IntPtr pBuffer, int offset, int length) { }

	internal override void DumpArray(bool shouldClose) { }

	internal override void DumpArrayToConsole() { }

	internal override void DumpArrayToFile(bool shouldClose) { }

	internal override void EnterFunc(string funcname) { }

	internal override void Flush() { }

	internal override void Flush(bool close) { }

	internal override void LeaveFunc(string funcname) { }

	internal override void LoggingMonitorTick() { }

	internal override void PrintLine(string msg) { }

}

