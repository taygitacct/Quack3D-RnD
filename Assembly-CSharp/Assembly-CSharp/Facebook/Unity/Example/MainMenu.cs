using System;
using System.Collections.Generic;
using UnityEngine;

namespace Facebook.Unity.Example
{
	// Token: 0x02000846 RID: 2118
	internal sealed class MainMenu : MenuBase
	{
		// Token: 0x06003A28 RID: 14888 RVA: 0x0018E7CA File Offset: 0x0018C9CA
		protected override bool ShowBackButton()
		{
			return false;
		}

		// Token: 0x06003A29 RID: 14889 RVA: 0x0018E7D0 File Offset: 0x0018C9D0
		protected override void GetGui()
		{
			GUILayout.BeginVertical(Array.Empty<GUILayoutOption>());
			bool enabled = GUI.enabled;
			if (base.Button("FB.Init"))
			{
				FB.Init(new InitDelegate(this.OnInitComplete), new HideUnityDelegate(this.OnHideUnity), null);
				base.Status = "FB.Init() called with " + FB.AppId;
			}
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUI.enabled = (enabled && FB.IsInitialized);
			if (base.Button("Classic login"))
			{
				this.CallFBLogin(LoginTracking.ENABLED, new HashSet<MainMenu.Scope>
				{
					MainMenu.Scope.PublicProfile
				});
				base.Status = "Classic login called";
			}
			if (base.Button("Get publish_actions"))
			{
				this.CallFBLoginForPublish();
				base.Status = "Login (for publish_actions) called";
			}
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			if (base.Button("Limited login"))
			{
				this.CallFBLogin(LoginTracking.LIMITED, new HashSet<MainMenu.Scope>
				{
					MainMenu.Scope.PublicProfile
				});
				base.Status = "Limited login called";
			}
			if (base.Button("Limited login +friends"))
			{
				this.CallFBLogin(LoginTracking.LIMITED, new HashSet<MainMenu.Scope>
				{
					MainMenu.Scope.PublicProfile,
					MainMenu.Scope.UserFriends
				});
				base.Status = "Limited login +friends called";
			}
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			if (base.Button("Limited Login+bday"))
			{
				this.CallFBLogin(LoginTracking.LIMITED, new HashSet<MainMenu.Scope>
				{
					MainMenu.Scope.PublicProfile,
					MainMenu.Scope.UserBirthday
				});
				base.Status = "Limited login +bday called";
			}
			if (base.Button("Limited Login+agerange"))
			{
				this.CallFBLogin(LoginTracking.LIMITED, new HashSet<MainMenu.Scope>
				{
					MainMenu.Scope.PublicProfile,
					MainMenu.Scope.UserAgeRange
				});
				base.Status = "Limited login +agerange called";
			}
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			if (base.Button("Limited Login + location"))
			{
				this.CallFBLogin(LoginTracking.LIMITED, new HashSet<MainMenu.Scope>
				{
					MainMenu.Scope.PublicProfile,
					MainMenu.Scope.UserLocation
				});
			}
			if (base.Button("Limited Login + Hometown"))
			{
				this.CallFBLogin(LoginTracking.LIMITED, new HashSet<MainMenu.Scope>
				{
					MainMenu.Scope.PublicProfile,
					MainMenu.Scope.UserHometown
				});
			}
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			if (base.Button("Limited Login + Gender"))
			{
				this.CallFBLogin(LoginTracking.LIMITED, new HashSet<MainMenu.Scope>
				{
					MainMenu.Scope.PublicProfile,
					MainMenu.Scope.UserGender
				});
			}
			GUI.enabled = FB.IsLoggedIn;
			GUILayout.Label(GUIContent.none, new GUILayoutOption[]
			{
				GUILayout.MinWidth((float)ConsoleBase.MarginFix)
			});
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label(GUIContent.none, new GUILayoutOption[]
			{
				GUILayout.MinWidth((float)ConsoleBase.MarginFix)
			});
			GUILayout.EndHorizontal();
			if (base.Button("Logout"))
			{
				this.CallFBLogout();
				base.Status = "Logout called";
			}
			GUI.enabled = (enabled && FB.IsInitialized);
			if (base.Button("Share Dialog"))
			{
				base.SwitchMenu(typeof(DialogShare));
			}
			if (base.Button("App Requests"))
			{
				base.SwitchMenu(typeof(AppRequests));
			}
			if (base.Button("Graph Request"))
			{
				base.SwitchMenu(typeof(GraphRequest));
			}
			if (Constants.IsWeb && base.Button("Pay"))
			{
				base.SwitchMenu(typeof(Pay));
			}
			if (base.Button("App Events"))
			{
				base.SwitchMenu(typeof(AppEvents));
			}
			if (base.Button("App Links"))
			{
				base.SwitchMenu(typeof(AppLinks));
			}
			if (base.Button("Tournaments"))
			{
				base.SwitchMenu(typeof(TournamentsMenu));
			}
			if (Constants.IsMobile && base.Button("Access Token"))
			{
				base.SwitchMenu(typeof(AccessTokenMenu));
			}
			if (base.Button("UploadToMediaLibrary"))
			{
				base.SwitchMenu(typeof(UploadToMediaLibrary));
			}
			if (Constants.IsWeb && base.Button("Subscription"))
			{
				base.SwitchMenu(typeof(Subscription));
			}
			GUILayout.EndVertical();
			GUI.enabled = enabled;
		}

		// Token: 0x06003A2A RID: 14890 RVA: 0x0018EBDC File Offset: 0x0018CDDC
		private void CallFBLogin(LoginTracking mode, HashSet<MainMenu.Scope> scope)
		{
			List<string> list = new List<string>();
			if (scope.Contains(MainMenu.Scope.PublicProfile))
			{
				list.Add("public_profile");
			}
			if (scope.Contains(MainMenu.Scope.UserFriends))
			{
				list.Add("user_friends");
			}
			if (scope.Contains(MainMenu.Scope.UserBirthday))
			{
				list.Add("user_birthday");
			}
			if (scope.Contains(MainMenu.Scope.UserAgeRange))
			{
				list.Add("user_age_range");
			}
			if (scope.Contains(MainMenu.Scope.UserLocation))
			{
				list.Add("user_location");
			}
			if (scope.Contains(MainMenu.Scope.UserHometown))
			{
				list.Add("user_hometown");
			}
			if (scope.Contains(MainMenu.Scope.UserGender))
			{
				list.Add("user_gender");
			}
			if (Constants.IsWeb && base.Button("Subscription"))
			{
				base.SwitchMenu(typeof(Subscription));
			}
			if (mode != LoginTracking.ENABLED)
			{
				FB.Mobile.LoginWithTrackingPreference(LoginTracking.LIMITED, list, "limited_nonce123", new FacebookDelegate<ILoginResult>(base.HandleLimitedLoginResult));
				return;
			}
			if (Constants.CurrentPlatform == FacebookUnityPlatform.IOS)
			{
				FB.Mobile.LoginWithTrackingPreference(LoginTracking.ENABLED, list, "classic_nonce123", new FacebookDelegate<ILoginResult>(base.HandleResult));
				return;
			}
			FB.LogInWithReadPermissions(list, new FacebookDelegate<ILoginResult>(base.HandleResult));
		}

		// Token: 0x06003A2B RID: 14891 RVA: 0x0018ECEE File Offset: 0x0018CEEE
		private void CallFBLoginForPublish()
		{
			FB.LogInWithPublishPermissions(new List<string>
			{
				"publish_actions"
			}, new FacebookDelegate<ILoginResult>(base.HandleResult));
		}

		// Token: 0x06003A2C RID: 14892 RVA: 0x0018ED11 File Offset: 0x0018CF11
		private void CallFBLogout()
		{
			FB.LogOut();
		}

		// Token: 0x06003A2D RID: 14893 RVA: 0x0018ED18 File Offset: 0x0018CF18
		private void OnInitComplete()
		{
			base.Status = "Success - Check log for details";
			base.LastResponse = "Success Response: OnInitComplete Called\n";
			LogView.AddLog(string.Format("OnInitCompleteCalled IsLoggedIn='{0}' IsInitialized='{1}'", FB.IsLoggedIn, FB.IsInitialized));
			if (AccessToken.CurrentAccessToken != null)
			{
				LogView.AddLog(AccessToken.CurrentAccessToken.ToString());
			}
		}

		// Token: 0x06003A2E RID: 14894 RVA: 0x0018ED74 File Offset: 0x0018CF74
		private void OnHideUnity(bool isGameShown)
		{
			base.Status = "Success - Check log for details";
			base.LastResponse = string.Format("Success Response: OnHideUnity Called {0}\n", isGameShown);
			LogView.AddLog("Is game shown: " + isGameShown.ToString());
		}

		// Token: 0x02000E53 RID: 3667
		private enum Scope
		{
			// Token: 0x04005470 RID: 21616
			PublicProfile = 1,
			// Token: 0x04005471 RID: 21617
			UserFriends,
			// Token: 0x04005472 RID: 21618
			UserBirthday,
			// Token: 0x04005473 RID: 21619
			UserAgeRange,
			// Token: 0x04005474 RID: 21620
			PublishActions,
			// Token: 0x04005475 RID: 21621
			UserLocation,
			// Token: 0x04005476 RID: 21622
			UserHometown,
			// Token: 0x04005477 RID: 21623
			UserGender
		}
	}
}
