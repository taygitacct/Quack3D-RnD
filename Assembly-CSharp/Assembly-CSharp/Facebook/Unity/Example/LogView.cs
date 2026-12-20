using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Facebook.Unity.Example
{
	// Token: 0x0200083E RID: 2110
	internal class LogView : ConsoleBase
	{
		// Token: 0x06003A08 RID: 14856 RVA: 0x0018D808 File Offset: 0x0018BA08
		public static void AddLog(string log)
		{
			LogView.events.Insert(0, string.Format("{0}\n{1}\n", DateTime.Now.ToString(LogView.datePatt), log));
		}

		// Token: 0x06003A09 RID: 14857 RVA: 0x0018D840 File Offset: 0x0018BA40
		protected void OnGUI()
		{
			GUILayout.BeginVertical(Array.Empty<GUILayoutOption>());
			GUILayout.Space(Screen.safeArea.yMin + 10f);
			if (base.Button("Back"))
			{
				base.GoBack();
			}
			base.ScrollPosition = GUILayout.BeginScrollView(base.ScrollPosition, new GUILayoutOption[]
			{
				GUILayout.MinWidth((float)ConsoleBase.MainWindowFullWidth)
			});
			GUILayout.TextArea(string.Join("\n", LogView.events.ToArray<string>()), base.TextStyle, new GUILayoutOption[]
			{
				GUILayout.ExpandHeight(true),
				GUILayout.MaxWidth((float)ConsoleBase.MainWindowWidth)
			});
			GUILayout.EndScrollView();
			GUILayout.EndVertical();
		}

		// Token: 0x0400394C RID: 14668
		private static string datePatt = "M/d/yyyy hh:mm:ss tt";

		// Token: 0x0400394D RID: 14669
		private static IList<string> events = new List<string>();
	}
}
