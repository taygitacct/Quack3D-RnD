using System;
using System.Collections.Generic;

namespace Facebook.Unity.Example
{
	// Token: 0x02000841 RID: 2113
	internal class AppEvents : MenuBase
	{
		// Token: 0x06003A1A RID: 14874 RVA: 0x0018DEA0 File Offset: 0x0018C0A0
		protected override void GetGui()
		{
			if (base.Button("Log FB App Event"))
			{
				base.Status = "Logged FB.AppEvent";
				FB.LogAppEvent("fb_mobile_achievement_unlocked", null, new Dictionary<string, object>
				{
					{
						"fb_description",
						"Clicked 'Log AppEvent' button"
					}
				});
				LogView.AddLog("You may see results showing up at https://www.facebook.com/analytics/" + FB.AppId);
			}
		}
	}
}
