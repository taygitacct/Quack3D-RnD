using System;
using Assets.Scripts.NetworkClient.CommClasses;

namespace Assets.Scripts.Housing
{
	// Token: 0x020007BA RID: 1978
	public class HouseRole
	{
		// Token: 0x0600383F RID: 14399 RVA: 0x00185102 File Offset: 0x00183302
		public void Toggle(HouseRoleType roleType)
		{
			this.RoleBitField ^= 1 << (int)roleType;
			AEC.getInstance().sendRequest(new RequestHouseRoleUpdate(this));
			HousingManager.Instance.HandleHouseRoleUpdate(this);
		}

		// Token: 0x06003840 RID: 14400 RVA: 0x00185132 File Offset: 0x00183332
		public void UnsetRole(HouseRoleType roleType)
		{
			this.RoleBitField &= ~(1 << (int)roleType);
			AEC.getInstance().sendRequest(new RequestHouseRoleUpdate(this));
			HousingManager.Instance.HandleHouseRoleUpdate(this);
		}

		// Token: 0x06003841 RID: 14401 RVA: 0x00185163 File Offset: 0x00183363
		public void SetRole(HouseRoleType roleType)
		{
			this.RoleBitField |= 1 << (int)roleType;
			AEC.getInstance().sendRequest(new RequestHouseRoleUpdate(this));
			HousingManager.Instance.HandleHouseRoleUpdate(this);
		}

		// Token: 0x06003842 RID: 14402 RVA: 0x00185193 File Offset: 0x00183393
		public bool HasRole(HouseRoleType roleType)
		{
			return (this.RoleBitField & 1 << (int)roleType) == 1;
		}

		// Token: 0x06003843 RID: 14403 RVA: 0x001851A5 File Offset: 0x001833A5
		public bool CanEditRoleType(HouseRoleType roleType)
		{
			return HousingManager.Instance.PersonalHouseData.ContainsKey(this.HouseID);
		}

		// Token: 0x04003686 RID: 13958
		public int HouseID;

		// Token: 0x04003687 RID: 13959
		public int CharID;

		// Token: 0x04003688 RID: 13960
		public int RoleBitField;

		// Token: 0x04003689 RID: 13961
		public string CharName;
	}
}
