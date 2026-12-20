using System;

// Token: 0x02000387 RID: 903
[Serializable]
public class InitTxn
{
	// Token: 0x170003F8 RID: 1016
	// (get) Token: 0x06001E75 RID: 7797 RVA: 0x000BCB5A File Offset: 0x000BAD5A
	public string httpcontent
	{
		get
		{
			return "";
		}
	}

	// Token: 0x040017B2 RID: 6066
	public long orderid;

	// Token: 0x040017B3 RID: 6067
	public long steamid;

	// Token: 0x040017B4 RID: 6068
	public int appid;

	// Token: 0x040017B5 RID: 6069
	public int itemcount;

	// Token: 0x040017B6 RID: 6070
	public int userid;

	// Token: 0x040017B7 RID: 6071
	public string language;

	// Token: 0x040017B8 RID: 6072
	public string currency;

	// Token: 0x040017B9 RID: 6073
	public string usersession;

	// Token: 0x040017BA RID: 6074
	public string ipaddress;

	// Token: 0x040017BB RID: 6075
	public int[] itemid;

	// Token: 0x040017BC RID: 6076
	public int[] qty;

	// Token: 0x040017BD RID: 6077
	public double[] amount;

	// Token: 0x040017BE RID: 6078
	private double[] _usdAmount;

	// Token: 0x040017BF RID: 6079
	public string[] description;

	// Token: 0x040017C0 RID: 6080
	public string[] category;
}
