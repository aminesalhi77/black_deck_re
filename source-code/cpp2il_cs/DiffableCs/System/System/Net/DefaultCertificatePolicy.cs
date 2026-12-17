namespace System.Net;

internal class DefaultCertificatePolicy : ICertificatePolicy
{

	public DefaultCertificatePolicy() { }

	public override bool CheckValidationResult(ServicePoint point, X509Certificate certificate, WebRequest request, int certificateProblem) { }

}

