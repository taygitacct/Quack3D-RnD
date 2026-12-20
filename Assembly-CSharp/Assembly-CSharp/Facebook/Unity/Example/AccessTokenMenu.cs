using System;

namespace Facebook.Unity.Example
{
	// Token: 0x02000840 RID: 2112
	internal class AccessTokenMenu : MenuBase
	{
		// Token: 0x06003A18 RID: 14872 RVA: 0x0018DE76 File Offset: 0x0018C076
		protected override void GetGui()
		{
			if (base.Button("Refresh Access Token"))
			{
				FB.Mobile.RefreshCurrentAccessToken(new FacebookDelegate<IAccessTokenRefreshResult>(base.HandleResult));
			}
		}
	}
}
