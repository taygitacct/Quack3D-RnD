using System;
using UnityEngine.Networking;

// Token: 0x02000008 RID: 8
public class AcceptAllCertificatesSignedWithASpecificPublicKey : CertificateHandler
{
	// Token: 0x06000018 RID: 24 RVA: 0x0000244C File Offset: 0x0000064C
	protected override bool ValidateCertificate(byte[] certificateData)
	{
		return true;
	}
}
