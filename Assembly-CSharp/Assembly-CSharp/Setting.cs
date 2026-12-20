using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000594 RID: 1428
public class Setting<T> where T : IComparable, IConvertible
{
	// Token: 0x17000439 RID: 1081
	// (get) Token: 0x06002336 RID: 9014 RVA: 0x000D0AFF File Offset: 0x000CECFF
	// (set) Token: 0x06002337 RID: 9015 RVA: 0x000D0B07 File Offset: 0x000CED07
	private T lastValue { get; set; }

	// Token: 0x1700043A RID: 1082
	// (get) Token: 0x06002338 RID: 9016 RVA: 0x000D0B10 File Offset: 0x000CED10
	// (set) Token: 0x06002339 RID: 9017 RVA: 0x000D0B18 File Offset: 0x000CED18
	private T value { get; set; }

	// Token: 0x140000A5 RID: 165
	// (add) Token: 0x0600233A RID: 9018 RVA: 0x000D0B24 File Offset: 0x000CED24
	// (remove) Token: 0x0600233B RID: 9019 RVA: 0x000D0B5C File Offset: 0x000CED5C
	private event Action<T> saveDelegate;

	// Token: 0x0600233C RID: 9020 RVA: 0x000D0B91 File Offset: 0x000CED91
	public Setting(string playerPref, T defaultValue, Action<T> saveDelegate = null)
	{
		this.playerPref = playerPref;
		this.Default = defaultValue;
		this.lastValue = defaultValue;
		this.value = defaultValue;
		this.saveDelegate = saveDelegate;
		Setting<T>.settings.Add(this);
	}

	// Token: 0x0600233D RID: 9021 RVA: 0x000D0BC7 File Offset: 0x000CEDC7
	public static implicit operator T(Setting<T> setting)
	{
		return setting.value;
	}

	// Token: 0x0600233E RID: 9022 RVA: 0x000D0BD0 File Offset: 0x000CEDD0
	private void LoadValueFromPlayerPref()
	{
		if (!PlayerPrefs.HasKey(this.playerPref))
		{
			return;
		}
		if (typeof(T) == typeof(int))
		{
			this.value = (T)((object)PlayerPrefs.GetInt(this.playerPref));
			return;
		}
		if (typeof(T) == typeof(float))
		{
			this.value = (T)((object)PlayerPrefs.GetFloat(this.playerPref));
			return;
		}
		if (typeof(T) == typeof(string))
		{
			this.value = (T)((object)PlayerPrefs.GetString(this.playerPref));
			return;
		}
		if (typeof(T) == typeof(bool))
		{
			this.value = (T)((object)(PlayerPrefs.GetInt(this.playerPref) == 1));
		}
	}

	// Token: 0x0600233F RID: 9023 RVA: 0x000D0CC4 File Offset: 0x000CEEC4
	public void ResetToDefault(bool updatePref, bool savePrefsToDisk, bool broadcastUpdate)
	{
		this.Set(this.Default, updatePref, savePrefsToDisk, broadcastUpdate);
	}

	// Token: 0x06002340 RID: 9024 RVA: 0x000D0CD5 File Offset: 0x000CEED5
	public void Set(T newValue, bool updatePref = true, bool savePrefsToDisk = true, bool broadcastUpdate = true)
	{
		this.value = newValue;
		if (updatePref)
		{
			this.SaveToPrefs(savePrefsToDisk);
		}
		if (broadcastUpdate)
		{
			this.BroadcastUpdate();
		}
	}

	// Token: 0x06002341 RID: 9025 RVA: 0x000D0CF4 File Offset: 0x000CEEF4
	public void SaveToPrefs(bool savePrefsToDisk = true)
	{
		if (typeof(T) == typeof(int))
		{
			PlayerPrefs.SetInt(this.playerPref, (int)Convert.ChangeType(this.value, typeof(int)));
		}
		else if (typeof(T) == typeof(float))
		{
			PlayerPrefs.SetFloat(this.playerPref, (float)Convert.ChangeType(this.value, typeof(float)));
		}
		else if (typeof(T) == typeof(string))
		{
			PlayerPrefs.SetString(this.playerPref, (string)Convert.ChangeType(this.value, typeof(string)));
		}
		else if (typeof(T) == typeof(bool))
		{
			string key = this.playerPref;
			T value = this.value;
			PlayerPrefs.SetInt(key, (int)Convert.ChangeType((value.CompareTo(true) == 0) ? 1 : 0, typeof(int)));
		}
		if (savePrefsToDisk)
		{
			PlayerPrefs.Save();
		}
	}

	// Token: 0x06002342 RID: 9026 RVA: 0x000D0E43 File Offset: 0x000CF043
	public void BroadcastUpdate()
	{
		Action<T> action = this.saveDelegate;
		if (action == null)
		{
			return;
		}
		action(this.value);
	}

	// Token: 0x06002343 RID: 9027 RVA: 0x000D0E5C File Offset: 0x000CF05C
	public static void LoadAllValuesFromPlayerPrefs()
	{
		foreach (Setting<T> setting in Setting<T>.settings)
		{
			setting.LoadValueFromPlayerPref();
			setting.BroadcastUpdate();
		}
	}

	// Token: 0x04002086 RID: 8326
	private static List<Setting<T>> settings = new List<Setting<T>>();

	// Token: 0x04002087 RID: 8327
	public readonly T Default;

	// Token: 0x0400208A RID: 8330
	private readonly string playerPref;
}
