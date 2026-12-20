using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200029E RID: 670
public class CutsceneCinemaManager : MonoBehaviour
{
	// Token: 0x1700026B RID: 619
	// (get) Token: 0x06001341 RID: 4929 RVA: 0x00070E75 File Offset: 0x0006F075
	public int CutsceneCount
	{
		get
		{
			if (this._cutscenes != null)
			{
				return this._cutscenes.Count;
			}
			return 0;
		}
	}

	// Token: 0x06001342 RID: 4930 RVA: 0x00070E8C File Offset: 0x0006F08C
	public void GetAllCutscenes()
	{
		this._cutscenes = new List<CutsceneCinema>();
		Dictionary<string, CutsceneCinema> dictionary = new Dictionary<string, CutsceneCinema>();
		CutsceneCinema[] array = UnityEngine.Object.FindObjectsOfType<CutsceneCinema>();
		this._cutscenes.AddRange(array);
		foreach (CutsceneCinema cutsceneCinema in array)
		{
			dictionary.Add(cutsceneCinema.CutsceneName, cutsceneCinema);
			cutsceneCinema.SetActorsAndGroups();
		}
	}

	// Token: 0x06001343 RID: 4931 RVA: 0x00070EE8 File Offset: 0x0006F0E8
	public void PrepForBundle()
	{
		foreach (CutsceneCinema cutsceneCinema in this._cutscenes)
		{
			cutsceneCinema.PrepForBundle();
		}
	}

	// Token: 0x04000E19 RID: 3609
	public List<CutsceneCinema> _cutscenes;
}
