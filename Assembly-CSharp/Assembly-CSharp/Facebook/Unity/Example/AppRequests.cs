using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Facebook.Unity.Example
{
	// Token: 0x02000843 RID: 2115
	internal class AppRequests : MenuBase
	{
		// Token: 0x06003A1E RID: 14878 RVA: 0x0018DF64 File Offset: 0x0018C164
		protected override void GetGui()
		{
			if (base.Button("Select - Filter None"))
			{
				string message = "Test Message";
				IEnumerable<string> to = null;
				IEnumerable<object> filters = null;
				IEnumerable<string> excludeIds = null;
				FacebookDelegate<IAppRequestResult> callback = new FacebookDelegate<IAppRequestResult>(base.HandleResult);
				FB.AppRequest(message, to, filters, excludeIds, null, "", "", callback);
			}
			if (base.Button("Select - Filter app_users"))
			{
				List<object> filters2 = new List<object>
				{
					"app_users"
				};
				FB.AppRequest("Test Message", null, filters2, null, new int?(0), string.Empty, string.Empty, new FacebookDelegate<IAppRequestResult>(base.HandleResult));
			}
			if (base.Button("Select - Filter app_non_users"))
			{
				List<object> filters3 = new List<object>
				{
					"app_non_users"
				};
				FB.AppRequest("Test Message", null, filters3, null, new int?(0), string.Empty, string.Empty, new FacebookDelegate<IAppRequestResult>(base.HandleResult));
			}
			base.LabelAndTextField("Message: ", ref this.requestMessage);
			base.LabelAndTextField("To (optional): ", ref this.requestTo);
			base.LabelAndTextField("Filter (optional): ", ref this.requestFilter);
			base.LabelAndTextField("Exclude Ids (optional): ", ref this.requestExcludes);
			base.LabelAndTextField("Filters: ", ref this.requestExcludes);
			base.LabelAndTextField("Max Recipients (optional): ", ref this.requestMax);
			base.LabelAndTextField("Data (optional): ", ref this.requestData);
			base.LabelAndTextField("Title (optional): ", ref this.requestTitle);
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label("Request Action (optional): ", base.LabelStyle, new GUILayoutOption[]
			{
				GUILayout.MaxWidth(200f * base.ScaleFactor)
			});
			this.selectedAction = GUILayout.Toolbar(this.selectedAction, this.actionTypeStrings, base.ButtonStyle, new GUILayoutOption[]
			{
				GUILayout.MinHeight((float)ConsoleBase.ButtonHeight * base.ScaleFactor),
				GUILayout.MaxWidth((float)(ConsoleBase.MainWindowWidth - 150))
			});
			GUILayout.EndHorizontal();
			base.LabelAndTextField("Request Object ID (optional): ", ref this.requestObjectID);
			if (base.Button("Custom App Request"))
			{
				OGActionType? selectedOGActionType = this.GetSelectedOGActionType();
				if (selectedOGActionType != null)
				{
					FB.AppRequest(this.requestMessage, selectedOGActionType.Value, this.requestObjectID, string.IsNullOrEmpty(this.requestTo) ? null : this.requestTo.Split(',', StringSplitOptions.None), this.requestData, this.requestTitle, new FacebookDelegate<IAppRequestResult>(base.HandleResult));
					return;
				}
				FB.AppRequest(this.requestMessage, string.IsNullOrEmpty(this.requestTo) ? null : this.requestTo.Split(',', StringSplitOptions.None), string.IsNullOrEmpty(this.requestFilter) ? null : this.requestFilter.Split(',', StringSplitOptions.None).OfType<object>().ToList<object>(), string.IsNullOrEmpty(this.requestExcludes) ? null : this.requestExcludes.Split(',', StringSplitOptions.None), new int?(string.IsNullOrEmpty(this.requestMax) ? 0 : int.Parse(this.requestMax)), this.requestData, this.requestTitle, new FacebookDelegate<IAppRequestResult>(base.HandleResult));
			}
		}

		// Token: 0x06003A1F RID: 14879 RVA: 0x0018E270 File Offset: 0x0018C470
		private OGActionType? GetSelectedOGActionType()
		{
			string a = this.actionTypeStrings[this.selectedAction];
			if (a == OGActionType.SEND.ToString())
			{
				return new OGActionType?(OGActionType.SEND);
			}
			if (a == OGActionType.ASKFOR.ToString())
			{
				return new OGActionType?(OGActionType.ASKFOR);
			}
			if (a == OGActionType.TURN.ToString())
			{
				return new OGActionType?(OGActionType.TURN);
			}
			return null;
		}

		// Token: 0x0400394F RID: 14671
		private string requestMessage = string.Empty;

		// Token: 0x04003950 RID: 14672
		private string requestTo = string.Empty;

		// Token: 0x04003951 RID: 14673
		private string requestFilter = string.Empty;

		// Token: 0x04003952 RID: 14674
		private string requestExcludes = string.Empty;

		// Token: 0x04003953 RID: 14675
		private string requestMax = string.Empty;

		// Token: 0x04003954 RID: 14676
		private string requestData = string.Empty;

		// Token: 0x04003955 RID: 14677
		private string requestTitle = string.Empty;

		// Token: 0x04003956 RID: 14678
		private string requestObjectID = string.Empty;

		// Token: 0x04003957 RID: 14679
		private int selectedAction;

		// Token: 0x04003958 RID: 14680
		private string[] actionTypeStrings = new string[]
		{
			"NONE",
			OGActionType.SEND.ToString(),
			OGActionType.ASKFOR.ToString(),
			OGActionType.TURN.ToString()
		};
	}
}
