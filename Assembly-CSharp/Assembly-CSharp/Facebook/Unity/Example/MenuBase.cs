using System;
using System.Linq;
using UnityEngine;

namespace Facebook.Unity.Example
{
	// Token: 0x0200083F RID: 2111
	internal abstract class MenuBase : ConsoleBase
	{
		// Token: 0x06003A0C RID: 14860
		protected abstract void GetGui();

		// Token: 0x06003A0D RID: 14861 RVA: 0x0018D90C File Offset: 0x0018BB0C
		protected virtual bool ShowDialogModeSelector()
		{
			return false;
		}

		// Token: 0x06003A0E RID: 14862 RVA: 0x0018D90F File Offset: 0x0018BB0F
		protected virtual bool ShowBackButton()
		{
			return true;
		}

		// Token: 0x06003A0F RID: 14863 RVA: 0x0018D914 File Offset: 0x0018BB14
		protected void HandleResult(IResult result)
		{
			if (result == null)
			{
				base.LastResponse = "Null Response\n";
				LogView.AddLog(base.LastResponse);
				return;
			}
			base.LastResponseTexture = null;
			if (!string.IsNullOrEmpty(result.Error))
			{
				base.Status = "Error - Check log for details";
				base.LastResponse = "Error Response:\n" + result.Error;
			}
			else if (result.Cancelled)
			{
				base.Status = "Cancelled - Check log for details";
				base.LastResponse = "Cancelled Response:\n" + result.RawResult;
			}
			else if (!string.IsNullOrEmpty(result.RawResult))
			{
				base.Status = "Success - Check log for details";
				base.LastResponse = "Success Response:\n" + result.RawResult;
			}
			else
			{
				base.LastResponse = "Empty Response\n";
			}
			LogView.AddLog(result.ToString());
		}

		// Token: 0x06003A10 RID: 14864 RVA: 0x0018D9E4 File Offset: 0x0018BBE4
		protected void HandleLimitedLoginResult(IResult result)
		{
			if (result == null)
			{
				base.LastResponse = "Null Response\n";
				LogView.AddLog(base.LastResponse);
				return;
			}
			base.LastResponseTexture = null;
			if (!string.IsNullOrEmpty(result.Error))
			{
				base.Status = "Error - Check log for details";
				base.LastResponse = "Error Response:\n" + result.Error;
			}
			else if (result.Cancelled)
			{
				base.Status = "Cancelled - Check log for details";
				base.LastResponse = "Cancelled Response:\n" + result.RawResult;
			}
			else if (!string.IsNullOrEmpty(result.RawResult))
			{
				base.Status = "Success - Check log for details";
				base.LastResponse = "Success Response:\n" + result.RawResult;
			}
			else
			{
				base.LastResponse = "Empty Response\n";
			}
			string text = "Limited login results\n\n";
			Profile profile = FB.Mobile.CurrentProfile();
			text = text + "name: " + profile.Name + "\n";
			text = text + "id: " + profile.UserID + "\n";
			text = text + "email: " + profile.Email + "\n";
			text = text + "pic URL: " + profile.ImageURL + "\n";
			text = text + "birthday: " + profile.Birthday.ToString() + "\n";
			string str = text;
			string str2 = "age range: ";
			UserAgeRange ageRange = profile.AgeRange;
			text = str + str2 + ((ageRange != null) ? ageRange.ToString() : null) + "\n";
			text = text + "first name: " + profile.FirstName + "\n";
			text = text + "middle name: " + profile.MiddleName + "\n";
			text = text + "last name: " + profile.LastName + "\n";
			text = text + "friends: " + string.Join(",", profile.FriendIDs) + "\n";
			if (profile.Hometown != null)
			{
				text = text + "hometown: " + profile.Hometown.Name + "\n";
			}
			if (profile.Location != null)
			{
				text = text + "location: " + profile.Location.Name + "\n";
			}
			text = text + "gender: " + profile.Gender + "\n";
			LogView.AddLog(text);
		}

		// Token: 0x06003A11 RID: 14865 RVA: 0x0018DC24 File Offset: 0x0018BE24
		protected void OnGUI()
		{
			if (base.IsHorizontalLayout())
			{
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				GUILayout.BeginVertical(Array.Empty<GUILayoutOption>());
			}
			GUILayout.Space(Screen.safeArea.yMin + 10f);
			GUILayout.Label(base.GetType().Name, base.LabelStyle, Array.Empty<GUILayoutOption>());
			this.AddStatus();
			base.ScrollPosition = GUILayout.BeginScrollView(base.ScrollPosition, new GUILayoutOption[]
			{
				GUILayout.MinWidth((float)ConsoleBase.MainWindowFullWidth)
			});
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			if (this.ShowBackButton())
			{
				this.AddBackButton();
			}
			this.AddLogButton();
			if (this.ShowBackButton())
			{
				GUILayout.Label(GUIContent.none, new GUILayoutOption[]
				{
					GUILayout.MinWidth((float)ConsoleBase.MarginFix)
				});
			}
			GUILayout.EndHorizontal();
			if (this.ShowDialogModeSelector())
			{
				this.AddDialogModeButtons();
			}
			GUILayout.BeginVertical(Array.Empty<GUILayoutOption>());
			this.GetGui();
			GUILayout.Space(10f);
			GUILayout.EndVertical();
			GUILayout.EndScrollView();
		}

		// Token: 0x06003A12 RID: 14866 RVA: 0x0018DD26 File Offset: 0x0018BF26
		private void AddStatus()
		{
			GUILayout.Space(5f);
			GUILayout.Box("Status: " + base.Status, base.TextStyle, new GUILayoutOption[]
			{
				GUILayout.MinWidth((float)ConsoleBase.MainWindowWidth)
			});
		}

		// Token: 0x06003A13 RID: 14867 RVA: 0x0018DD61 File Offset: 0x0018BF61
		private void AddBackButton()
		{
			GUI.enabled = ConsoleBase.MenuStack.Any<string>();
			if (base.Button("Back"))
			{
				base.GoBack();
			}
			GUI.enabled = true;
		}

		// Token: 0x06003A14 RID: 14868 RVA: 0x0018DD8B File Offset: 0x0018BF8B
		private void AddLogButton()
		{
			if (base.Button("Log"))
			{
				base.SwitchMenu(typeof(LogView));
			}
		}

		// Token: 0x06003A15 RID: 14869 RVA: 0x0018DDAC File Offset: 0x0018BFAC
		private void AddDialogModeButtons()
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			foreach (object obj in Enum.GetValues(typeof(ShareDialogMode)))
			{
				this.AddDialogModeButton((ShareDialogMode)obj);
			}
			GUILayout.EndHorizontal();
		}

		// Token: 0x06003A16 RID: 14870 RVA: 0x0018DE20 File Offset: 0x0018C020
		private void AddDialogModeButton(ShareDialogMode mode)
		{
			bool enabled = GUI.enabled;
			GUI.enabled = (enabled && mode != MenuBase.shareDialogMode);
			if (base.Button(mode.ToString()))
			{
				MenuBase.shareDialogMode = mode;
				FB.Mobile.ShareDialogMode = mode;
			}
			GUI.enabled = enabled;
		}

		// Token: 0x0400394E RID: 14670
		private static ShareDialogMode shareDialogMode;
	}
}
