using System;
using System.Collections.Generic;
using System.Text;
using Facebook.MiniJSON;
using Facebook.Unity;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000052 RID: 82
public class FBWindowsTournamentsManager : MonoBehaviour
{
	// Token: 0x06000220 RID: 544 RVA: 0x0000EE4C File Offset: 0x0000D04C
	private Dictionary<string, string> ConvertDataToDict(string UTF8String)
	{
		Encoding unicode = Encoding.Unicode;
		byte[] array = Encoding.Convert(Encoding.UTF8, unicode, Encoding.UTF8.GetBytes(UTF8String));
		char[] array2 = new char[unicode.GetCharCount(array, 0, array.Length)];
		Encoding.Unicode.GetChars(array, 0, array.Length, array2, 0);
		Dictionary<string, object> dictionary = Json.Deserialize(new string(array2)) as Dictionary<string, object>;
		Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
		if (dictionary != null)
		{
			using (Dictionary<string, object>.Enumerator enumerator = dictionary.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<string, object> keyValuePair = enumerator.Current;
					dictionary2.Add(keyValuePair.Key, (keyValuePair.Value == null) ? "" : keyValuePair.Value.ToString());
				}
				return dictionary2;
			}
		}
		Debug.LogError("Wrong Data Json");
		return dictionary2;
	}

	// Token: 0x06000221 RID: 545 RVA: 0x0000EF28 File Offset: 0x0000D128
	public void Button_CreateTournament()
	{
		FB.CreateTournament(int.Parse(this.InitialScore.text), this.Title.text, this.Image.text, this.SortOrder.options[this.SortOrder.value].text, this.ScoreFormat.options[this.ScoreFormat.value].text, this.ConvertDataToDict(this.Data.text), new FacebookDelegate<ITournamentResult>(this.CallbackCreateTournament));
	}

	// Token: 0x06000222 RID: 546 RVA: 0x0000EFBD File Offset: 0x0000D1BD
	private void CallbackCreateTournament(ITournamentResult result)
	{
		if (result.Error != null)
		{
			this.Logger.DebugErrorLog(result.Error);
			return;
		}
		this.Logger.DebugLog(result.RawResult);
	}

	// Token: 0x06000223 RID: 547 RVA: 0x0000EFEA File Offset: 0x0000D1EA
	public void Button_PostSessionScore()
	{
		FB.PostSessionScore(int.Parse(this.Score.text), new FacebookDelegate<ISessionScoreResult>(this.CallbackPostSessionScore));
	}

	// Token: 0x06000224 RID: 548 RVA: 0x0000F00D File Offset: 0x0000D20D
	private void CallbackPostSessionScore(ISessionScoreResult result)
	{
		if (result.Error != null)
		{
			this.Logger.DebugErrorLog(result.Error);
			return;
		}
		this.Logger.DebugLog(result.RawResult);
	}

	// Token: 0x06000225 RID: 549 RVA: 0x0000F03A File Offset: 0x0000D23A
	public void Button_PostTournamentScore()
	{
		FB.PostTournamentScore(int.Parse(this.Score.text), new FacebookDelegate<ITournamentScoreResult>(this.CallbackPostTournamentScore));
	}

	// Token: 0x06000226 RID: 550 RVA: 0x0000F05D File Offset: 0x0000D25D
	private void CallbackPostTournamentScore(ITournamentScoreResult result)
	{
		if (result.Error != null)
		{
			this.Logger.DebugErrorLog(result.Error);
			return;
		}
		this.Logger.DebugLog(result.RawResult);
	}

	// Token: 0x06000227 RID: 551 RVA: 0x0000F08A File Offset: 0x0000D28A
	public void Button_ShareTournament()
	{
		FB.ShareTournament(int.Parse(this.Score.text), this.ConvertDataToDict(this.ShareData.text), new FacebookDelegate<ITournamentScoreResult>(this.CallbackShareTournament));
	}

	// Token: 0x06000228 RID: 552 RVA: 0x0000F0BE File Offset: 0x0000D2BE
	private void CallbackShareTournament(ITournamentScoreResult result)
	{
		if (result.Error != null)
		{
			this.Logger.DebugErrorLog(result.Error);
			return;
		}
		this.Logger.DebugLog(result.RawResult);
	}

	// Token: 0x06000229 RID: 553 RVA: 0x0000F0EB File Offset: 0x0000D2EB
	public void Button_GetTournament()
	{
		FB.GetTournament(new FacebookDelegate<ITournamentResult>(this.CallbackGetTournament));
	}

	// Token: 0x0600022A RID: 554 RVA: 0x0000F0FE File Offset: 0x0000D2FE
	private void CallbackGetTournament(ITournamentResult result)
	{
		if (result.Error != null)
		{
			this.Logger.DebugErrorLog(result.Error);
			return;
		}
		this.Logger.DebugLog(result.RawResult);
	}

	// Token: 0x040001A2 RID: 418
	public FBWindowsLogsManager Logger;

	// Token: 0x040001A3 RID: 419
	public InputField Title;

	// Token: 0x040001A4 RID: 420
	public InputField Image;

	// Token: 0x040001A5 RID: 421
	public Dropdown SortOrder;

	// Token: 0x040001A6 RID: 422
	public Dropdown ScoreFormat;

	// Token: 0x040001A7 RID: 423
	public InputField Data;

	// Token: 0x040001A8 RID: 424
	public InputField InitialScore;

	// Token: 0x040001A9 RID: 425
	public InputField Score;

	// Token: 0x040001AA RID: 426
	public InputField ShareData;
}
