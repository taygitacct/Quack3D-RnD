using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// Token: 0x020005C6 RID: 1478
public class ContentAssetPicker : IDisposable
{
	// Token: 0x17000456 RID: 1110
	// (get) Token: 0x060024FF RID: 9471 RVA: 0x000D8F3E File Offset: 0x000D713E
	// (set) Token: 0x06002500 RID: 9472 RVA: 0x000D8F46 File Offset: 0x000D7146
	public BundleInfo Bundle { get; private set; }

	// Token: 0x17000457 RID: 1111
	// (get) Token: 0x06002501 RID: 9473 RVA: 0x000D8F4F File Offset: 0x000D714F
	// (set) Token: 0x06002502 RID: 9474 RVA: 0x000D8F57 File Offset: 0x000D7157
	public int BundleID { get; private set; }

	// Token: 0x06002503 RID: 9475 RVA: 0x000D8F60 File Offset: 0x000D7160
	public void Dispose()
	{
		this.ReleaseBundle();
		if (ContentAssetPicker.waiting == this)
		{
			ContentAssetPicker.waiting = null;
		}
	}

	// Token: 0x06002504 RID: 9476 RVA: 0x000D8F78 File Offset: 0x000D7178
	public void SetCurrent(BundleInfo bundle)
	{
		if (bundle != null && this.Bundle != null && bundle.FileName == this.Bundle.FileName && bundle.Version == this.Bundle.Version)
		{
			return;
		}
		this.Bundle = bundle;
		this.BundleID = 0;
		this.results.Clear();
		this.showResults = false;
		this.openList = null;
		this.ReleaseBundle();
		if (bundle != null && !string.IsNullOrEmpty(bundle.FileName))
		{
			this.SendSearch(bundle.FileName, true);
		}
	}

	// Token: 0x06002505 RID: 9477 RVA: 0x000D9008 File Offset: 0x000D7208
	public void Tick()
	{
		if (this.searching && Time.unscaledTime - this.searchSentTime > 10f)
		{
			this.searching = false;
			if (!this.silentLookup)
			{
				this.Status = "No response to the bundle search; the server may be running an older build.";
			}
		}
		if (this.Bundle != null && !string.IsNullOrEmpty(this.Bundle.FileName) && this.loadedFor != this.Bundle.FileName && !this.loading)
		{
			this.LoadContents();
		}
	}

	// Token: 0x06002506 RID: 9478 RVA: 0x000D908A File Offset: 0x000D728A
	private void SendSearch(string text, bool silent)
	{
		ContentAssetPicker.waiting = this;
		this.searching = true;
		this.silentLookup = silent;
		this.searchSentTime = Time.unscaledTime;
		Game.Instance.aec.sendRequest(new RequestGetBundles
		{
			Search = text
		});
	}

	// Token: 0x06002507 RID: 9479 RVA: 0x000D90C6 File Offset: 0x000D72C6
	public static void OnBundleResults(ResponseGetBundles response)
	{
		ContentAssetPicker contentAssetPicker = ContentAssetPicker.waiting;
		if (contentAssetPicker == null)
		{
			return;
		}
		contentAssetPicker.HandleResults(response);
	}

	// Token: 0x06002508 RID: 9480 RVA: 0x000D90D8 File Offset: 0x000D72D8
	private void HandleResults(ResponseGetBundles response)
	{
		this.searching = false;
		if (this.silentLookup)
		{
			ComBundleSummary comBundleSummary = response.Bundles.FirstOrDefault((ComBundleSummary b) => this.Bundle != null && b.Bundle != null && string.Equals(b.Bundle.FileName, this.Bundle.FileName, StringComparison.OrdinalIgnoreCase));
			if (comBundleSummary != null)
			{
				this.BundleID = comBundleSummary.ID;
			}
			return;
		}
		this.results.Clear();
		this.results.AddRange(from b in response.Bundles
		where b.Bundle != null
		select b);
		this.showResults = true;
		this.Status = (response.Message ?? (this.results.Count.ToString() + " bundle(s) found."));
	}

	// Token: 0x06002509 RID: 9481 RVA: 0x000D9190 File Offset: 0x000D7390
	private void LoadContents()
	{
		this.ReleaseBundle();
		BundleInfo bundle = this.Bundle;
		this.loading = true;
		this.loadError = null;
		this.loadedFor = bundle.FileName;
		this.loader = AssetBundleManager.LoadAssetBundle(bundle, delegate(AssetBundle ab)
		{
			if (this.Bundle == null || this.Bundle.FileName != bundle.FileName)
			{
				return;
			}
			this.loading = false;
			if (ab == null)
			{
				this.loadError = "Couldn't load " + bundle.FileName + ((this.loader != null && !string.IsNullOrEmpty(this.loader.Error)) ? (": " + this.loader.Error) : ".");
				return;
			}
			foreach (string path in ab.GetAllAssetNames())
			{
				string extension = Path.GetExtension(path);
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
				if (ContentAssetPicker.PrefabExtensions.Contains(extension))
				{
					this.prefabs.Add(fileNameWithoutExtension);
				}
				else if (ContentAssetPicker.TextureExtensions.Contains(extension))
				{
					this.textures.Add(fileNameWithoutExtension);
				}
			}
			this.prefabs.Sort(StringComparer.Ordinal);
			this.textures.Sort(StringComparer.Ordinal);
		});
	}

	// Token: 0x0600250A RID: 9482 RVA: 0x000D91F8 File Offset: 0x000D73F8
	private void ReleaseBundle()
	{
		if (this.loader != null)
		{
			this.loader.Dispose();
			this.loader = null;
		}
		this.loadedFor = null;
		this.loading = false;
		this.loadError = null;
		this.prefabs.Clear();
		this.textures.Clear();
	}

	// Token: 0x0600250B RID: 9483 RVA: 0x000D924C File Offset: 0x000D744C
	public List<string> PrefabOptions(ContentAssetPicker.Naming naming, bool genderBased)
	{
		IEnumerable<string> enumerable = this.prefabs;
		switch (naming)
		{
		case ContentAssetPicker.Naming.GenderPrefixed:
			enumerable = ContentAssetPicker.StripGender(enumerable);
			break;
		case ContentAssetPicker.Naming.Gloves:
			enumerable = from n in ContentAssetPicker.StripGender(enumerable)
			where n.EndsWith("_l") || n.EndsWith("_r")
			select n.Substring(0, n.Length - 2);
			break;
		case ContentAssetPicker.Naming.OptionalGender:
			enumerable = (genderBased ? ContentAssetPicker.StripGender(enumerable) : enumerable);
			enumerable = from n in enumerable
			where !n.EndsWith("_dual") && !n.EndsWith("_cast")
			select n;
			break;
		}
		return enumerable.Distinct<string>().ToList<string>();
	}

	// Token: 0x0600250C RID: 9484 RVA: 0x000D9314 File Offset: 0x000D7514
	public List<string> TextureOptions(bool genderPrefixed)
	{
		IEnumerable<string> source;
		if (!genderPrefixed)
		{
			IEnumerable<string> enumerable = this.textures;
			source = enumerable;
		}
		else
		{
			source = ContentAssetPicker.StripGender(this.textures);
		}
		return source.Distinct<string>().ToList<string>();
	}

	// Token: 0x0600250D RID: 9485 RVA: 0x000D9344 File Offset: 0x000D7544
	private static IEnumerable<string> StripGender(IEnumerable<string> names)
	{
		return from n in names
		where n.StartsWith("m_") || n.StartsWith("f_")
		select n.Substring(2);
	}

	// Token: 0x0600250E RID: 9486 RVA: 0x000D939C File Offset: 0x000D759C
	private void ResolveCase(string baseName, ContentAssetPicker.Naming naming, bool genderBased, bool texture, Action<string> done)
	{
		AssetBundleLoader assetBundleLoader = this.loader;
		AssetBundle assetBundle = (assetBundleLoader != null) ? assetBundleLoader.Asset : null;
		bool prefixed = texture ? genderBased : (naming == ContentAssetPicker.Naming.GenderPrefixed || naming == ContentAssetPicker.Naming.Gloves || (naming == ContentAssetPicker.Naming.OptionalGender && genderBased));
		string suffix = (!texture && naming == ContentAssetPicker.Naming.Gloves) ? "_l" : "";
		List<string> @object = texture ? this.textures : this.prefabs;
		string loadName = prefixed ? (from p in new string[]
		{
			"m_",
			"f_"
		}
		select p + baseName + suffix).FirstOrDefault(new Func<string, bool>(@object.Contains)) : (baseName + suffix);
		if (assetBundle == null || loadName == null)
		{
			done(baseName);
			return;
		}
		AssetBundleRequest request = assetBundle.LoadAssetAsync(loadName, texture ? typeof(Texture2D) : typeof(GameObject));
		request.completed += delegate(AsyncOperation _)
		{
			if (!texture && this.CheckEntityPrefabs)
			{
				GameObject gameObject = request.asset as GameObject;
				if (gameObject == null || gameObject.GetComponent<EntityAssetData>() == null || gameObject.GetComponentInChildren<Animator>(true) == null)
				{
					Action<string> onRejected = this.OnRejected;
					if (onRejected == null)
					{
						return;
					}
					onRejected("'" + ((gameObject != null) ? gameObject.name : baseName) + "' isn't an NPC prefab (needs EntityAssetData on the root and an Animator). Not applied.");
					return;
				}
			}
			string text = (request.asset != null) ? request.asset.name : null;
			if (text == null || text.Length < loadName.Length)
			{
				done(baseName);
				return;
			}
			int num = prefixed ? 2 : 0;
			done(text.Substring(num, text.Length - num - suffix.Length));
		};
	}

	// Token: 0x0600250F RID: 9487 RVA: 0x000D94FC File Offset: 0x000D76FC
	public void DrawBundleField(Action<Action> defer, Action<ComBundleSummary> onPicked)
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label(IMGUIColorPicker.Tip("Bundle", (this.BundleID > 0) ? ("Asset bundle ID " + this.BundleID.ToString()) : "Asset bundle"), new GUILayoutOption[]
		{
			GUILayout.Width(70f)
		});
		GUILayout.Label((this.Bundle == null || string.IsNullOrEmpty(this.Bundle.FileName)) ? "(none)" : (this.Bundle.FileName + ((this.BundleID > 0) ? ("  (" + this.BundleID.ToString() + ")") : "")), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		this.search = GUILayout.TextField(this.search, 60, Array.Empty<GUILayoutOption>());
		GUI.enabled = !this.searching;
		if (GUILayout.Button(IMGUIColorPicker.Tip("Find bundle", "Search bundles by ID or part of the file name"), new GUILayoutOption[]
		{
			GUILayout.Width(90f)
		}))
		{
			string text = this.search.Trim();
			defer(delegate
			{
				this.SendSearch(text, false);
			});
		}
		GUI.enabled = true;
		GUILayout.EndHorizontal();
		if (this.showResults)
		{
			foreach (ComBundleSummary comBundleSummary in this.results)
			{
				if (GUILayout.Button(IMGUIColorPicker.Tip(comBundleSummary.Bundle.FileName + "  (" + comBundleSummary.ID.ToString() + ")", "Use this bundle"), GUI.skin.button, Array.Empty<GUILayoutOption>()))
				{
					ComBundleSummary picked = comBundleSummary;
					defer(delegate
					{
						this.showResults = false;
						this.results.Clear();
						this.openList = null;
						this.Bundle = picked.Bundle;
						this.BundleID = picked.ID;
						this.ReleaseBundle();
						onPicked(picked);
					});
				}
			}
			if (GUILayout.Button("Close results", Array.Empty<GUILayoutOption>()))
			{
				defer(delegate
				{
					this.showResults = false;
					this.results.Clear();
				});
			}
		}
		if (this.loading)
		{
			GUILayout.Label("Loading bundle contents...", Array.Empty<GUILayoutOption>());
			return;
		}
		if (this.loadError != null)
		{
			GUILayout.Label(this.loadError, Array.Empty<GUILayoutOption>());
		}
	}

	// Token: 0x06002510 RID: 9488 RVA: 0x000D9788 File Offset: 0x000D7988
	public void DrawNameField(string label, string tooltip, string current, List<string> options, string blankLabel, ContentAssetPicker.Naming naming, bool genderBased, bool texture, Action<Action> defer, Action<string> onPicked)
	{
		bool open = this.openList == label;
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label(IMGUIColorPicker.Tip(label, tooltip), new GUILayoutOption[]
		{
			GUILayout.Width(70f)
		});
		GUILayout.Label(string.IsNullOrEmpty(current) ? (blankLabel ?? "(blank)") : current, Array.Empty<GUILayoutOption>());
		GUI.enabled = (this.loader != null && !this.loading && this.loadError == null);
		if (GUILayout.Button(IMGUIColorPicker.Tip(open ? "Close" : "Change", open ? "Hide the list" : "Pick from this bundle's contents"), new GUILayoutOption[]
		{
			GUILayout.Width(64f)
		}))
		{
			defer(delegate
			{
				this.openList = (open ? null : label);
				this.listFilter = "";
				this.listScroll = Vector2.zero;
			});
		}
		GUI.enabled = true;
		GUILayout.EndHorizontal();
		if (!open)
		{
			return;
		}
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Filter", new GUILayoutOption[]
		{
			GUILayout.Width(70f)
		});
		this.listFilter = GUILayout.TextField(this.listFilter, 60, Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		string filter = this.listFilter.Trim().ToLowerInvariant();
		List<string> list = (from o in options
		where filter.Length == 0 || o.Contains(filter)
		select o).Take(300).ToList<string>();
		this.listScroll = GUILayout.BeginScrollView(this.listScroll, new GUILayoutOption[]
		{
			GUILayout.Height(150f)
		});
		if (blankLabel != null && GUILayout.Button(blankLabel, GUI.skin.button, Array.Empty<GUILayoutOption>()))
		{
			defer(delegate
			{
				this.openList = null;
				onPicked("");
			});
		}
		foreach (string text in list)
		{
			if (GUILayout.Button(string.Equals(text, current, StringComparison.OrdinalIgnoreCase) ? ("> " + text) : text, GUI.skin.button, Array.Empty<GUILayoutOption>()))
			{
				string picked = text;
				defer(delegate
				{
					this.openList = null;
					this.ResolveCase(picked, naming, genderBased, texture, onPicked);
				});
			}
		}
		if (list.Count == 0)
		{
			GUILayout.Label((options.Count == 0) ? "Nothing of this kind in the bundle." : "No matches.", Array.Empty<GUILayoutOption>());
		}
		GUILayout.EndScrollView();
	}

	// Token: 0x04002306 RID: 8966
	private const float SearchTimeout = 10f;

	// Token: 0x04002307 RID: 8967
	private const int MaxListed = 300;

	// Token: 0x04002308 RID: 8968
	private static readonly string[] PrefabExtensions = new string[]
	{
		".prefab",
		".fbx"
	};

	// Token: 0x04002309 RID: 8969
	private static readonly string[] TextureExtensions = new string[]
	{
		".png",
		".tga",
		".psd",
		".jpg",
		".jpeg",
		".tif",
		".tiff",
		".bmp",
		".exr",
		".gif"
	};

	// Token: 0x0400230A RID: 8970
	private static ContentAssetPicker waiting;

	// Token: 0x0400230D RID: 8973
	public string Status = "";

	// Token: 0x0400230E RID: 8974
	private string search = "";

	// Token: 0x0400230F RID: 8975
	private readonly List<ComBundleSummary> results = new List<ComBundleSummary>();

	// Token: 0x04002310 RID: 8976
	private bool searching;

	// Token: 0x04002311 RID: 8977
	private bool silentLookup;

	// Token: 0x04002312 RID: 8978
	private float searchSentTime;

	// Token: 0x04002313 RID: 8979
	private bool showResults;

	// Token: 0x04002314 RID: 8980
	private AssetBundleLoader loader;

	// Token: 0x04002315 RID: 8981
	private string loadedFor;

	// Token: 0x04002316 RID: 8982
	private bool loading;

	// Token: 0x04002317 RID: 8983
	private string loadError;

	// Token: 0x04002318 RID: 8984
	private readonly List<string> prefabs = new List<string>();

	// Token: 0x04002319 RID: 8985
	private readonly List<string> textures = new List<string>();

	// Token: 0x0400231A RID: 8986
	public bool CheckEntityPrefabs;

	// Token: 0x0400231B RID: 8987
	public Action<string> OnRejected;

	// Token: 0x0400231C RID: 8988
	private string openList;

	// Token: 0x0400231D RID: 8989
	private string listFilter = "";

	// Token: 0x0400231E RID: 8990
	private Vector2 listScroll;

	// Token: 0x02000BC2 RID: 3010
	public enum Naming
	{
		// Token: 0x040048AE RID: 18606
		Plain,
		// Token: 0x040048AF RID: 18607
		GenderPrefixed,
		// Token: 0x040048B0 RID: 18608
		Gloves,
		// Token: 0x040048B1 RID: 18609
		OptionalGender
	}
}
