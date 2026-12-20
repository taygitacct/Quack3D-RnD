using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x020002CE RID: 718
public class Account
{
	// Token: 0x1700029B RID: 667
	// (get) Token: 0x0600157E RID: 5502 RVA: 0x0008257A File Offset: 0x0008077A
	public bool IsDragonGuardian
	{
		get
		{
			return Util.BitGet(this.iu0, 16);
		}
	}

	// Token: 0x1700029C RID: 668
	// (get) Token: 0x0600157F RID: 5503 RVA: 0x0008258C File Offset: 0x0008078C
	public Player SelectedCharacter
	{
		get
		{
			Player result;
			if (this.chars.TryGetValue(this.SelectedCharID, out result))
			{
				return result;
			}
			Player player = (from x in this.chars.Values
			where !x.bDeleted
			orderby x.DisconnectTS descending
			select x).FirstOrDefault<Player>();
			if (player != null)
			{
				this.SelectedCharID = player.ID;
			}
			return player;
		}
	}

	// Token: 0x1700029D RID: 669
	// (get) Token: 0x06001580 RID: 5504 RVA: 0x00082619 File Offset: 0x00080819
	public BundleInfo Characters_Bundle
	{
		get
		{
			if (this.bundles.ContainsKey("Characters"))
			{
				return this.bundles["Characters"];
			}
			return null;
		}
	}

	// Token: 0x1700029E RID: 670
	// (get) Token: 0x06001581 RID: 5505 RVA: 0x0008263F File Offset: 0x0008083F
	public BundleInfo GameAssets_Bundle
	{
		get
		{
			if (this.bundles.ContainsKey("GameAssets"))
			{
				return this.bundles["GameAssets"];
			}
			return null;
		}
	}

	// Token: 0x1700029F RID: 671
	// (get) Token: 0x06001582 RID: 5506 RVA: 0x00082665 File Offset: 0x00080865
	public BundleInfo Maps_Bundle
	{
		get
		{
			if (this.bundles.ContainsKey("Maps"))
			{
				return this.bundles["Maps"];
			}
			return null;
		}
	}

	// Token: 0x06001583 RID: 5507 RVA: 0x0008268B File Offset: 0x0008088B
	public bool BitFlagExists(string name, byte index)
	{
		return !string.IsNullOrEmpty(name) && index > 0;
	}

	// Token: 0x06001584 RID: 5508 RVA: 0x0008269C File Offset: 0x0008089C
	public bool CheckBitFlag(string name, byte index)
	{
		if (!this.BitFlagExists(name, index))
		{
			return true;
		}
		if (name == "iu0")
		{
			return Util.BitGet(this.iu0, (int)index);
		}
		return name == "iu1" && Util.BitGet(this.iu1, (int)index);
	}

	// Token: 0x06001585 RID: 5509 RVA: 0x000826EC File Offset: 0x000808EC
	public bool OwnsProduct(ProductDetail productdetail)
	{
		if (this.BitFlagExists(productdetail.BitFlagName, (byte)productdetail.BitFlagIndex))
		{
			if (productdetail.BitFlagName == "iu0")
			{
				return Util.BitGet(this.iu0, productdetail.BitFlagIndex);
			}
			if (productdetail.BitFlagName == "iu1")
			{
				return Util.BitGet(this.iu1, productdetail.BitFlagIndex);
			}
			if (productdetail.BitFlagName == "ic9" && productdetail.BitFlagIndex == 63)
			{
				return Session.Account.SelectedCharacter.IsGuardian;
			}
		}
		return false;
	}

	// Token: 0x04001020 RID: 4128
	public int UserID;

	// Token: 0x04001021 RID: 4129
	public int SelectedCharID;

	// Token: 0x04001022 RID: 4130
	public string strToken;

	// Token: 0x04001023 RID: 4131
	public int AccessLevel;

	// Token: 0x04001024 RID: 4132
	public string strCountryCode;

	// Token: 0x04001025 RID: 4133
	public int LevelCap;

	// Token: 0x04001026 RID: 4134
	public long EventBitTracker;

	// Token: 0x04001027 RID: 4135
	public string strRegion;

	// Token: 0x04001028 RID: 4136
	public long iu0;

	// Token: 0x04001029 RID: 4137
	public long iu1;

	// Token: 0x0400102A RID: 4138
	public int MicroCurrency;

	// Token: 0x0400102B RID: 4139
	public int FreeCharSlots;

	// Token: 0x0400102C RID: 4140
	public int GuardianCharSlots;

	// Token: 0x0400102D RID: 4141
	public int PurchasedCharSlots;

	// Token: 0x0400102E RID: 4142
	public int DeletedCharacterLimit;

	// Token: 0x0400102F RID: 4143
	public Dictionary<int, Player> chars = new Dictionary<int, Player>();

	// Token: 0x04001030 RID: 4144
	public Dictionary<string, BundleInfo> bundles = new Dictionary<string, BundleInfo>();

	// Token: 0x04001031 RID: 4145
	public bool IsDcPromotion;

	// Token: 0x04001032 RID: 4146
	public CellData CharSelectData;
}
