using System;
using UnityEngine;

namespace Facebook.Unity.Example
{
	// Token: 0x02000849 RID: 2121
	internal class TournamentsMenu : MenuBase
	{
		// Token: 0x06003A39 RID: 14905 RVA: 0x0018EF58 File Offset: 0x0018D158
		protected override void GetGui()
		{
			bool enabled = GUI.enabled;
			GUI.enabled = (enabled && FB.IsLoggedIn);
			if (base.Button("Get Tournament"))
			{
				FB.Mobile.GetTournaments(new FacebookDelegate<IGetTournamentsResult>(this.GetTournamentsHandleResult));
			}
			GUILayout.Space(24f);
			base.LabelAndTextField("Score:", ref this.score);
			base.LabelAndTextField("TournamentID:", ref this.tournamentID);
			if (base.Button("Post Score to Tournament"))
			{
				FB.Mobile.UpdateTournament(this.tournamentID, int.Parse(this.score), new FacebookDelegate<ITournamentScoreResult>(base.HandleResult));
			}
			if (base.Button("Update Tournament and Share"))
			{
				FB.Mobile.UpdateAndShareTournament(this.tournamentID, int.Parse(this.score), new FacebookDelegate<IDialogResult>(base.HandleResult));
			}
			if (base.Button("Create Tournament and Share"))
			{
				FB.Mobile.CreateAndShareTournament(int.Parse(this.score), "Unity Tournament", TournamentSortOrder.HigherIsBetter, TournamentScoreFormat.Numeric, DateTime.UtcNow.AddHours(2.0), "Unity SDK Tournament", new FacebookDelegate<IDialogResult>(base.HandleResult));
			}
			GUI.enabled = enabled;
		}

		// Token: 0x06003A3A RID: 14906 RVA: 0x0018F074 File Offset: 0x0018D274
		private void GetTournamentsHandleResult(IGetTournamentsResult result)
		{
			LogView.AddLog("Getting first tournament id...");
			if (result == null)
			{
				this.tournamentID = "Empty result";
				LogView.AddLog("NULL result");
				return;
			}
			if (result.ResultDictionary != null)
			{
				string text;
				result.ResultDictionary.TryGetValue("0", out text);
				if (text != null)
				{
					LogView.AddLog("ResultDictionary");
					TournamentResult tournamentResult = new TournamentResult(new ResultContainer(text));
					if (tournamentResult != null)
					{
						LogView.AddLog("Tournament info ready");
						this.tournamentID = tournamentResult.TournamentId;
						LogView.AddLog("First id: " + this.tournamentID + " / " + tournamentResult.TournamentTitle);
					}
					else
					{
						LogView.AddLog("No tournament info");
					}
				}
				else
				{
					LogView.AddLog("No TryGetValue data");
				}
			}
			else
			{
				this.tournamentID = "Empty result";
				LogView.AddLog("Empty result");
			}
			base.HandleResult(result);
		}

		// Token: 0x04003969 RID: 14697
		private string score = string.Empty;

		// Token: 0x0400396A RID: 14698
		private string tournamentID = string.Empty;
	}
}
