using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200003F RID: 63
public class SavePage : MonoBehaviour
{
	// Token: 0x060001C0 RID: 448 RVA: 0x0000D090 File Offset: 0x0000B290
	private void Awake()
	{
		this.LOGS_FOLDER_PATH = string.Format("{0}/Logs", Application.persistentDataPath);
		this.PLAYER_PREFS_PATH = string.Format("/data/data/{0}/shared_prefs/{0}.v2.playerprefs.xml", Application.identifier);
		this.SAVE_FILE_PATH = Application.persistentDataPath + "/savefile.txt";
		this._logScroller = base.transform.root.GetComponent<UIState>().logScroller;
	}

	// Token: 0x060001C1 RID: 449 RVA: 0x0000D0F8 File Offset: 0x0000B2F8
	public void OnLogPlayerPrefsBtnClick()
	{
		int @int = PlayerPrefs.GetInt("muted");
		this._logScroller.Log("muted: " + @int.ToString());
	}

	// Token: 0x060001C2 RID: 450 RVA: 0x0000D12C File Offset: 0x0000B32C
	public void OnSavePlayerPrefsBtnClick()
	{
		this._logScroller.Log("PlayerPrefs Saved\n" + this.PLAYER_PREFS_PATH);
		PlayerPrefs.Save();
	}

	// Token: 0x060001C3 RID: 451 RVA: 0x0000D14E File Offset: 0x0000B34E
	public void OnDeleteLogFilesBtnClick()
	{
		Directory.Delete(this.LOGS_FOLDER_PATH, true);
		this._logScroller.Log("All Logs Deleted");
	}

	// Token: 0x060001C4 RID: 452 RVA: 0x0000D16C File Offset: 0x0000B36C
	public void OnSaveLogsBtnClick()
	{
		this._logScroller.Log("Saving Logs to Disk");
		if (!Directory.Exists(this.LOGS_FOLDER_PATH))
		{
			Directory.CreateDirectory(this.LOGS_FOLDER_PATH);
		}
		string text = string.Format("{0}/{1}.txt", this.LOGS_FOLDER_PATH, DateTimeOffset.Now.ToUnixTimeSeconds());
		try
		{
			File.AppendAllLines(text, this._logScroller.texts);
			this._logScroller.Log("Logs saved to " + text);
		}
		catch (Exception ex)
		{
			this._logScroller.Log("ERR: Failed to save logs\n" + ex.Message);
		}
	}

	// Token: 0x060001C5 RID: 453 RVA: 0x0000D21C File Offset: 0x0000B41C
	public void OnAppendSaveFileBtnClick()
	{
		this._logScroller.Log("Appending to Save File");
		try
		{
			File.AppendAllText(this.SAVE_FILE_PATH, this._customInputField.text + "\n");
			this._customInputField.text = "";
			this._logScroller.Log("Appended to\n" + this.SAVE_FILE_PATH);
		}
		catch (Exception ex)
		{
			this._logScroller.Log("ERR: Failed to append to save file\n" + ex.Message);
		}
	}

	// Token: 0x060001C6 RID: 454 RVA: 0x0000D2B4 File Offset: 0x0000B4B4
	public void OnDeleteSaveFileBtnClick()
	{
		File.Delete(this.SAVE_FILE_PATH);
		this._logScroller.Log("Save File Deleted");
	}

	// Token: 0x060001C7 RID: 455 RVA: 0x0000D2D4 File Offset: 0x0000B4D4
	public void OnLogSaveFileBtnClick()
	{
		this._logScroller.Log("Loading Save File");
		try
		{
			string[] array = File.ReadAllLines(this.SAVE_FILE_PATH);
			this._logScroller.Log(string.Format("Save file has {0} lines:\n\n{1}", array.Length, string.Join("\n", array)));
		}
		catch (Exception ex)
		{
			this._logScroller.Log("ERR: Failed to load from save file\n" + ex.Message);
		}
	}

	// Token: 0x060001C8 RID: 456 RVA: 0x0000D358 File Offset: 0x0000B558
	public void OnLogSaveFilePathBtnClick()
	{
		this._logScroller.Log("Save file path\n" + this.SAVE_FILE_PATH);
	}

	// Token: 0x04000169 RID: 361
	[SerializeField]
	private Button _saveLogBtn;

	// Token: 0x0400016A RID: 362
	[SerializeField]
	private InputField _customInputField;

	// Token: 0x0400016B RID: 363
	[SerializeField]
	private Button _appendDataBtn;

	// Token: 0x0400016C RID: 364
	private string LOGS_FOLDER_PATH;

	// Token: 0x0400016D RID: 365
	private string PLAYER_PREFS_PATH;

	// Token: 0x0400016E RID: 366
	private string SAVE_FILE_PATH;

	// Token: 0x0400016F RID: 367
	private LogScroller _logScroller;
}
