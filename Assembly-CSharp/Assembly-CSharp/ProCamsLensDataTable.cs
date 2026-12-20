using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// Token: 0x0200002A RID: 42
public class ProCamsLensDataTable
{
	// Token: 0x17000025 RID: 37
	// (get) Token: 0x06000124 RID: 292 RVA: 0x00009D0E File Offset: 0x00007F0E
	public static ProCamsLensDataTable Instance
	{
		get
		{
			if (ProCamsLensDataTable._singleton == null)
			{
				ProCamsLensDataTable._singleton = new ProCamsLensDataTable();
				ProCamsLensDataTable._singleton.LoadData();
			}
			return ProCamsLensDataTable._singleton;
		}
	}

	// Token: 0x17000026 RID: 38
	// (get) Token: 0x06000125 RID: 293 RVA: 0x00009D30 File Offset: 0x00007F30
	public List<ProCamsLensDataTable.FilmFormatData>.Enumerator FilmFormatDataEmumerator
	{
		get
		{
			return this._filmFormats.GetEnumerator();
		}
	}

	// Token: 0x17000027 RID: 39
	// (get) Token: 0x06000126 RID: 294 RVA: 0x00009D3D File Offset: 0x00007F3D
	public int NumFilmFormats
	{
		get
		{
			return this._filmFormats.Count;
		}
	}

	// Token: 0x06000127 RID: 295 RVA: 0x00009D4C File Offset: 0x00007F4C
	public ProCamsLensDataTable.FilmFormatData GetFilmFormat(string formatName)
	{
		int count = this._filmFormats.Count;
		for (int i = 0; i < count; i++)
		{
			if (this._filmFormats[i]._formatName == formatName)
			{
				return this._filmFormats[i];
			}
		}
		if (count > 0)
		{
			return this._filmFormats[0];
		}
		return null;
	}

	// Token: 0x06000128 RID: 296 RVA: 0x00009DAC File Offset: 0x00007FAC
	public ScreenSize GetScreenSize(ProCamsLensDataTable.FilmFormatData format, string screenSizeName)
	{
		if (format != null)
		{
			foreach (ScreenSize screenSize in format._screenSizes)
			{
				if (screenSize.name == screenSizeName)
				{
					return screenSize;
				}
			}
		}
		return default(ScreenSize);
	}

	// Token: 0x06000129 RID: 297 RVA: 0x00009E18 File Offset: 0x00008018
	public void LoadData()
	{
		this.LoadLensData();
	}

	// Token: 0x0600012A RID: 298 RVA: 0x00009E20 File Offset: 0x00008020
	public void LoadLensData()
	{
		this._filmFormats = new List<ProCamsLensDataTable.FilmFormatData>();
		TextAsset textAsset = (TextAsset)Resources.Load("CinemaSuite_LensData", typeof(TextAsset));
		if (textAsset == null)
		{
			Debug.LogError("File 'CinemaSuite_LensData.txt' is not found in Resources folder. Unable to load lens data.");
			return;
		}
		ProCamsLensDataTable.FilmFormatData filmFormatData = null;
		string[] array = textAsset.text.Split("\n"[0], StringSplitOptions.None);
		int num = array.Length;
		for (int i = 0; i < num; i++)
		{
			string text = array[i].Trim();
			if (!text.StartsWith("#"))
			{
				int length = text.Length;
				if (filmFormatData == null)
				{
					if (text.StartsWith("Name="))
					{
						int num2 = text.IndexOf("=") + 1;
						if (num2 < length)
						{
							string text2 = text.Substring(num2).Trim();
							if (text2.Length != 0)
							{
								filmFormatData = new ProCamsLensDataTable.FilmFormatData();
								filmFormatData._formatName = text2;
							}
						}
					}
					else if (length != 0)
					{
						Debug.LogError("Invalid data at line: " + i.ToString());
					}
				}
				else if (length == 0)
				{
					this._filmFormats.Add(filmFormatData);
					filmFormatData = null;
				}
				else if (text.StartsWith("Aspect="))
				{
					int num3 = text.IndexOf("=") + 1;
					if (num3 < length)
					{
						string text3 = text.Substring(num3).Trim();
						int num4 = text3.IndexOf(":");
						if (num4 > 0 && num4 < length)
						{
							string text4 = text3.Substring(0, num4).Trim();
							string text5 = text3.Substring(num4 + 1).Trim();
							float num5 = 0f;
							float num6 = 0f;
							if (!float.TryParse(text4, NumberStyles.Number, CultureInfo.InvariantCulture, out num5) || num5 <= 0f)
							{
								Debug.LogError("Invalid number: " + text4 + " at line " + (i + 1).ToString());
								return;
							}
							if (!float.TryParse(text5, NumberStyles.Number, CultureInfo.InvariantCulture, out num6) || num6 <= 0f)
							{
								Debug.LogError("Invalid number: " + text5 + " at line " + (i + 1).ToString());
								return;
							}
							filmFormatData._aspect = num5 / num6;
						}
					}
				}
				else if (text.StartsWith("ScreenSize"))
				{
					int num7 = text.IndexOf("=") + 1;
					if (num7 < length)
					{
						string[] array2 = text.Substring(num7).Split(","[0], StringSplitOptions.None);
						if (array2 == null || array2.Length != 2)
						{
							Debug.LogError("Invalid screen size entry at line " + (i + 1).ToString());
							return;
						}
						string name = array2[0].Trim();
						int num8 = 0;
						if (!int.TryParse(array2[1].Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out num8) || num8 <= 0)
						{
							Debug.LogError("Invalid screen size at line " + (i + 1).ToString());
							return;
						}
						filmFormatData._screenSizes.Add(new ScreenSize(name, num8));
					}
				}
				else if (text.StartsWith("FocalLength"))
				{
					int num9 = text.IndexOf("=") + 1;
					if (num9 < length)
					{
						string[] array3 = text.Substring(num9).Split(","[0], StringSplitOptions.None);
						if (array3 == null || array3.Length != 5)
						{
							Debug.LogError("Invalid data for focal length at line " + (i + 1).ToString());
							return;
						}
						string text6 = array3[0].Trim();
						if (text6.Length == 0)
						{
							Debug.LogError("Invalid lens kit name at line " + (i + 1).ToString());
							return;
						}
						int num10 = 0;
						if (!int.TryParse(array3[1].TrimEnd('m'), NumberStyles.Number, CultureInfo.InvariantCulture, out num10) || num10 <= 0)
						{
							Debug.LogError("Invalid focal length at line " + (i + 1).ToString());
							return;
						}
						float num11 = 0f;
						if (!float.TryParse(array3[2].Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out num11) || num11 < 0f)
						{
							Debug.LogError("Invalid nodal offset at line " + (i + 1).ToString());
							return;
						}
						float num12 = 0f;
						if (!float.TryParse(array3[3].Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out num12) || num12 <= 0f)
						{
							Debug.LogError("Invalid real FOV at line " + (i + 1).ToString());
							return;
						}
						float num13 = 0f;
						if (!float.TryParse(array3[4].Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out num13) || num13 <= 0f)
						{
							Debug.LogError("Invalid Unity FOV at line " + (i + 1).ToString());
							return;
						}
						filmFormatData.AddFocalLengthData(text6, num10, num11, num12, num13);
					}
				}
			}
		}
	}

	// Token: 0x04000107 RID: 263
	private static ProCamsLensDataTable _singleton;

	// Token: 0x04000108 RID: 264
	private List<ProCamsLensDataTable.FilmFormatData> _filmFormats;

	// Token: 0x020008F2 RID: 2290
	public class FOVData
	{
		// Token: 0x06003DAC RID: 15788 RVA: 0x0019A5BB File Offset: 0x001987BB
		public FOVData(int focalLength, float nodalOffset, float realFOV, float unityFOV)
		{
			this._focalLength = focalLength;
			this._nodalOffset = nodalOffset;
			this._realHFOV = realFOV;
			this._unityVFOV = unityFOV;
		}

		// Token: 0x04003B6D RID: 15213
		public int _focalLength;

		// Token: 0x04003B6E RID: 15214
		public float _nodalOffset;

		// Token: 0x04003B6F RID: 15215
		public float _realHFOV;

		// Token: 0x04003B70 RID: 15216
		public float _unityVFOV;
	}

	// Token: 0x020008F3 RID: 2291
	public class LensKitData
	{
		// Token: 0x04003B71 RID: 15217
		public string _lensKit;

		// Token: 0x04003B72 RID: 15218
		public List<ProCamsLensDataTable.FOVData> _fovDataset = new List<ProCamsLensDataTable.FOVData>();
	}

	// Token: 0x020008F4 RID: 2292
	public class FilmFormatData
	{
		// Token: 0x06003DAE RID: 15790 RVA: 0x0019A5F4 File Offset: 0x001987F4
		public void AddFocalLengthData(string lensKit, int focalLength, float nodalOffset, float realFOV, float unityFOV)
		{
			ProCamsLensDataTable.LensKitData lensKitData = null;
			int count = this._lensKits.Count;
			for (int i = 0; i < count; i++)
			{
				if (this._lensKits[i]._lensKit.Equals(lensKit))
				{
					lensKitData = this._lensKits[i];
					break;
				}
			}
			if (lensKitData == null)
			{
				lensKitData = new ProCamsLensDataTable.LensKitData();
				lensKitData._lensKit = lensKit;
				this._lensKits.Add(lensKitData);
			}
			lensKitData._fovDataset.Add(new ProCamsLensDataTable.FOVData(focalLength, nodalOffset, realFOV, unityFOV));
		}

		// Token: 0x06003DAF RID: 15791 RVA: 0x0019A675 File Offset: 0x00198875
		public ProCamsLensDataTable.LensKitData GetLensKitData(int index)
		{
			if (index >= 0 && index < this._lensKits.Count)
			{
				return this._lensKits[index];
			}
			return null;
		}

		// Token: 0x06003DB0 RID: 15792 RVA: 0x0019A698 File Offset: 0x00198898
		public ProCamsLensDataTable.FOVData GetFOVData(int lensKitIndex, int lensIndex)
		{
			ProCamsLensDataTable.LensKitData lensKitData = this.GetLensKitData(lensKitIndex);
			if (lensKitData != null && lensIndex >= 0 && lensIndex < lensKitData._fovDataset.Count)
			{
				return lensKitData._fovDataset[lensIndex];
			}
			return null;
		}

		// Token: 0x04003B73 RID: 15219
		public string _formatName;

		// Token: 0x04003B74 RID: 15220
		public float _aspect;

		// Token: 0x04003B75 RID: 15221
		public List<ScreenSize> _screenSizes = new List<ScreenSize>();

		// Token: 0x04003B76 RID: 15222
		public List<ProCamsLensDataTable.LensKitData> _lensKits = new List<ProCamsLensDataTable.LensKitData>();
	}
}
