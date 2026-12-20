using System;

namespace Facebook.Unity.Example
{
	// Token: 0x02000842 RID: 2114
	internal class AppLinks : MenuBase
	{
		// Token: 0x06003A1C RID: 14876 RVA: 0x0018DF0C File Offset: 0x0018C10C
		protected override void GetGui()
		{
			if (base.Button("Get App Link"))
			{
				FB.GetAppLink(new FacebookDelegate<IAppLinkResult>(base.HandleResult));
			}
			if (Constants.IsMobile && base.Button("Fetch Deferred App Link"))
			{
				FB.Mobile.FetchDeferredAppLinkData(new FacebookDelegate<IAppLinkResult>(base.HandleResult));
			}
		}
	}
}
