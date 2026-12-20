using System;

// Token: 0x02000598 RID: 1432
public class SavedPrefs
{
	// Token: 0x04002216 RID: 8726
	public const string PREFS_USERNAME = "USERNAME";

	// Token: 0x04002217 RID: 8727
	public const string PREFS_PASSWORD = "PASSWORD";

	// Token: 0x04002218 RID: 8728
	public const string PREFS_PASSWORD_ENCODE = "PASSWORDENCODE";

	// Token: 0x04002219 RID: 8729
	public const string PREFS_GUEST_GUID = "GUESTGUID";

	// Token: 0x0400221A RID: 8730
	public const string PREFS_GUEST_GUID_CONVERTED = "GUESTGUIDCONVERTED";

	// Token: 0x0400221B RID: 8731
	public const string PREFS_GUEST_GUID_CHAR_NAME = "GuestGuidCharName";

	// Token: 0x0400221C RID: 8732
	public const string PREFS_FACEBOOK_ACCESS_TOKEN = "FBAT";

	// Token: 0x0400221D RID: 8733
	public const string PREFS_APPLE_JSON_WEB_TOKEN = "JWT";

	// Token: 0x0400221E RID: 8734
	public const string PREFS_CURRENT_SERVER = "CurrentServer";

	// Token: 0x0400221F RID: 8735
	public const string PREFS_CURRENT_SERVER_ID = "CurrentServerID";

	// Token: 0x04002220 RID: 8736
	public const string PREFS_ENVIRONMENT = "Environment";

	// Token: 0x04002221 RID: 8737
	public const string PREFS_LAST_LOGIN_METHOD = "LastLoginMethod";

	// Token: 0x04002222 RID: 8738
	public const string PREFS_DISABLE_AUTOLOGIN = "DisableAutoLogin";

	// Token: 0x04002223 RID: 8739
	public const string PREFS_AQ3D_USER_ID = "HasAQ3DAccount";

	// Token: 0x04002224 RID: 8740
	public const string PREFS_APPLICATION_HAS_LAUNCHED = "FIRSTLAUNCH";

	// Token: 0x04002225 RID: 8741
	public const string PREFS_LINK_SOURCE = "LINKSOURCE";

	// Token: 0x04002226 RID: 8742
	public const string PREFS_CHAT_ERROR = "CHATERROR";

	// Token: 0x02000BA1 RID: 2977
	public enum LastLoginMethod
	{
		// Token: 0x04004845 RID: 18501
		None,
		// Token: 0x04004846 RID: 18502
		AQ3D,
		// Token: 0x04004847 RID: 18503
		Facebook,
		// Token: 0x04004848 RID: 18504
		Guest,
		// Token: 0x04004849 RID: 18505
		Apple
	}
}
