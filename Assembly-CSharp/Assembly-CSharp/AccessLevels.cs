using System;

// Token: 0x020002CD RID: 717
public static class AccessLevels
{
	// Token: 0x0600157A RID: 5498 RVA: 0x00082530 File Offset: 0x00080730
	public static bool IsAdmin(Player player)
	{
		return player.AccessLevel == 100 || player.AccessLevel == 101;
	}

	// Token: 0x0600157B RID: 5499 RVA: 0x00082548 File Offset: 0x00080748
	public static bool IsTester(Player player)
	{
		return player.AccessLevel == 50 || player.AccessLevel == 55;
	}

	// Token: 0x0600157C RID: 5500 RVA: 0x00082560 File Offset: 0x00080760
	public static bool CanReceiveAdminMessages(Player player)
	{
		return AccessLevels.IsAdmin(player);
	}

	// Token: 0x0600157D RID: 5501 RVA: 0x00082568 File Offset: 0x00080768
	public static bool CanReceiveErrorMessages(Player player)
	{
		return AccessLevels.IsAdmin(player) || AccessLevels.IsTester(player);
	}

	// Token: 0x0400101A RID: 4122
	public const int Player = 0;

	// Token: 0x0400101B RID: 4123
	public const int Tester = 50;

	// Token: 0x0400101C RID: 4124
	public const int WhiteHat = 55;

	// Token: 0x0400101D RID: 4125
	public const int Moderator = 60;

	// Token: 0x0400101E RID: 4126
	public const int Admin = 100;

	// Token: 0x0400101F RID: 4127
	public const int SuperAdmin = 101;
}
