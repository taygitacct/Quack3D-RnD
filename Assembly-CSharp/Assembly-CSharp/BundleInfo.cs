using System;

// Token: 0x0200025F RID: 607
public class BundleInfo
{
	// Token: 0x06001036 RID: 4150 RVA: 0x0005EBD0 File Offset: 0x0005CDD0
	public BundleInfo(string filename, short version, long crcWeb, long crcAndroid, long crcIOS, long crcPC = 0L, long crcOSX = 0L, int dependency = 0)
	{
		this.FileName = filename;
		this.Version = version;
		this.CRCWeb = crcWeb;
		this.CRCAndroid = crcAndroid;
		this.CRCIOS = crcIOS;
		this.CRCPC = crcPC;
		this.CRCOSX = crcOSX;
		this.DependencyID = dependency;
	}

	// Token: 0x17000241 RID: 577
	// (get) Token: 0x06001037 RID: 4151 RVA: 0x0005EC20 File Offset: 0x0005CE20
	public long CRC
	{
		get
		{
			return 0L;
		}
	}

	// Token: 0x04000BFB RID: 3067
	public string FileName;

	// Token: 0x04000BFC RID: 3068
	public short Version;

	// Token: 0x04000BFD RID: 3069
	public long CRCWeb;

	// Token: 0x04000BFE RID: 3070
	public long CRCAndroid;

	// Token: 0x04000BFF RID: 3071
	public long CRCIOS;

	// Token: 0x04000C00 RID: 3072
	public long CRCPC;

	// Token: 0x04000C01 RID: 3073
	public long CRCOSX;

	// Token: 0x04000C02 RID: 3074
	public int DependencyID;
}
