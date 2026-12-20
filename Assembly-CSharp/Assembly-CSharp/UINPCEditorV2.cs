using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x020006AF RID: 1711
public class UINPCEditorV2 : MonoBehaviour
{
	// Token: 0x170004E1 RID: 1249
	// (get) Token: 0x0600310A RID: 12554 RVA: 0x00155EF5 File Offset: 0x001540F5
	// (set) Token: 0x0600310B RID: 12555 RVA: 0x00155EFC File Offset: 0x001540FC
	public static UINPCEditorV2 Instance { get; private set; }

	// Token: 0x0600310C RID: 12556 RVA: 0x00155F04 File Offset: 0x00154104
	public static void Toggle()
	{
		if (UINPCEditorV2.Instance == null)
		{
			GameObject gameObject = new GameObject("UINPCEditorV2");
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			UINPCEditorV2.Instance = gameObject.AddComponent<UINPCEditorV2>();
			return;
		}
		UINPCEditorV2.Instance.CloseEditor();
	}

	// Token: 0x0600310D RID: 12557 RVA: 0x00155F38 File Offset: 0x00154138
	private void CloseEditor()
	{
		this.DisableGizmo();
		this.TearDownPreview();
		UINPCEditorV2.Instance = null;
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x0600310E RID: 12558 RVA: 0x00155F58 File Offset: 0x00154158
	private void OnDestroy()
	{
		UICamera.externalUIBlock = false;
		UICamera.externalInputFocus = false;
		if (this.panelBg != null)
		{
			UnityEngine.Object.Destroy(this.panelBg);
			this.panelBg = null;
		}
		if (UINPCEditorV2.Instance == this)
		{
			UINPCEditorV2.Instance = null;
		}
	}

	// Token: 0x0600310F RID: 12559 RVA: 0x00155FA4 File Offset: 0x001541A4
	private void Update()
	{
		if (this.requestClose)
		{
			this.CloseEditor();
			return;
		}
		if (this.previewCam != null && this.previewFramed && this.tab == UINPCEditorV2.Tab.Details && this.previewGen != null && this.previewGen.GO != null)
		{
			this.previewCam.Render();
		}
	}

	// Token: 0x06003110 RID: 12560 RVA: 0x0015600A File Offset: 0x0015420A
	private void Seed(string key, Action seed)
	{
		if (this.seedKey != key)
		{
			this.form.Clear();
			this.drop.Clear();
			this.openCombo = null;
			seed();
			this.seedKey = key;
		}
	}

	// Token: 0x170004E2 RID: 1250
	// (get) Token: 0x06003111 RID: 12561 RVA: 0x00156044 File Offset: 0x00154244
	private List<ComSpawnMeta> SpawnMetas
	{
		get
		{
			if (!(Game.Instance != null) || Game.Instance.AreaData == null || Game.Instance.AreaData.spawnMetas == null)
			{
				return null;
			}
			return Game.Instance.AreaData.spawnMetas;
		}
	}

	// Token: 0x170004E3 RID: 1251
	// (get) Token: 0x06003112 RID: 12562 RVA: 0x00156081 File Offset: 0x00154281
	private ComSpawnMeta SelectedMeta
	{
		get
		{
			List<ComSpawnMeta> spawnMetas = this.SpawnMetas;
			if (spawnMetas == null)
			{
				return null;
			}
			return spawnMetas.FirstOrDefault((ComSpawnMeta s) => s.SpawnID == this.selectedSpawnID);
		}
	}

	// Token: 0x170004E4 RID: 1252
	// (get) Token: 0x06003113 RID: 12563 RVA: 0x001560A0 File Offset: 0x001542A0
	private ComNPCMeta SelectedNpc
	{
		get
		{
			ComSpawnMeta selectedMeta = this.SelectedMeta;
			if (selectedMeta == null)
			{
				return null;
			}
			List<ComNPCMeta> spawns = selectedMeta.Spawns;
			if (spawns == null)
			{
				return null;
			}
			return spawns.FirstOrDefault((ComNPCMeta n) => n.SpawnListNpcID == this.selectedSpawnListNpcID);
		}
	}

	// Token: 0x06003114 RID: 12564 RVA: 0x001560CC File Offset: 0x001542CC
	private void EnsureStyles()
	{
		GUI.skin.settings.cursorColor = Color.white;
		if (this.headerStyle != null)
		{
			return;
		}
		this.headerStyle = new GUIStyle(GUI.skin.button)
		{
			alignment = TextAnchor.MiddleLeft,
			fontStyle = FontStyle.Bold
		};
		this.rowStyle = new GUIStyle(GUI.skin.button)
		{
			alignment = TextAnchor.MiddleLeft
		};
		this.rowSelStyle = new GUIStyle(GUI.skin.button)
		{
			alignment = TextAnchor.MiddleLeft,
			fontStyle = FontStyle.Bold
		};
		this.rowSelStyle.normal.textColor = Color.yellow;
		this.panelBg = new Texture2D(1, 1, TextureFormat.RGBA32, false)
		{
			hideFlags = HideFlags.HideAndDontSave
		};
		this.panelBg.SetPixel(0, 0, new Color(0.1f, 0.1f, 0.12f, 0.95f));
		this.panelBg.Apply();
		this.windowStyle = new GUIStyle(GUI.skin.window)
		{
			border = new RectOffset(0, 0, 0, 0)
		};
		this.windowStyle.normal.background = this.panelBg;
		this.windowStyle.onNormal.background = this.panelBg;
	}

	// Token: 0x06003115 RID: 12565 RVA: 0x00156208 File Offset: 0x00154408
	private void OnGUI()
	{
		this.EnsureStyles();
		float height = (float)Screen.height;
		this.leftRect = new Rect(0f, 0f, 396f, height);
		this.rightRect = new Rect((float)Screen.width - 320f, 0f, 320f, height);
		if (this.showContent)
		{
			GUI.Window(385760, this.leftRect, new GUI.WindowFunction(this.DrawContentWindow), "Spawn Editor v2", this.windowStyle);
		}
		GUI.Window(385761, this.rightRect, new GUI.WindowFunction(this.DrawListWindow), "Spawns", this.windowStyle);
		Vector2 mousePosition = Event.current.mousePosition;
		UICamera.externalUIBlock = ((this.showContent && this.leftRect.Contains(mousePosition)) || this.rightRect.Contains(mousePosition));
		UICamera.externalInputFocus = (GUIUtility.keyboardControl != 0);
	}

	// Token: 0x06003116 RID: 12566 RVA: 0x001562FC File Offset: 0x001544FC
	private void DrawContentWindow(int id)
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.FlexibleSpace();
		if (GUILayout.Button("Close", new GUILayoutOption[]
		{
			GUILayout.Width(70f)
		}))
		{
			this.showContent = false;
		}
		GUILayout.EndHorizontal();
		if (this.SpawnMetas == null)
		{
			GUILayout.Label("No area data loaded (join a cell first).", Array.Empty<GUILayoutOption>());
			return;
		}
		this.DrawContent();
	}

	// Token: 0x06003117 RID: 12567 RVA: 0x00156364 File Offset: 0x00154564
	private void DrawListWindow(int id)
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		if (!this.showContent && GUILayout.Button("Show Panel", new GUILayoutOption[]
		{
			GUILayout.Width(100f)
		}))
		{
			this.showContent = true;
		}
		GUILayout.FlexibleSpace();
		if (GUILayout.Button("X", new GUILayoutOption[]
		{
			GUILayout.Width(28f)
		}))
		{
			this.requestClose = true;
		}
		GUILayout.EndHorizontal();
		if (this.SpawnMetas == null)
		{
			GUILayout.Label("No area data.", Array.Empty<GUILayoutOption>());
			return;
		}
		this.DrawSpawnList();
	}

	// Token: 0x06003118 RID: 12568 RVA: 0x001563F8 File Offset: 0x001545F8
	private void DrawSpawnList()
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Search", new GUILayoutOption[]
		{
			GUILayout.Width(46f)
		});
		this.searchText = GUILayout.TextField(this.searchText ?? "", Array.Empty<GUILayoutOption>());
		if (GUILayout.Button("X", new GUILayoutOption[]
		{
			GUILayout.Width(24f)
		}))
		{
			this.searchText = "";
		}
		GUILayout.EndHorizontal();
		if (GUILayout.Button("+ Add Spawn", Array.Empty<GUILayoutOption>()))
		{
			AEC.getInstance().sendRequest(new RequestAddSpawn());
		}
		List<ComSpawnMeta> list = this.SpawnMetas;
		if (!string.IsNullOrEmpty(this.searchText))
		{
			list = (from m in list
			where UINPCEditorV2.MetaMatches(m, this.searchText)
			select m).ToList<ComSpawnMeta>();
		}
		list = (from m in list
		orderby m.SpawnID
		select m).ToList<ComSpawnMeta>();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("(" + list.Count.ToString() + " spawns)", Array.Empty<GUILayoutOption>());
		GUILayout.FlexibleSpace();
		bool flag = list.Any((ComSpawnMeta m) => !this.collapsedSpawns.Contains(m.SpawnID));
		if (GUILayout.Button(flag ? "Collapse All" : "Expand All", new GUILayoutOption[]
		{
			GUILayout.Width(110f)
		}))
		{
			if (flag)
			{
				using (List<ComSpawnMeta>.Enumerator enumerator = list.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						ComSpawnMeta comSpawnMeta = enumerator.Current;
						this.collapsedSpawns.Add(comSpawnMeta.SpawnID);
					}
					goto IL_1AA;
				}
			}
			this.collapsedSpawns.Clear();
		}
		IL_1AA:
		GUILayout.EndHorizontal();
		this.listScroll = GUILayout.BeginScrollView(this.listScroll, Array.Empty<GUILayoutOption>());
		foreach (ComSpawnMeta comSpawnMeta2 in list)
		{
			bool flag2 = !this.collapsedSpawns.Contains(comSpawnMeta2.SpawnID);
			string text = comSpawnMeta2.IsDB ? "DB" : "Map";
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			if (GUILayout.Button(flag2 ? "-" : "+", new GUILayoutOption[]
			{
				GUILayout.Width(24f)
			}))
			{
				if (flag2)
				{
					this.collapsedSpawns.Add(comSpawnMeta2.SpawnID);
				}
				else
				{
					this.collapsedSpawns.Remove(comSpawnMeta2.SpawnID);
				}
			}
			if (GUILayout.Button(string.Concat(new string[]
			{
				"Spawn #",
				comSpawnMeta2.SpawnID.ToString(),
				"  (",
				text,
				")"
			}), this.headerStyle, Array.Empty<GUILayoutOption>()))
			{
				if (this.collapsedSpawns.Contains(comSpawnMeta2.SpawnID))
				{
					this.collapsedSpawns.Remove(comSpawnMeta2.SpawnID);
				}
				else
				{
					this.collapsedSpawns.Add(comSpawnMeta2.SpawnID);
				}
			}
			GUILayout.EndHorizontal();
			if (flag2 && comSpawnMeta2.Spawns != null)
			{
				foreach (ComNPCMeta comNPCMeta in comSpawnMeta2.Spawns)
				{
					bool flag3 = comSpawnMeta2.SpawnID == this.selectedSpawnID && comNPCMeta.SpawnListNpcID == this.selectedSpawnListNpcID;
					string str = string.IsNullOrEmpty(comNPCMeta.NameOverride) ? "(no name)" : comNPCMeta.NameOverride;
					GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
					GUILayout.Space(20f);
					if (GUILayout.Button(comNPCMeta.NPCID.ToString() + " - " + str, flag3 ? this.rowSelStyle : this.rowStyle, Array.Empty<GUILayoutOption>()))
					{
						this.SelectNpc(comSpawnMeta2, comNPCMeta);
					}
					GUILayout.EndHorizontal();
				}
			}
		}
		GUILayout.EndScrollView();
	}

	// Token: 0x06003119 RID: 12569 RVA: 0x0015684C File Offset: 0x00154A4C
	private static bool MetaMatches(ComSpawnMeta m, string text)
	{
		text = text.ToLower();
		if (text == "db" && m.IsDB)
		{
			return true;
		}
		if (m.Spawns == null)
		{
			return false;
		}
		foreach (ComNPCMeta comNPCMeta in m.Spawns)
		{
			if ((comNPCMeta.NameOverride ?? "").ToLower().Contains(text) || m.SpawnID.ToString().Contains(text) || comNPCMeta.NPCID.ToString().Contains(text))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600311A RID: 12570 RVA: 0x0015690C File Offset: 0x00154B0C
	private void SelectNpc(ComSpawnMeta m, ComNPCMeta n)
	{
		this.DisableGizmo();
		this.selectedSpawnID = m.SpawnID;
		this.selectedSpawnListNpcID = n.SpawnListNpcID;
		this.showContent = true;
		this.seedKey = null;
		this.openCombo = null;
		if (!m.IsDB && this.tab != UINPCEditorV2.Tab.AddNPC)
		{
			this.tab = UINPCEditorV2.Tab.Details;
		}
		this.reqView = UINPCEditorV2.ReqView.List;
		this.reqSelIndex = -1;
		this.evView = UINPCEditorV2.EvView.List;
		this.evSelIndex = -1;
		this.actSelIndex = -1;
		this.selectedPathID = int.MaxValue;
	}

	// Token: 0x0600311B RID: 12571 RVA: 0x00156994 File Offset: 0x00154B94
	public void OnNpcClickedInScene(NPC npc)
	{
		if (npc == null)
		{
			return;
		}
		List<ComSpawnMeta> spawnMetas = this.SpawnMetas;
		if (spawnMetas == null)
		{
			return;
		}
		ComSpawnMeta comSpawnMeta = spawnMetas.FirstOrDefault((ComSpawnMeta s) => s.SpawnID == npc.SpawnID);
		if (comSpawnMeta == null || comSpawnMeta.Spawns == null)
		{
			return;
		}
		ComNPCMeta comNPCMeta = comSpawnMeta.Spawns.FirstOrDefault((ComNPCMeta x) => x.NPCID == npc.NPCID);
		if (comNPCMeta == null)
		{
			return;
		}
		this.SelectNpc(comSpawnMeta, comNPCMeta);
	}

	// Token: 0x0600311C RID: 12572 RVA: 0x00156A08 File Offset: 0x00154C08
	private void DrawContent()
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		this.TabButton("Details", UINPCEditorV2.Tab.Details);
		this.TabButton("Edit", UINPCEditorV2.Tab.Edit);
		this.TabButton("Paths", UINPCEditorV2.Tab.Paths);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		this.TabButton("Add NPC", UINPCEditorV2.Tab.AddNPC);
		this.TabButton("Requirements", UINPCEditorV2.Tab.Requirements);
		this.TabButton("Events", UINPCEditorV2.Tab.Events);
		GUILayout.EndHorizontal();
		if (this.tab == UINPCEditorV2.Tab.AddNPC)
		{
			this.contentScroll = GUILayout.BeginScrollView(this.contentScroll, Array.Empty<GUILayoutOption>());
			this.DrawAddNPC();
			GUILayout.EndScrollView();
			return;
		}
		ComSpawnMeta selectedMeta = this.SelectedMeta;
		ComNPCMeta selectedNpc = this.SelectedNpc;
		if (selectedMeta == null || selectedNpc == null)
		{
			GUILayout.Label("Select an NPC from the list.", Array.Empty<GUILayoutOption>());
			return;
		}
		if ((this.tab == UINPCEditorV2.Tab.Edit || this.tab == UINPCEditorV2.Tab.Paths || this.tab == UINPCEditorV2.Tab.Requirements || this.tab == UINPCEditorV2.Tab.Events) && !selectedMeta.IsDB)
		{
			GUILayout.Label("This spawner is map-based. Convert it to DB (Details tab) to edit this.", Array.Empty<GUILayoutOption>());
			return;
		}
		this.contentScroll = GUILayout.BeginScrollView(this.contentScroll, Array.Empty<GUILayoutOption>());
		switch (this.tab)
		{
		case UINPCEditorV2.Tab.Details:
			this.DrawDetails(selectedMeta, selectedNpc);
			break;
		case UINPCEditorV2.Tab.Edit:
			this.DrawEdit(selectedMeta, selectedNpc);
			break;
		case UINPCEditorV2.Tab.Paths:
			this.DrawPaths(selectedMeta);
			break;
		case UINPCEditorV2.Tab.Requirements:
			this.DrawRequirements(selectedMeta);
			break;
		case UINPCEditorV2.Tab.Events:
			this.DrawEvents(selectedMeta);
			break;
		}
		GUILayout.EndScrollView();
	}

	// Token: 0x0600311D RID: 12573 RVA: 0x00156B78 File Offset: 0x00154D78
	private void TabButton(string label, UINPCEditorV2.Tab t)
	{
		bool flag = this.tab == t;
		if (GUILayout.Toggle(flag, label, GUI.skin.button, new GUILayoutOption[]
		{
			GUILayout.ExpandWidth(true)
		}) != flag)
		{
			this.DisableGizmo();
			this.tab = t;
			this.seedKey = null;
			this.openCombo = null;
			if (t == UINPCEditorV2.Tab.AddNPC)
			{
				this.addSpawnID = this.LatestSpawnId().ToString();
			}
		}
	}

	// Token: 0x0600311E RID: 12574 RVA: 0x00156BE8 File Offset: 0x00154DE8
	private int LatestSpawnId()
	{
		List<ComSpawnMeta> spawnMetas = this.SpawnMetas;
		if (spawnMetas == null || spawnMetas.Count <= 0)
		{
			return -1;
		}
		return spawnMetas.Max((ComSpawnMeta x) => x.SpawnID);
	}

	// Token: 0x0600311F RID: 12575 RVA: 0x00156C30 File Offset: 0x00154E30
	private void FText(string label, string field)
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label(label, new GUILayoutOption[]
		{
			GUILayout.Width(140f)
		});
		GUI.skin.settings.cursorColor = Color.white;
		string text;
		this.form[field] = GUILayout.TextField(this.form.TryGetValue(field, out text) ? text : "", new GUILayoutOption[]
		{
			GUILayout.Width(200f)
		});
		GUILayout.EndHorizontal();
	}

	// Token: 0x06003120 RID: 12576 RVA: 0x00156CB8 File Offset: 0x00154EB8
	private void FBool(string label, string field)
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label(label, new GUILayoutOption[]
		{
			GUILayout.Width(140f)
		});
		string a;
		bool flag = this.form.TryGetValue(field, out a) && a == "1";
		bool flag2 = GUILayout.Toggle(flag, flag ? " On" : " Off", Array.Empty<GUILayoutOption>());
		this.form[field] = (flag2 ? "1" : "0");
		GUILayout.EndHorizontal();
	}

	// Token: 0x06003121 RID: 12577 RVA: 0x00156D40 File Offset: 0x00154F40
	private void FDrop(string label, string field, List<string> options)
	{
		int num;
		int cur = this.drop.TryGetValue(field, out num) ? num : 0;
		this.drop[field] = this.ComboRow(label, "f:" + field, cur, options);
	}

	// Token: 0x06003122 RID: 12578 RVA: 0x00156D84 File Offset: 0x00154F84
	private int ComboRow(string label, string id, int cur, List<string> options)
	{
		if (options == null || options.Count == 0)
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label(label, new GUILayoutOption[]
			{
				GUILayout.Width(140f)
			});
			GUILayout.Label("-", GUI.skin.box, new GUILayoutOption[]
			{
				GUILayout.Width(200f)
			});
			GUILayout.EndHorizontal();
			return 0;
		}
		cur = Mathf.Clamp(cur, 0, options.Count - 1);
		bool flag = this.openCombo == id;
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label(label, new GUILayoutOption[]
		{
			GUILayout.Width(140f)
		});
		if (GUILayout.Button(options[cur] + "    ▾", new GUILayoutOption[]
		{
			GUILayout.Width(200f)
		}))
		{
			this.openCombo = (flag ? null : id);
		}
		GUILayout.EndHorizontal();
		if (flag)
		{
			for (int i = 0; i < options.Count; i++)
			{
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				GUILayout.Space(144f);
				if (GUILayout.Button(((i == cur) ? "• " : "   ") + options[i], (i == cur) ? this.rowSelStyle : this.rowStyle, new GUILayoutOption[]
				{
					GUILayout.Width(200f)
				}))
				{
					cur = i;
					this.openCombo = null;
				}
				GUILayout.EndHorizontal();
			}
		}
		return cur;
	}

	// Token: 0x06003123 RID: 12579 RVA: 0x00156EF4 File Offset: 0x001550F4
	private string InlineTypeList(List<string> types, ref Vector2 scroll, float height)
	{
		string result = null;
		scroll = GUILayout.BeginScrollView(scroll, new GUILayoutOption[]
		{
			GUILayout.Height(height)
		});
		foreach (string text in types)
		{
			if (GUILayout.Button(text, this.rowStyle, Array.Empty<GUILayoutOption>()))
			{
				result = text;
			}
		}
		GUILayout.EndScrollView();
		return result;
	}

	// Token: 0x06003124 RID: 12580 RVA: 0x00156F78 File Offset: 0x00155178
	private static int ToInt(string s, int def)
	{
		int result;
		if (!int.TryParse(s, out result))
		{
			return def;
		}
		return result;
	}

	// Token: 0x06003125 RID: 12581 RVA: 0x00156F94 File Offset: 0x00155194
	private static float ToFloat(string s, float def)
	{
		float result;
		if (!float.TryParse(s, out result))
		{
			return def;
		}
		return result;
	}

	// Token: 0x06003126 RID: 12582 RVA: 0x00156FB0 File Offset: 0x001551B0
	private string GetF(string field)
	{
		string result;
		if (!this.form.TryGetValue(field, out result))
		{
			return "";
		}
		return result;
	}

	// Token: 0x06003127 RID: 12583 RVA: 0x00156FD4 File Offset: 0x001551D4
	private void DrawDetails(ComSpawnMeta meta, ComNPCMeta npc)
	{
		GUILayout.Label("NPC: " + (string.IsNullOrEmpty(npc.NameOverride) ? "(no name)" : npc.NameOverride), this.headerStyle, Array.Empty<GUILayoutOption>());
		GUILayout.Label("Spawn ID #" + meta.SpawnID.ToString() + "    NPC ID " + npc.NPCID.ToString(), Array.Empty<GUILayoutOption>());
		GUILayout.Label("Source: " + (meta.IsDB ? "Database" : "Map"), Array.Empty<GUILayoutOption>());
		if (meta.Path != null && meta.Path.Count > 0)
		{
			ComVector3 value = meta.Path.First<KeyValuePair<int, ComVector3>>().Value;
			int num = (meta.RotationY != null && meta.RotationY.Count > 0) ? meta.RotationY.First<KeyValuePair<int, int>>().Value : 0;
			GUILayout.Label(string.Format("Position  X:{0}  Y:{1}  Z:{2}   RotY:{3}", new object[]
			{
				value.x,
				value.y,
				value.z,
				num
			}), Array.Empty<GUILayoutOption>());
		}
		GUILayout.Space(8f);
		this.RequestPreview(npc.NPCID);
		float num2 = 360f;
		Rect rect = GUILayoutUtility.GetRect(num2, num2, new GUILayoutOption[]
		{
			GUILayout.ExpandWidth(true),
			GUILayout.Height(num2)
		});
		GUILayout.Space(8f);
		if (GUILayout.Button("Teleport Me Here", new GUILayoutOption[]
		{
			GUILayout.Width(160f)
		}))
		{
			this.TeleToSpawner(meta);
		}
		GUILayout.Space(8f);
		if (!meta.IsDB)
		{
			if (GUILayout.Button("Convert to DB", new GUILayoutOption[]
			{
				GUILayout.Width(220f)
			}))
			{
				Confirmation.Show("Spawn Editor", "Convert SpawnID #" + meta.SpawnID.ToString() + " to DB?", delegate(bool b)
				{
					if (b)
					{
						this.HijackSpawn(meta);
					}
				}, false, true, false);
			}
		}
		else
		{
			string text = "Remove from DB";
			if (NPCSpawn.InactiveMap.ContainsKey(meta.SpawnID))
			{
				text = "Convert DB back to Map";
			}
			if (GUILayout.Button(text, new GUILayoutOption[]
			{
				GUILayout.Width(220f)
			}))
			{
				string message = NPCSpawn.InactiveMap.ContainsKey(meta.SpawnID) ? ("Convert SpawnID #" + meta.SpawnID.ToString() + " back to Map?") : ("Remove SpawnID #" + meta.SpawnID.ToString() + "?");
				Confirmation.Show("Spawn Editor", message, delegate(bool b)
				{
					if (b)
					{
						AEC.getInstance().sendRequest(new RequestDeleteSpawn(meta.SpawnID));
					}
				}, false, true, false);
			}
		}
		GUILayout.Space(8f);
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		if (GUILayout.Button("Open NPC in Admin", new GUILayoutOption[]
		{
			GUILayout.Width(165f)
		}))
		{
			AEC.getInstance().sendRequest(new RequestOpenInAdmin(npc.NPCID));
		}
		if (npc.ApopIDs != null && npc.ApopIDs.Count > 0 && GUILayout.Button("Open Apop in Admin", new GUILayoutOption[]
		{
			GUILayout.Width(165f)
		}))
		{
			AEC.getInstance().sendRequest(new RequestOpenApopAdmin(npc.ApopIDs));
		}
		GUILayout.EndHorizontal();
		GUILayout.Space(8f);
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		if (GUILayout.Button("Reload DB", new GUILayoutOption[]
		{
			GUILayout.Width(110f)
		}))
		{
			ChatCommands.ProcessCommand(new List<string>
			{
				"reloaddata"
			});
		}
		if (GUILayout.Button("Reload Map", new GUILayoutOption[]
		{
			GUILayout.Width(110f)
		}))
		{
			ChatCommands.ProcessCommand(new List<string>
			{
				"reloadmap"
			});
		}
		if (GUILayout.Button("Toggle Vis", new GUILayoutOption[]
		{
			GUILayout.Width(110f)
		}))
		{
			Game.Instance.DeveloperModeToggle();
		}
		GUILayout.EndHorizontal();
		if (Event.current.type == EventType.Repaint)
		{
			GUI.Box(rect, GUIContent.none);
			if (this.previewRT != null && this.previewFramed)
			{
				GUI.DrawTexture(rect, this.previewRT, ScaleMode.ScaleToFit, false);
				return;
			}
			GUI.Label(rect, "  loading model…");
		}
	}

	// Token: 0x06003128 RID: 12584 RVA: 0x0015747C File Offset: 0x0015567C
	private void EnsureRig()
	{
		if (this.rigGO != null)
		{
			return;
		}
		this.rigGO = new GameObject("UINPCEditorV2_PreviewRig");
		UnityEngine.Object.DontDestroyOnLoad(this.rigGO);
		this.rigGO.transform.position = new Vector3(0f, 5000f, 0f);
		this.rigAnchor = new GameObject("Anchor").transform;
		this.rigAnchor.SetParent(this.rigGO.transform, false);
		this.rigAnchor.localRotation = Quaternion.Euler(0f, 180f, 0f);
		this.previewRT = new RenderTexture(512, 512, 24, RenderTextureFormat.ARGB32);
		this.previewRT.antiAliasing = 2;
		this.previewRT.Create();
		GameObject gameObject = new GameObject("PreviewCam");
		gameObject.transform.SetParent(this.rigGO.transform, false);
		this.previewCam = gameObject.AddComponent<Camera>();
		this.previewCam.cullingMask = 2097152;
		this.previewCam.clearFlags = CameraClearFlags.Color;
		this.previewCam.backgroundColor = new Color(0.12f, 0.12f, 0.14f, 1f);
		this.previewCam.fieldOfView = 35f;
		this.previewCam.nearClipPlane = 0.05f;
		this.previewCam.farClipPlane = 200f;
		this.previewCam.targetTexture = this.previewRT;
		this.previewCam.allowHDR = false;
		this.previewCam.enabled = false;
		GameObject gameObject2 = new GameObject("PreviewLight");
		gameObject2.transform.SetParent(this.rigGO.transform, false);
		Light light = gameObject2.AddComponent<Light>();
		light.type = LightType.Directional;
		light.intensity = 1f;
		light.cullingMask = 2097152;
		gameObject2.transform.rotation = Quaternion.Euler(35f, 200f, 0f);
		this.previewGen = this.rigGO.AddComponent<NPCPreviewGenerator>();
		this.previewGen.GOPosition = this.rigAnchor;
		this.previewGen.TargetLayer = 21;
	}

	// Token: 0x06003129 RID: 12585 RVA: 0x001576AC File Offset: 0x001558AC
	private void RequestPreview(int npcID)
	{
		if (npcID == this.previewNpcID)
		{
			return;
		}
		this.previewNpcID = npcID;
		this.previewFramed = false;
		this.EnsureRig();
		if (this.previewCo != null)
		{
			base.StopCoroutine(this.previewCo);
		}
		this.previewCo = base.StartCoroutine(this.LoadPreview(npcID));
	}

	// Token: 0x0600312A RID: 12586 RVA: 0x001576FE File Offset: 0x001558FE
	private IEnumerator LoadPreview(int npcID)
	{
		using (UnityWebRequest www = UnityWebRequest.Get(Main.WebServiceURL + "/Utilities/GetAllNPCAssetData?idtosplit=" + npcID.ToString()))
		{
			yield return www.SendWebRequest();
			if (www.isHttpError || www.isNetworkError || www.error != null)
			{
				Debug.LogWarning("[SpawnEditorV2] NPC preview fetch failed: " + www.error);
				yield break;
			}
			EntityAsset entityAsset = null;
			try
			{
				Dictionary<int, EntityAsset> dictionary = JsonConvert.DeserializeObject<Dictionary<int, EntityAsset>>(www.downloadHandler.text);
				if (dictionary != null && dictionary.ContainsKey(npcID))
				{
					entityAsset = dictionary[npcID];
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[SpawnEditorV2] NPC preview parse failed: " + ex.Message);
				yield break;
			}
			if (entityAsset == null || this.previewNpcID != npcID)
			{
				yield break;
			}
			this.previewGen.ShowModel(entityAsset, null);
		}
		UnityWebRequest www = null;
		float timeout = 10f;
		while (timeout > 0f && !this.previewGen.Ready)
		{
			if (this.previewNpcID != npcID)
			{
				yield break;
			}
			timeout -= Time.deltaTime;
			yield return null;
		}
		if (!this.previewGen.Ready || this.previewGen.GO == null)
		{
			yield break;
		}
		yield return new WaitForEndOfFrame();
		if (this.previewNpcID != npcID || this.previewGen.GO == null)
		{
			yield break;
		}
		this.FrameModel(this.previewGen.GO);
		this.previewCam.Render();
		this.previewFramed = true;
		yield break;
		yield break;
	}

	// Token: 0x0600312B RID: 12587 RVA: 0x00157714 File Offset: 0x00155914
	private void FrameModel(GameObject model)
	{
		Renderer[] componentsInChildren = model.GetComponentsInChildren<Renderer>();
		if (componentsInChildren.Length == 0)
		{
			return;
		}
		Bounds bounds = componentsInChildren[0].bounds;
		for (int i = 1; i < componentsInChildren.Length; i++)
		{
			bounds.Encapsulate(componentsInChildren[i].bounds);
		}
		float num = Mathf.Max(new float[]
		{
			bounds.extents.x,
			bounds.extents.y,
			bounds.extents.z
		});
		if (num <= 0f)
		{
			num = 1f;
		}
		float num2 = this.previewCam.fieldOfView * 0.017453292f;
		float num3 = num / Mathf.Tan(num2 * 0.5f) * 1.6f;
		Vector3 a = new Vector3(0f, 0f, -1f);
		this.previewCam.transform.position = bounds.center + a * num3 + Vector3.up * (bounds.extents.y * 0.15f);
		this.previewCam.transform.LookAt(bounds.center);
		this.previewCam.nearClipPlane = Mathf.Max(0.01f, num3 - num * 2f);
		this.previewCam.farClipPlane = num3 + num * 4f;
	}

	// Token: 0x0600312C RID: 12588 RVA: 0x00157870 File Offset: 0x00155A70
	private void TearDownPreview()
	{
		if (this.previewCo != null)
		{
			base.StopCoroutine(this.previewCo);
			this.previewCo = null;
		}
		if (this.previewCam != null)
		{
			this.previewCam.targetTexture = null;
		}
		if (this.previewRT != null)
		{
			this.previewRT.Release();
			UnityEngine.Object.Destroy(this.previewRT);
			this.previewRT = null;
		}
		if (this.rigGO != null)
		{
			UnityEngine.Object.Destroy(this.rigGO);
			this.rigGO = null;
		}
		this.previewCam = null;
		this.rigAnchor = null;
		this.previewGen = null;
		this.previewNpcID = -1;
		this.previewFramed = false;
	}

	// Token: 0x0600312D RID: 12589 RVA: 0x00157920 File Offset: 0x00155B20
	private void TeleToSpawner(ComSpawnMeta meta)
	{
		if (meta.Path == null || meta.Path.Count == 0)
		{
			return;
		}
		ComVector3 value = meta.Path.First<KeyValuePair<int, ComVector3>>().Value;
		int value2 = meta.RotationY.First<KeyValuePair<int, int>>().Value;
		AEC.getInstance().sendRequest(new RequestTeleport(value.x, value.y, value.z, value2, GameTime.realtimeSinceServerStartup));
		Player me = Entities.Instance.me;
		me.position = new Vector3(value.x, value.y, value.z);
		me.rotation = Quaternion.Euler(0f, (float)value2, 0f);
		me.wrapper.transform.SetPositionAndRotation(me.position, me.rotation);
	}

	// Token: 0x0600312E RID: 12590 RVA: 0x001579F0 File Offset: 0x00155BF0
	private void HijackSpawn(ComSpawnMeta meta)
	{
		NPCSpawn spawn = NPCSpawn.GetSpawn(meta.SpawnID);
		AEC.getInstance().sendRequest(new RequestHijackSpawn(meta.SpawnID, spawn.TargetTransform.position.x, spawn.TargetTransform.position.y, spawn.TargetTransform.position.z, (int)spawn.TargetTransform.rotation.eulerAngles.y));
	}

	// Token: 0x0600312F RID: 12591 RVA: 0x00157A68 File Offset: 0x00155C68
	private void DrawEdit(ComSpawnMeta meta, ComNPCMeta npc)
	{
		this.Seed("edit:" + meta.SpawnID.ToString() + ":" + npc.SpawnListNpcID.ToString(), delegate
		{
			this.SeedEdit(meta, npc);
		});
		this.EnsureGizmo(meta);
		this.FText("Spawn ID", "Spawn ID");
		this.FText("NPC ID", "NPC ID");
		this.FText("Name", "Name");
		this.FText("Apop ID (csv)", "Apop ID");
		this.FText("Level", "Level");
		this.FText("Spawn Rate", "Spawn Rate");
		this.FText("Respawn Time", "Respawn Time");
		this.FText("Despawn Time", "Despawn Time");
		this.FText("Aggro Radius", "Aggro Radius");
		this.FText("Leash Radius", "Leash Radius");
		this.FText("Chain Radius", "Chain Radius");
		this.FText("Min Time", "Min Time");
		this.FText("Max Time", "Max Time");
		this.FText("TeamID", "TeamID");
		this.FText("Animations (csv)", "Animations");
		this.FText("Animation Overrides", "Animation Overrides");
		this.FBool("Allow Health Regeneration", "Allow Health Regeneration");
		this.FBool("Keep Combat Phase", "Keep Combat Phase");
		this.FBool("Preload Assets", "Preload Assets");
		this.FBool("AutoChain", "AutoChain");
		this.FBool("Use Rotation", "Use Rotation");
		this.FBool("Sequential Animations", "Sequential Animations");
		this.FBool("Auto Spawn", "Auto Spawn");
		this.FDrop("Speed", "Speed", UINPCEditorV2.SpeedOptions);
		this.FDrop("Move Override", "Move Override", UINPCEditorV2.MoveOptions);
		this.FDrop("Reaction Override", "Reaction Override", UINPCEditorV2.ReactionOptions);
		GUILayout.Space(6f);
		GUILayout.Label("Transform (drag the in-world gizmo, or edit):", Array.Empty<GUILayoutOption>());
		this.FText("Position X", "Position X");
		this.FText("Position Y", "Position Y");
		this.FText("Position Z", "Position Z");
		this.FText("Rotation Y", "Rotation Y");
		GUILayout.Space(8f);
		if (GUILayout.Button("Save NPC Properties", new GUILayoutOption[]
		{
			GUILayout.Width(220f)
		}))
		{
			this.SaveEdit(meta, npc);
		}
	}

	// Token: 0x06003130 RID: 12592 RVA: 0x00157D20 File Offset: 0x00155F20
	private void SeedEdit(ComSpawnMeta meta, ComNPCMeta npc)
	{
		this.form["Spawn ID"] = meta.SpawnID.ToString();
		this.form["NPC ID"] = npc.NPCID.ToString();
		this.form["Name"] = (npc.NameOverride ?? "");
		this.form["Apop ID"] = ((npc.ApopIDs != null) ? string.Join<int>(",", npc.ApopIDs) : "");
		this.form["Level"] = npc.Level.ToString();
		this.form["Spawn Rate"] = npc.Rate.ToString();
		this.form["Respawn Time"] = meta.RespawnTime.ToString();
		this.form["Despawn Time"] = meta.DespawnTime.ToString();
		this.form["Aggro Radius"] = meta.AggroRadius.ToString();
		this.form["Leash Radius"] = meta.LeashRadius.ToString();
		this.form["Chain Radius"] = meta.ChainRadius.ToString();
		this.form["Min Time"] = meta.MinTime.ToString();
		this.form["Max Time"] = meta.MaxTime.ToString();
		this.form["TeamID"] = npc.TeamID.ToString();
		this.form["Animations"] = (meta.Animations ?? "");
		string text = "";
		if (npc.AnimationOverrides != null && npc.AnimationOverrides.Count > 0)
		{
			foreach (KeyValuePair<string, string> keyValuePair in npc.AnimationOverrides)
			{
				text = string.Concat(new string[]
				{
					text,
					keyValuePair.Key,
					":",
					keyValuePair.Value,
					","
				});
			}
			text = text.Substring(0, text.Length - 1);
		}
		this.form["Animation Overrides"] = text;
		this.form["Allow Health Regeneration"] = (meta.AllowRegeneration ? "1" : "0");
		this.form["Keep Combat Phase"] = (meta.KeepPhase ? "1" : "0");
		this.form["Preload Assets"] = (meta.PreloadAssets ? "1" : "0");
		this.form["AutoChain"] = (meta.AutoChain ? "1" : "0");
		this.form["Use Rotation"] = (meta.UseRotation ? "1" : "0");
		this.form["Sequential Animations"] = (meta.SequentialAnimations ? "1" : "0");
		this.form["Auto Spawn"] = (meta.AutoSpawn ? "1" : "0");
		this.drop["Speed"] = meta.Speed;
		this.drop["Move Override"] = meta.MoveOverride;
		this.drop["Reaction Override"] = (npc.ReactionOverride ?? -1) + 1;
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		int num4 = 0;
		if (meta.Path != null && meta.Path.Count > 0)
		{
			ComVector3 value = meta.Path.First<KeyValuePair<int, ComVector3>>().Value;
			num = value.x;
			num2 = value.y;
			num3 = value.z;
		}
		if (meta.RotationY != null && meta.RotationY.Count > 0)
		{
			num4 = meta.RotationY.First<KeyValuePair<int, int>>().Value;
		}
		this.form["Position X"] = num.ToString();
		this.form["Position Y"] = num2.ToString();
		this.form["Position Z"] = num3.ToString();
		this.form["Rotation Y"] = num4.ToString();
	}

	// Token: 0x06003131 RID: 12593 RVA: 0x001581C4 File Offset: 0x001563C4
	private void SaveEdit(ComSpawnMeta meta, ComNPCMeta npc)
	{
		int num = UINPCEditorV2.ToInt(this.GetF("Spawn ID"), -1);
		int num2 = UINPCEditorV2.ToInt(this.GetF("NPC ID"), -1);
		if (num == -1 || num2 == -1)
		{
			MessageBox.Show("Error", "NpcID must be valid", "OK", delegate()
			{
			});
			return;
		}
		int num3;
		int num4;
		int num5;
		AEC.getInstance().sendRequest(new RequestEditNPC(npc.SpawnListNpcID, meta.SpawnID, npc.NPCID)
		{
			SpawnID = num,
			NpcID = num2,
			Name = this.GetF("Name"),
			Apops = UINPCEditorV2.ParseIntList(this.GetF("Apop ID")),
			Level = UINPCEditorV2.ToInt(this.GetF("Level"), 1),
			Rate = UINPCEditorV2.ToFloat(this.GetF("Spawn Rate"), 100f),
			Respawn = UINPCEditorV2.ToFloat(this.GetF("Respawn Time"), 15f),
			Despawn = UINPCEditorV2.ToFloat(this.GetF("Despawn Time"), 6f),
			Aggro = UINPCEditorV2.ToFloat(this.GetF("Aggro Radius"), 1f),
			Leash = UINPCEditorV2.ToFloat(this.GetF("Leash Radius"), 40f),
			Chain = UINPCEditorV2.ToFloat(this.GetF("Chain Radius"), 60f),
			Animations = this.GetF("Animations"),
			MinTime = UINPCEditorV2.ToFloat(this.GetF("Min Time"), 10f),
			MaxTime = UINPCEditorV2.ToFloat(this.GetF("Max Time"), 25f),
			TeamID = UINPCEditorV2.ToInt(this.GetF("TeamID"), -1),
			AnimationOverrides = UINPCEditorV2.ParseDict(this.GetF("Animation Overrides")),
			AllowRegen = (this.GetF("Allow Health Regeneration") == "1"),
			KeepPhase = (this.GetF("Keep Combat Phase") == "1"),
			PreloadAssets = (this.GetF("Preload Assets") == "1"),
			AutoChain = (this.GetF("AutoChain") == "1"),
			UseRotation = (this.GetF("Use Rotation") == "1"),
			SequentialAnimations = (this.GetF("Sequential Animations") == "1"),
			Speed = (this.drop.TryGetValue("Speed", out num3) ? num3 : 0),
			MoveOverride = (this.drop.TryGetValue("Move Override", out num4) ? num4 : 0),
			ReactionOverride = (this.drop.TryGetValue("Reaction Override", out num5) ? num5 : 0) - 1,
			AutoSpawn = (this.GetF("Auto Spawn") == "1")
		});
		meta.AutoSpawn = (this.GetF("Auto Spawn") == "1");
		if (meta.Path != null && meta.Path.Count > 0 && meta.RotationY != null && meta.RotationY.Count > 0)
		{
			AEC.getInstance().sendRequest(new RequestUpdatePosSpawn(meta.SpawnID, new Vector3(UINPCEditorV2.ToFloat(this.GetF("Position X"), 0f), UINPCEditorV2.ToFloat(this.GetF("Position Y"), 0f), UINPCEditorV2.ToFloat(this.GetF("Position Z"), 0f)), UINPCEditorV2.ToInt(this.GetF("Rotation Y"), 0), meta.Path.First<KeyValuePair<int, ComVector3>>().Key));
		}
	}

	// Token: 0x06003132 RID: 12594 RVA: 0x001585A4 File Offset: 0x001567A4
	private static List<int> ParseIntList(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return new List<int>();
		}
		return (from x in s.Split(',', StringSplitOptions.None)
		where !string.IsNullOrWhiteSpace(x)
		select UINPCEditorV2.ToInt(x.Trim(), 0)).ToList<int>();
	}

	// Token: 0x06003133 RID: 12595 RVA: 0x00158618 File Offset: 0x00156818
	private static Dictionary<string, string> ParseDict(string s)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (string.IsNullOrEmpty(s))
		{
			return dictionary;
		}
		foreach (string text in s.Split(',', StringSplitOptions.None))
		{
			if (text.Contains(":"))
			{
				string[] array2 = text.Split(':', StringSplitOptions.None);
				if (array2.Length >= 2 && !dictionary.ContainsKey(array2[0]))
				{
					dictionary.Add(array2[0], array2[1]);
				}
			}
		}
		return dictionary;
	}

	// Token: 0x06003134 RID: 12596 RVA: 0x0015868C File Offset: 0x0015688C
	private void EnsureGizmo(ComSpawnMeta meta)
	{
		if (this.gizmoSpawnID == meta.SpawnID && this.gizmoTarget != null)
		{
			return;
		}
		this.DisableGizmo();
		NPCSpawn spawn = NPCSpawn.GetSpawn(meta.SpawnID);
		if (spawn == null)
		{
			return;
		}
		this.gizmoSpawnID = meta.SpawnID;
		this.gizmoTarget = spawn.transform;
		Gizmo.Enable(this.gizmoTarget, delegate(Transform t)
		{
			Dictionary<string, string> dictionary = this.form;
			string key = "Position X";
			Vector3 position = t.position;
			dictionary[key] = position.x.ToString();
			Dictionary<string, string> dictionary2 = this.form;
			string key2 = "Position Y";
			position = t.position;
			dictionary2[key2] = position.y.ToString();
			Dictionary<string, string> dictionary3 = this.form;
			string key3 = "Position Z";
			position = t.position;
			dictionary3[key3] = position.z.ToString();
			this.form["Rotation Y"] = ((int)t.rotation.eulerAngles.y).ToString();
			if (meta.Path != null && meta.Path.Count > 0)
			{
				meta.Path[meta.Path.First<KeyValuePair<int, ComVector3>>().Key] = new ComVector3(t.position.x, t.position.y, t.position.z);
			}
			if (meta.RotationY != null && meta.RotationY.Count > 0)
			{
				meta.RotationY[meta.RotationY.First<KeyValuePair<int, int>>().Key] = (int)t.rotation.eulerAngles.y;
			}
		}, false, true, false);
	}

	// Token: 0x06003135 RID: 12597 RVA: 0x00158727 File Offset: 0x00156927
	private void DisableGizmo()
	{
		if (this.gizmoTarget != null)
		{
			Gizmo.Disable(this.gizmoTarget);
		}
		this.gizmoTarget = null;
		this.gizmoSpawnID = -1;
	}

	// Token: 0x06003136 RID: 12598 RVA: 0x00158750 File Offset: 0x00156950
	private void DrawPaths(ComSpawnMeta meta)
	{
		GUILayout.Label("Patrol paths for Spawn #" + meta.SpawnID.ToString(), this.headerStyle, Array.Empty<GUILayoutOption>());
		bool flag = false;
		foreach (KeyValuePair<int, ComVector3> keyValuePair in meta.Path)
		{
			if (!flag)
			{
				flag = true;
			}
			else
			{
				int key = keyValuePair.Key;
				ComVector3 value = keyValuePair.Value;
				int num2;
				int num = meta.RotationY.TryGetValue(key, out num2) ? num2 : 0;
				bool flag2 = key == this.selectedPathID;
				if (GUILayout.Button(string.Format("Path {0}   X:{1} Y:{2} Z:{3} RotY:{4}", new object[]
				{
					key,
					value.x,
					value.y,
					value.z,
					num
				}), flag2 ? this.rowSelStyle : this.rowStyle, Array.Empty<GUILayoutOption>()))
				{
					if (flag2)
					{
						this.selectedPathID = int.MaxValue;
					}
					else
					{
						this.selectedPathID = key;
						this.pathX = value.x.ToString();
						this.pathY = value.y.ToString();
						this.pathZ = value.z.ToString();
						this.pathRotY = num.ToString();
					}
				}
			}
		}
		GUILayout.Space(8f);
		GUILayout.Label((this.selectedPathID == int.MaxValue) ? "New path node" : ("Editing path " + this.selectedPathID.ToString()), this.headerStyle, Array.Empty<GUILayoutOption>());
		this.PathField("Position X", ref this.pathX);
		this.PathField("Position Y", ref this.pathY);
		this.PathField("Position Z", ref this.pathZ);
		this.PathField("Rotation Y", ref this.pathRotY);
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		if (GUILayout.Button("Use My Position", new GUILayoutOption[]
		{
			GUILayout.Width(125f)
		}))
		{
			this.pathX = Entities.Instance.me.position.x.ToString();
			this.pathY = Entities.Instance.me.position.y.ToString();
			this.pathZ = Entities.Instance.me.position.z.ToString();
			this.pathRotY = ((int)Entities.Instance.me.rotation.eulerAngles.y).ToString();
		}
		if (GUILayout.Button((this.selectedPathID == 2147483647) ? "Add Path" : "Update Path", new GUILayoutOption[]
		{
			GUILayout.Width(120f)
		}))
		{
			this.AddOrUpdatePath(meta);
		}
		if (this.selectedPathID != 2147483647 && GUILayout.Button("Delete Path", new GUILayoutOption[]
		{
			GUILayout.Width(110f)
		}))
		{
			AEC.getInstance().sendRequest(new RequestDeletePathNPC(meta.SpawnID, this.selectedPathID));
			this.selectedPathID = int.MaxValue;
		}
		GUILayout.EndHorizontal();
	}

	// Token: 0x06003137 RID: 12599 RVA: 0x00158AA8 File Offset: 0x00156CA8
	private void PathField(string label, ref string val)
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label(label, new GUILayoutOption[]
		{
			GUILayout.Width(140f)
		});
		val = GUILayout.TextField(val ?? "", new GUILayoutOption[]
		{
			GUILayout.Width(200f)
		});
		GUILayout.EndHorizontal();
	}

	// Token: 0x06003138 RID: 12600 RVA: 0x00158B04 File Offset: 0x00156D04
	private void AddOrUpdatePath(ComSpawnMeta meta)
	{
		KeyValuePair<int, ComVector3> keyValuePair = meta.Path.FirstOrDefault<KeyValuePair<int, ComVector3>>();
		float x = UINPCEditorV2.ToFloat(this.pathX, (keyValuePair.Value != null) ? keyValuePair.Value.x : 0f);
		float y = UINPCEditorV2.ToFloat(this.pathY, (keyValuePair.Value != null) ? keyValuePair.Value.y : 0f);
		float z = UINPCEditorV2.ToFloat(this.pathZ, (keyValuePair.Value != null) ? keyValuePair.Value.z : 0f);
		int rotationY = UINPCEditorV2.ToInt(this.pathRotY, (meta.RotationY != null && meta.RotationY.Count > 0) ? meta.RotationY.First<KeyValuePair<int, int>>().Value : 0);
		int pathID = (this.selectedPathID == int.MaxValue) ? -1 : this.selectedPathID;
		AEC.getInstance().sendRequest(new RequestUpdatePathNPC(meta.SpawnID, pathID, new ComVector3(x, y, z), rotationY));
	}

	// Token: 0x06003139 RID: 12601 RVA: 0x00158C08 File Offset: 0x00156E08
	private void DrawAddNPC()
	{
		GUILayout.Label("Add NPC to a spawner", this.headerStyle, Array.Empty<GUILayoutOption>());
		this.AddField("Spawn ID", ref this.addSpawnID);
		this.AddField("NPC ID (csv allowed)", ref this.addNpcID);
		this.AddField("Name", ref this.addName);
		this.AddField("Level", ref this.addLevel);
		this.addReactionIdx = this.ComboRow("Reaction", "addReaction", this.addReactionIdx, UINPCEditorV2.ReactionOptions);
		GUILayout.Space(8f);
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		if (GUILayout.Button("Create NPC", new GUILayoutOption[]
		{
			GUILayout.Width(150f)
		}))
		{
			this.CreateNPC();
		}
		if (GUILayout.Button("Open NPCs Admin", new GUILayoutOption[]
		{
			GUILayout.Width(170f)
		}))
		{
			AEC.getInstance().sendRequest(new RequestOpenNPCs());
		}
		GUILayout.EndHorizontal();
	}

	// Token: 0x0600313A RID: 12602 RVA: 0x00158CFC File Offset: 0x00156EFC
	private void AddField(string label, ref string val)
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label(label, new GUILayoutOption[]
		{
			GUILayout.Width(140f)
		});
		val = GUILayout.TextField(val ?? "", new GUILayoutOption[]
		{
			GUILayout.Width(200f)
		});
		GUILayout.EndHorizontal();
	}

	// Token: 0x0600313B RID: 12603 RVA: 0x00158D58 File Offset: 0x00156F58
	private void CreateNPC()
	{
		int spawnID = UINPCEditorV2.ToInt(this.addSpawnID, -1);
		int num = UINPCEditorV2.ToInt(this.addLevel, 1);
		if (num < 0)
		{
			num = 1;
		}
		string[] array = this.addNpcID.Split(',', StringSplitOptions.None);
		for (int i = 0; i < array.Length; i++)
		{
			int num2 = UINPCEditorV2.ToInt(array[i].Trim(), -1);
			if (num2 == -1)
			{
				MessageBox.Show("Error", "NpcID must be valid", "OK", delegate()
				{
				});
				return;
			}
			AEC.getInstance().sendRequest(new RequestAddNPC(spawnID, num2, num, this.addName, this.addReactionIdx - 1));
		}
	}

	// Token: 0x0600313C RID: 12604 RVA: 0x00158E0C File Offset: 0x0015700C
	private void DrawRequirements(ComSpawnMeta meta)
	{
		UINPCEditorV2.<>c__DisplayClass122_0 CS$<>8__locals1 = new UINPCEditorV2.<>c__DisplayClass122_0();
		CS$<>8__locals1.<>4__this = this;
		CS$<>8__locals1.reqs = UINPCEditorV2.ParseArr(meta.Requirements);
		if (this.reqView == UINPCEditorV2.ReqView.List)
		{
			GUILayout.Label((CS$<>8__locals1.reqs.Count > 0) ? (CS$<>8__locals1.reqs.Count.ToString() + " requirement(s)") : "No requirements", this.headerStyle, Array.Empty<GUILayoutOption>());
			for (int i = 0; i < CS$<>8__locals1.reqs.Count; i++)
			{
				string name = (string)CS$<>8__locals1.reqs[i]["$type"];
				if (GUILayout.Button((i + 1).ToString() + ". " + UINPCEditorV2.GetMaskedName(name), this.rowStyle, Array.Empty<GUILayoutOption>()))
				{
					this.reqSelIndex = i;
					this.reqView = UINPCEditorV2.ReqView.Edit;
					this.seedKey = null;
				}
			}
			GUILayout.Space(8f);
			if (GUILayout.Button("+ Add Requirement", new GUILayoutOption[]
			{
				GUILayout.Width(200f)
			}))
			{
				this.reqAddFriendly = UINPCEditorV2.RequirementFriendlyNames[0];
				this.reqView = UINPCEditorV2.ReqView.Add;
				this.seedKey = null;
			}
			return;
		}
		if (this.reqView != UINPCEditorV2.ReqView.Edit)
		{
			GUILayout.Label("Add requirement", this.headerStyle, Array.Empty<GUILayoutOption>());
			string text = this.InlineTypeList(UINPCEditorV2.RequirementFriendlyNames, ref this.reqTypeScroll, 120f);
			if (text != null)
			{
				this.reqAddFriendly = text;
				this.seedKey = null;
			}
			GUILayout.Label("Type: " + this.reqAddFriendly, Array.Empty<GUILayoutOption>());
			string realName = UINPCEditorV2.GetRealName(this.reqAddFriendly);
			CS$<>8__locals1.addProps = UINPCEditorV2.GetRequirementProps(realName);
			this.Seed("req:add:" + this.reqAddFriendly, delegate
			{
				CS$<>8__locals1.<>4__this.SeedReq(null, CS$<>8__locals1.addProps);
			});
			this.DrawReqFields(CS$<>8__locals1.addProps);
			GUILayout.Space(8f);
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			if (GUILayout.Button("Add", new GUILayoutOption[]
			{
				GUILayout.Width(120f)
			}))
			{
				this.AddRequirement(meta, CS$<>8__locals1.reqs, realName, CS$<>8__locals1.addProps);
			}
			if (GUILayout.Button("Back", new GUILayoutOption[]
			{
				GUILayout.Width(120f)
			}))
			{
				this.reqView = UINPCEditorV2.ReqView.List;
			}
			GUILayout.EndHorizontal();
			return;
		}
		if (this.reqSelIndex < 0 || this.reqSelIndex >= CS$<>8__locals1.reqs.Count)
		{
			this.reqView = UINPCEditorV2.ReqView.List;
			return;
		}
		string text2 = (string)CS$<>8__locals1.reqs[this.reqSelIndex]["$type"];
		GUILayout.Label("Edit: " + UINPCEditorV2.GetMaskedName(text2), this.headerStyle, Array.Empty<GUILayoutOption>());
		Dictionary<string, int> props = UINPCEditorV2.GetRequirementProps(text2);
		this.Seed(string.Concat(new string[]
		{
			"req:edit:",
			meta.SpawnID.ToString(),
			":",
			this.reqSelIndex.ToString(),
			":",
			text2
		}), delegate
		{
			CS$<>8__locals1.<>4__this.SeedReq((JObject)CS$<>8__locals1.reqs[CS$<>8__locals1.<>4__this.reqSelIndex], props);
		});
		this.DrawReqFields(props);
		GUILayout.Space(8f);
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		if (GUILayout.Button("Update", new GUILayoutOption[]
		{
			GUILayout.Width(120f)
		}))
		{
			this.UpdateRequirement(meta, CS$<>8__locals1.reqs, text2, props);
		}
		if (GUILayout.Button("Delete", new GUILayoutOption[]
		{
			GUILayout.Width(120f)
		}))
		{
			this.DeleteRequirement(meta, CS$<>8__locals1.reqs);
		}
		if (GUILayout.Button("Back", new GUILayoutOption[]
		{
			GUILayout.Width(120f)
		}))
		{
			this.reqView = UINPCEditorV2.ReqView.List;
		}
		GUILayout.EndHorizontal();
	}

	// Token: 0x0600313D RID: 12605 RVA: 0x00159208 File Offset: 0x00157408
	private void DrawReqFields(Dictionary<string, int> props)
	{
		foreach (KeyValuePair<string, int> keyValuePair in props)
		{
			if (keyValuePair.Key == "Comparison")
			{
				this.FDrop(keyValuePair.Key, keyValuePair.Key, UINPCEditorV2.ComparisonOptions);
			}
			else if (keyValuePair.Value == 1)
			{
				this.FBool(keyValuePair.Key, keyValuePair.Key);
			}
			else if (keyValuePair.Key == "MachineID")
			{
				this.FMachineRef(keyValuePair.Key, keyValuePair.Key);
			}
			else
			{
				this.FText(keyValuePair.Key, keyValuePair.Key);
			}
		}
	}

	// Token: 0x0600313E RID: 12606 RVA: 0x001592E0 File Offset: 0x001574E0
	private void FMachineRef(string label, string field)
	{
		if (this.hintOkStyle == null)
		{
			this.hintOkStyle = new GUIStyle(GUI.skin.label)
			{
				wordWrap = true,
				fontStyle = FontStyle.Italic
			};
			this.hintOkStyle.normal.textColor = new Color(0.62f, 0.85f, 0.62f);
			this.hintBadStyle = new GUIStyle(this.hintOkStyle);
			this.hintBadStyle.normal.textColor = new Color(1f, 0.45f, 0.45f);
		}
		this.FText(label, field);
		bool flag;
		string str = MachineRefField.Describe(this.GetF(field), out flag);
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Space(144f);
		GUILayout.Label("→ " + str, flag ? this.hintOkStyle : this.hintBadStyle, new GUILayoutOption[]
		{
			GUILayout.Width(200f)
		});
		GUILayout.EndHorizontal();
	}

	// Token: 0x0600313F RID: 12607 RVA: 0x001593D8 File Offset: 0x001575D8
	private void SeedReq(JObject data, Dictionary<string, int> props)
	{
		foreach (KeyValuePair<string, int> keyValuePair in props)
		{
			string key = keyValuePair.Key;
			if (key == "Comparison")
			{
				int value = 0;
				if (data != null && data[key] != null)
				{
					value = Mathf.Max(0, UINPCEditorV2.ComparisonOptions.IndexOf((string)data[key]));
				}
				this.drop[key] = value;
			}
			else if (keyValuePair.Value == 1)
			{
				bool flag = data != null && data[key] != null && (string)data[key] == "1";
				this.form[key] = (flag ? "1" : "0");
			}
			else if (key == "MachineID")
			{
				int uniqueId;
				this.form[key] = ((data != null && int.TryParse((string)data[key], out uniqueId)) ? MachineRefField.ToDisplay(uniqueId) : "0");
			}
			else
			{
				this.form[key] = ((data != null && data[key] != null) ? ((string)data[key]) : "");
			}
		}
	}

	// Token: 0x06003140 RID: 12608 RVA: 0x00159540 File Offset: 0x00157740
	private JObject BuildReqJObject(string type, Dictionary<string, int> props)
	{
		JObject jobject = new JObject(new JProperty("$type", type));
		foreach (KeyValuePair<string, int> keyValuePair in props)
		{
			string key = keyValuePair.Key;
			string content;
			if (key == "Comparison")
			{
				int num;
				content = UINPCEditorV2.ComparisonOptions[this.drop.TryGetValue(key, out num) ? num : 0];
			}
			else if (keyValuePair.Value == 1)
			{
				content = ((this.GetF(key) == "1") ? "1" : "0");
			}
			else if (key == "MachineID")
			{
				int num2;
				if (!MachineRefField.TryToUnique(this.GetF(key), out num2))
				{
					MachineRefField.ShowBlocked(this.GetF(key));
					return null;
				}
				content = num2.ToString();
			}
			else
			{
				content = this.GetF(key);
			}
			jobject.Add(new JProperty(key, content));
		}
		return jobject;
	}

	// Token: 0x06003141 RID: 12609 RVA: 0x00159658 File Offset: 0x00157858
	private void AddRequirement(ComSpawnMeta meta, JArray reqs, string realType, Dictionary<string, int> props)
	{
		JObject jobject = this.BuildReqJObject(realType, props);
		if (jobject == null)
		{
			return;
		}
		reqs.Add(jobject);
		AEC.getInstance().sendRequest(new RequestUpdateRequirements(meta.SpawnID, reqs.ToString()));
		this.reqView = UINPCEditorV2.ReqView.List;
	}

	// Token: 0x06003142 RID: 12610 RVA: 0x0015969C File Offset: 0x0015789C
	private void UpdateRequirement(ComSpawnMeta meta, JArray reqs, string type, Dictionary<string, int> props)
	{
		if (this.reqSelIndex < 0 || this.reqSelIndex >= reqs.Count)
		{
			return;
		}
		JObject jobject = this.BuildReqJObject(type, props);
		if (jobject == null)
		{
			return;
		}
		reqs[this.reqSelIndex] = jobject;
		AEC.getInstance().sendRequest(new RequestUpdateRequirements(meta.SpawnID, reqs.ToString()));
		this.reqView = UINPCEditorV2.ReqView.List;
	}

	// Token: 0x06003143 RID: 12611 RVA: 0x00159700 File Offset: 0x00157900
	private void DeleteRequirement(ComSpawnMeta meta, JArray reqs)
	{
		if (this.reqSelIndex < 0 || this.reqSelIndex >= reqs.Count)
		{
			return;
		}
		reqs.RemoveAt(this.reqSelIndex);
		AEC.getInstance().sendRequest(new RequestUpdateRequirements(meta.SpawnID, reqs.ToString()));
		this.reqView = UINPCEditorV2.ReqView.List;
		this.reqSelIndex = -1;
	}

	// Token: 0x06003144 RID: 12612 RVA: 0x0015975C File Offset: 0x0015795C
	private void DrawEvents(ComSpawnMeta meta)
	{
		JArray events = UINPCEditorV2.ParseArr(meta.Events);
		switch (this.evView)
		{
		case UINPCEditorV2.EvView.List:
			this.DrawEventsList(meta, events);
			return;
		case UINPCEditorV2.EvView.Detail:
			this.DrawEventDetail(meta, events);
			return;
		case UINPCEditorV2.EvView.ActionsList:
			this.DrawActionsList(meta, events);
			return;
		case UINPCEditorV2.EvView.ActionDetail:
			this.DrawActionDetail(meta, events);
			return;
		case UINPCEditorV2.EvView.AddEvent:
			this.DrawAddEvent(meta, events);
			return;
		case UINPCEditorV2.EvView.AddAction:
			this.DrawAddAction(meta, events);
			return;
		default:
			return;
		}
	}

	// Token: 0x06003145 RID: 12613 RVA: 0x001597D0 File Offset: 0x001579D0
	private void SendEvents(ComSpawnMeta meta, JArray events)
	{
		string events2 = events.ToString(Formatting.None, Array.Empty<JsonConverter>());
		meta.Events = events2;
		AEC.getInstance().sendRequest(new RequestUpdateNPCEvents(meta.SpawnID, events2));
	}

	// Token: 0x06003146 RID: 12614 RVA: 0x00159808 File Offset: 0x00157A08
	private void DrawEventsList(ComSpawnMeta meta, JArray events)
	{
		GUILayout.Label((events.Count > 0) ? (events.Count.ToString() + " event(s)") : "No events", this.headerStyle, Array.Empty<GUILayoutOption>());
		for (int i = 0; i < events.Count; i++)
		{
			int num = (events[i]["Type"] != null) ? ((int)events[i]["Type"]) : 0;
			string text = (num >= 0 && num < UINPCEditorV2.EventTypeOptions.Count) ? UINPCEditorV2.EventTypeOptions[num] : ("Type " + num.ToString());
			string text2 = (events[i]["ActionID"] != null) ? ((string)events[i]["ActionID"]) : "0";
			if (GUILayout.Button(string.Concat(new string[]
			{
				(i + 1).ToString(),
				". ",
				text,
				" (#",
				text2,
				")"
			}), this.rowStyle, Array.Empty<GUILayoutOption>()))
			{
				this.evSelIndex = i;
				this.evView = UINPCEditorV2.EvView.Detail;
				this.seedKey = null;
			}
		}
		GUILayout.Space(8f);
		if (GUILayout.Button("+ Add Event", new GUILayoutOption[]
		{
			GUILayout.Width(200f)
		}))
		{
			this.evView = UINPCEditorV2.EvView.AddEvent;
			this.seedKey = null;
		}
	}

	// Token: 0x06003147 RID: 12615 RVA: 0x0015998C File Offset: 0x00157B8C
	private void DrawEventDetail(ComSpawnMeta meta, JArray events)
	{
		if (this.evSelIndex < 0 || this.evSelIndex >= events.Count)
		{
			this.evView = UINPCEditorV2.EvView.List;
			return;
		}
		GUILayout.Label("Event #" + (this.evSelIndex + 1).ToString(), this.headerStyle, Array.Empty<GUILayoutOption>());
		this.Seed("ev:edit:" + meta.SpawnID.ToString() + ":" + this.evSelIndex.ToString(), delegate
		{
			this.SeedEvent((JObject)events[this.evSelIndex]);
		});
		this.DrawEventFields();
		GUILayout.Space(8f);
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		if (GUILayout.Button("Update Event", new GUILayoutOption[]
		{
			GUILayout.Width(120f)
		}))
		{
			this.UpdateEvent(meta, events);
		}
		if (GUILayout.Button("Delete Event", new GUILayoutOption[]
		{
			GUILayout.Width(120f)
		}))
		{
			this.DeleteEvent(meta, events);
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		if (GUILayout.Button("Edit Actions", new GUILayoutOption[]
		{
			GUILayout.Width(120f)
		}))
		{
			this.actSelIndex = int.MaxValue;
			this.evView = UINPCEditorV2.EvView.ActionsList;
		}
		if (GUILayout.Button("Back", new GUILayoutOption[]
		{
			GUILayout.Width(120f)
		}))
		{
			this.evView = UINPCEditorV2.EvView.List;
		}
		GUILayout.EndHorizontal();
	}

	// Token: 0x06003148 RID: 12616 RVA: 0x00159B0F File Offset: 0x00157D0F
	private void DrawEventFields()
	{
		this.FDrop("Type", "Type", UINPCEditorV2.EventTypeOptions);
		this.FText("ActionID", "ActionID");
		this.FText("PercentValue (0..1)", "PercentValue");
	}

	// Token: 0x06003149 RID: 12617 RVA: 0x00159B48 File Offset: 0x00157D48
	private void SeedEvent(JObject ev)
	{
		this.drop["Type"] = ((ev != null && ev["Type"] != null) ? ((int)ev["Type"]) : 0);
		this.form["ActionID"] = ((ev != null && ev["ActionID"] != null) ? ((string)ev["ActionID"]) : "");
		this.form["PercentValue"] = ((ev != null && ev["PercentValue"] != null) ? ((string)ev["PercentValue"]) : "");
	}

	// Token: 0x0600314A RID: 12618 RVA: 0x00159BF8 File Offset: 0x00157DF8
	private void WriteEventFields(JObject ev)
	{
		int num;
		ev["Type"] = (this.drop.TryGetValue("Type", out num) ? num : 0);
		ev["ActionID"] = UINPCEditorV2.ToInt(this.GetF("ActionID"), 0);
		ev["PercentValue"] = UINPCEditorV2.ToFloat(this.GetF("PercentValue"), 0f);
	}

	// Token: 0x0600314B RID: 12619 RVA: 0x00159C73 File Offset: 0x00157E73
	private void UpdateEvent(ComSpawnMeta meta, JArray events)
	{
		if (this.evSelIndex < 0 || this.evSelIndex >= events.Count)
		{
			return;
		}
		this.WriteEventFields((JObject)events[this.evSelIndex]);
		this.SendEvents(meta, events);
	}

	// Token: 0x0600314C RID: 12620 RVA: 0x00159CAC File Offset: 0x00157EAC
	private void DeleteEvent(ComSpawnMeta meta, JArray events)
	{
		if (this.evSelIndex < 0 || this.evSelIndex >= events.Count)
		{
			return;
		}
		events.RemoveAt(this.evSelIndex);
		this.evSelIndex = -1;
		this.SendEvents(meta, events);
		this.evView = UINPCEditorV2.EvView.List;
	}

	// Token: 0x0600314D RID: 12621 RVA: 0x00159CE8 File Offset: 0x00157EE8
	private void DrawAddEvent(ComSpawnMeta meta, JArray events)
	{
		GUILayout.Label("Add event", this.headerStyle, Array.Empty<GUILayoutOption>());
		this.Seed("ev:add:" + meta.SpawnID.ToString(), delegate
		{
			this.SeedEvent(null);
		});
		this.DrawEventFields();
		GUILayout.Space(8f);
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		if (GUILayout.Button("Add", new GUILayoutOption[]
		{
			GUILayout.Width(120f)
		}))
		{
			JObject jobject = new JObject();
			this.WriteEventFields(jobject);
			jobject.Add(new JProperty("Actions", new JArray()));
			events.Add(jobject);
			this.SendEvents(meta, events);
			this.evView = UINPCEditorV2.EvView.List;
		}
		if (GUILayout.Button("Back", new GUILayoutOption[]
		{
			GUILayout.Width(120f)
		}))
		{
			this.evView = UINPCEditorV2.EvView.List;
		}
		GUILayout.EndHorizontal();
	}

	// Token: 0x0600314E RID: 12622 RVA: 0x00159DCD File Offset: 0x00157FCD
	private JArray EventActions(JArray events)
	{
		if (this.evSelIndex < 0 || this.evSelIndex >= events.Count)
		{
			return null;
		}
		return ((JObject)events[this.evSelIndex])["Actions"] as JArray;
	}

	// Token: 0x0600314F RID: 12623 RVA: 0x00159E08 File Offset: 0x00158008
	private void DrawActionsList(ComSpawnMeta meta, JArray events)
	{
		JArray jarray = this.EventActions(events) ?? new JArray();
		GUILayout.Label(string.Concat(new string[]
		{
			"Event #",
			(this.evSelIndex + 1).ToString(),
			" actions (",
			jarray.Count.ToString(),
			")"
		}), this.headerStyle, Array.Empty<GUILayoutOption>());
		for (int i = 0; i < jarray.Count; i++)
		{
			if (GUILayout.Button((i + 1).ToString() + ". " + (string)jarray[i]["$type"], this.rowStyle, Array.Empty<GUILayoutOption>()))
			{
				this.actSelIndex = i;
				this.evView = UINPCEditorV2.EvView.ActionDetail;
				this.seedKey = null;
			}
		}
		GUILayout.Space(8f);
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		if (GUILayout.Button("+ Add Action", new GUILayoutOption[]
		{
			GUILayout.Width(150f)
		}))
		{
			this.actAddType = UINPCEditorV2.EventActionTypeOptions[0];
			this.evView = UINPCEditorV2.EvView.AddAction;
			this.seedKey = null;
		}
		if (GUILayout.Button("Back", new GUILayoutOption[]
		{
			GUILayout.Width(120f)
		}))
		{
			this.evView = UINPCEditorV2.EvView.Detail;
			this.seedKey = null;
		}
		GUILayout.EndHorizontal();
	}

	// Token: 0x06003150 RID: 12624 RVA: 0x00159F64 File Offset: 0x00158164
	private void DrawActionDetail(ComSpawnMeta meta, JArray events)
	{
		JArray actions = this.EventActions(events);
		if (actions == null || this.actSelIndex < 0 || this.actSelIndex >= actions.Count)
		{
			this.evView = UINPCEditorV2.EvView.ActionsList;
			return;
		}
		string text = (string)actions[this.actSelIndex]["$type"];
		GUILayout.Label("Action: " + text, this.headerStyle, Array.Empty<GUILayoutOption>());
		Dictionary<string, int> props = UINPCEditorV2.GetEventActionProperties(text);
		this.Seed(string.Concat(new string[]
		{
			"act:edit:",
			meta.SpawnID.ToString(),
			":",
			this.evSelIndex.ToString(),
			":",
			this.actSelIndex.ToString(),
			":",
			text
		}), delegate
		{
			this.SeedAction((JObject)actions[this.actSelIndex], props);
		});
		this.DrawActionFields(props);
		GUILayout.Space(8f);
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		if (GUILayout.Button("Update", new GUILayoutOption[]
		{
			GUILayout.Width(120f)
		}))
		{
			JObject jobject = this.BuildActionJObject(text, props);
			if (jobject != null)
			{
				actions[this.actSelIndex] = jobject;
				this.SendEvents(meta, events);
				this.evView = UINPCEditorV2.EvView.ActionsList;
			}
		}
		if (GUILayout.Button("Delete", new GUILayoutOption[]
		{
			GUILayout.Width(120f)
		}))
		{
			actions.RemoveAt(this.actSelIndex);
			this.actSelIndex = int.MaxValue;
			this.SendEvents(meta, events);
			this.evView = UINPCEditorV2.EvView.ActionsList;
		}
		if (GUILayout.Button("Back", new GUILayoutOption[]
		{
			GUILayout.Width(120f)
		}))
		{
			this.evView = UINPCEditorV2.EvView.ActionsList;
		}
		GUILayout.EndHorizontal();
	}

	// Token: 0x06003151 RID: 12625 RVA: 0x0015A150 File Offset: 0x00158350
	private void DrawAddAction(ComSpawnMeta meta, JArray events)
	{
		GUILayout.Label("Add action to event #" + (this.evSelIndex + 1).ToString(), this.headerStyle, Array.Empty<GUILayoutOption>());
		string text = this.InlineTypeList(UINPCEditorV2.EventActionTypeOptions, ref this.actTypeScroll, 140f);
		if (text != null)
		{
			this.actAddType = text;
			this.seedKey = null;
		}
		GUILayout.Label("Type: " + this.actAddType, Array.Empty<GUILayoutOption>());
		Dictionary<string, int> props = UINPCEditorV2.GetEventActionProperties(this.actAddType);
		this.Seed("act:add:" + this.actAddType, delegate
		{
			this.SeedAction(null, props);
		});
		this.DrawActionFields(props);
		GUILayout.Space(8f);
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		if (GUILayout.Button("Add", new GUILayoutOption[]
		{
			GUILayout.Width(120f)
		}))
		{
			JArray jarray = this.EventActions(events);
			if (jarray == null)
			{
				((JObject)events[this.evSelIndex])["Actions"] = new JArray();
				jarray = (JArray)((JObject)events[this.evSelIndex])["Actions"];
			}
			JObject jobject = this.BuildActionJObject(this.actAddType, props);
			if (jobject != null)
			{
				jarray.Add(jobject);
				this.SendEvents(meta, events);
				this.evView = UINPCEditorV2.EvView.ActionsList;
			}
		}
		if (GUILayout.Button("Back", new GUILayoutOption[]
		{
			GUILayout.Width(120f)
		}))
		{
			this.evView = UINPCEditorV2.EvView.ActionsList;
		}
		GUILayout.EndHorizontal();
	}

	// Token: 0x06003152 RID: 12626 RVA: 0x0015A2F0 File Offset: 0x001584F0
	private void DrawActionFields(Dictionary<string, int> props)
	{
		foreach (KeyValuePair<string, int> keyValuePair in props)
		{
			if (keyValuePair.Value == 2)
			{
				this.FDrop(keyValuePair.Key, keyValuePair.Key, UINPCEditorV2.GetActionDropOptions(keyValuePair.Key));
			}
			else if (keyValuePair.Value == 1)
			{
				this.FBool(keyValuePair.Key, keyValuePair.Key);
			}
			else if (keyValuePair.Key == "MachineID")
			{
				this.FMachineRef(keyValuePair.Key, keyValuePair.Key);
			}
			else
			{
				this.FText(keyValuePair.Key, keyValuePair.Key);
			}
		}
	}

	// Token: 0x06003153 RID: 12627 RVA: 0x0015A3C8 File Offset: 0x001585C8
	private void SeedAction(JObject data, Dictionary<string, int> props)
	{
		foreach (KeyValuePair<string, int> keyValuePair in props)
		{
			string key = keyValuePair.Key;
			bool flag = data != null && data[key] != null;
			if (keyValuePair.Value == 2)
			{
				List<string> actionDropOptions = UINPCEditorV2.GetActionDropOptions(key);
				this.drop[key] = (flag ? Mathf.Max(0, actionDropOptions.IndexOf((string)data[key])) : 0);
			}
			else if (keyValuePair.Value == 1)
			{
				bool flag3;
				bool flag2 = flag && bool.TryParse((string)data[key], out flag3) && flag3;
				this.form[key] = (flag2 ? "1" : "0");
			}
			else if (key == "MachineID")
			{
				int uniqueId;
				this.form[key] = ((flag && int.TryParse((string)data[key], out uniqueId)) ? MachineRefField.ToDisplay(uniqueId) : "");
			}
			else if (flag)
			{
				this.form[key] = (string)data[key];
			}
			else
			{
				this.form[key] = ((key == "MinDelay" || key == "MaxDelay") ? "0" : "");
			}
		}
	}

	// Token: 0x06003154 RID: 12628 RVA: 0x0015A558 File Offset: 0x00158758
	private JObject BuildActionJObject(string type, Dictionary<string, int> props)
	{
		JObject jobject = new JObject(new JProperty("$type", type));
		foreach (KeyValuePair<string, int> keyValuePair in props)
		{
			string key = keyValuePair.Key;
			object content;
			if (key == "MachineID")
			{
				int num;
				if (!MachineRefField.TryToUnique(this.GetF(key), out num))
				{
					MachineRefField.ShowBlocked(this.GetF(key));
					return null;
				}
				content = num.ToString();
			}
			else if (keyValuePair.Value == 2)
			{
				List<string> actionDropOptions = UINPCEditorV2.GetActionDropOptions(key);
				int num2;
				int value = this.drop.TryGetValue(key, out num2) ? num2 : 0;
				content = ((actionDropOptions.Count > 0) ? actionDropOptions[Mathf.Clamp(value, 0, actionDropOptions.Count - 1)] : "");
			}
			else if (keyValuePair.Value == 1)
			{
				content = (this.GetF(key) == "1");
			}
			else
			{
				string f = this.GetF(key);
				if (string.IsNullOrEmpty(f) && !UINPCEditorV2.StringActionFields.Contains(key))
				{
					continue;
				}
				content = f;
			}
			jobject.Add(new JProperty(key, content));
		}
		return jobject;
	}

	// Token: 0x06003155 RID: 12629 RVA: 0x0015A6B8 File Offset: 0x001588B8
	private static JArray ParseArr(string json)
	{
		if (string.IsNullOrEmpty(json))
		{
			return new JArray();
		}
		JArray result;
		try
		{
			result = JArray.Parse(json);
		}
		catch
		{
			result = new JArray();
		}
		return result;
	}

	// Token: 0x06003156 RID: 12630 RVA: 0x0015A6F8 File Offset: 0x001588F8
	private static string GetMaskedName(string name)
	{
		string text = "";
		int num = -1;
		foreach (char c in name)
		{
			num++;
			if (num >= 2)
			{
				if (num != 2 && char.IsUpper(c))
				{
					text += " ";
				}
				text += c.ToString();
			}
		}
		return text;
	}

	// Token: 0x06003157 RID: 12631 RVA: 0x0015A759 File Offset: 0x00158959
	private static string GetRealName(string name)
	{
		return "IA" + name.Replace(" ", "");
	}

	// Token: 0x06003158 RID: 12632 RVA: 0x0015A778 File Offset: 0x00158978
	private static List<string> GetActionDropOptions(string field)
	{
		if (field == "behavior")
		{
			return Enum.GetNames(typeof(NPCMovementBehavior)).ToList<string>();
		}
		if (field == "TargetType")
		{
			return Enum.GetNames(typeof(CombatSolver.MachineTargetType)).ToList<string>();
		}
		if (field == "SpellMode")
		{
			return Enum.GetNames(typeof(MachineSpellMode)).ToList<string>();
		}
		if (field == "Reaction")
		{
			return Enum.GetNames(typeof(Entity.Reaction)).ToList<string>();
		}
		if (!(field == "NotificationType"))
		{
			return new List<string>
			{
				"None"
			};
		}
		return new List<string>
		{
			"Standard",
			"Chat",
			"Both"
		};
	}

	// Token: 0x06003159 RID: 12633 RVA: 0x0015A854 File Offset: 0x00158A54
	private static Dictionary<string, int> GetRequirementProps(string type)
	{
		uint num = <PrivateImplementationDetails>.ComputeStringHash(type);
		if (num <= 2639157379U)
		{
			if (num <= 1048016269U)
			{
				if (num <= 117362506U)
				{
					if (num != 85639793U)
					{
						if (num == 117362506U)
						{
							if (type == "IAMapRequired")
							{
								return new Dictionary<string, int>
								{
									{
										"MapID",
										0
									},
									{
										"Not",
										1
									}
								};
							}
						}
					}
					else if (type == "IAItemRequired")
					{
						return new Dictionary<string, int>
						{
							{
								"ItemID",
								0
							},
							{
								"Comparison",
								2
							},
							{
								"Quantity",
								0
							}
						};
					}
				}
				else if (num != 232590528U)
				{
					if (num == 1048016269U)
					{
						if (type == "IABitFlagRequired")
						{
							return new Dictionary<string, int>
							{
								{
									"BitFlagName",
									0
								},
								{
									"BitFlagIndex",
									0
								}
							};
						}
					}
				}
				else if (type == "IAItemEquippedRequired")
				{
					return new Dictionary<string, int>
					{
						{
							"ItemID",
							0
						},
						{
							"Not",
							1
						}
					};
				}
			}
			else if (num <= 2099546229U)
			{
				if (num != 1132177544U)
				{
					if (num == 2099546229U)
					{
						if (type == "IAClassEquippedRequired")
						{
							return new Dictionary<string, int>
							{
								{
									"ClassID",
									0
								},
								{
									"Not",
									1
								}
							};
						}
					}
				}
				else if (type == "IABitFlagValueRequired")
				{
					return new Dictionary<string, int>
					{
						{
							"BitFlagName",
							0
						},
						{
							"BitFlagIndex",
							0
						},
						{
							"Value",
							1
						}
					};
				}
			}
			else if (num != 2241122860U)
			{
				if (num == 2639157379U)
				{
					if (type == "IAQuestObjectiveRequired")
					{
						return new Dictionary<string, int>
						{
							{
								"QuestID",
								0
							},
							{
								"QOID",
								0
							},
							{
								"Not",
								1
							}
						};
					}
				}
			}
			else if (type == "IAMachineStateRequired")
			{
				return new Dictionary<string, int>
				{
					{
						"MachineID",
						0
					},
					{
						"State",
						0
					},
					{
						"Not",
						1
					}
				};
			}
		}
		else if (num <= 3110607759U)
		{
			if (num <= 2814334373U)
			{
				if (num != 2781027166U)
				{
					if (num == 2814334373U)
					{
						if (type == "IAUserRequired")
						{
							return new Dictionary<string, int>
							{
								{
									"UserID",
									0
								},
								{
									"Not",
									1
								}
							};
						}
					}
				}
				else if (type == "IANPCStateRequired")
				{
					return new Dictionary<string, int>
					{
						{
							"SpawnID",
							0
						},
						{
							"State",
							0
						},
						{
							"Not",
							1
						}
					};
				}
			}
			else if (num != 2953798835U)
			{
				if (num == 3110607759U)
				{
					if (type == "IAQuestObjectiveCompleted")
					{
						return new Dictionary<string, int>
						{
							{
								"QuestID",
								0
							},
							{
								"QOID",
								0
							},
							{
								"Not",
								1
							}
						};
					}
				}
			}
			else if (type == "IAQuestStringRequired")
			{
				return new Dictionary<string, int>
				{
					{
						"QSIndex",
						0
					},
					{
						"Comparison",
						2
					},
					{
						"QSValue",
						0
					}
				};
			}
		}
		else if (num <= 3520960106U)
		{
			if (num != 3286275343U)
			{
				if (num == 3520960106U)
				{
					if (type == "IAQuestRequired")
					{
						return new Dictionary<string, int>
						{
							{
								"QuestID",
								0
							},
							{
								"Not",
								1
							}
						};
					}
				}
			}
			else if (type == "IATradeSkillLevelRequired")
			{
				return new Dictionary<string, int>
				{
					{
						"Level",
						0
					},
					{
						"Comparison",
						2
					},
					{
						"Type",
						0
					}
				};
			}
		}
		else if (num != 3648439818U)
		{
			if (num != 4048132504U)
			{
				if (num == 4099548541U)
				{
					if (type == "IAWarProgressRequired")
					{
						return new Dictionary<string, int>
						{
							{
								"WarID",
								0
							},
							{
								"Comparison",
								2
							},
							{
								"WarProgress",
								0
							}
						};
					}
				}
			}
			else if (type == "IAQuestCompleted")
			{
				return new Dictionary<string, int>
				{
					{
						"QuestID",
						0
					},
					{
						"Not",
						1
					}
				};
			}
		}
		else if (type == "IALevelRequired")
		{
			return new Dictionary<string, int>
			{
				{
					"Level",
					0
				},
				{
					"Comparison",
					2
				}
			};
		}
		return new Dictionary<string, int>();
	}

	// Token: 0x0600315A RID: 12634 RVA: 0x0015AD5C File Offset: 0x00158F5C
	private static Dictionary<string, int> GetEventActionProperties(string type)
	{
		uint num = <PrivateImplementationDetails>.ComputeStringHash(type);
		if (num <= 2008159644U)
		{
			if (num <= 942827152U)
			{
				if (num <= 357586156U)
				{
					if (num <= 50456113U)
					{
						if (num != 27633957U)
						{
							if (num == 50456113U)
							{
								if (type == "MANotifyCellCore")
								{
									return new Dictionary<string, int>
									{
										{
											"Message",
											3
										},
										{
											"NotificationType",
											2
										},
										{
											"MinDelay",
											0
										},
										{
											"MaxDelay",
											0
										},
										{
											"PlayerOnly",
											1
										}
									};
								}
							}
						}
						else if (type == "MASetAreaFlagCore")
						{
							return new Dictionary<string, int>
							{
								{
									"key",
									0
								},
								{
									"value",
									0
								},
								{
									"MinDelay",
									0
								},
								{
									"MaxDelay",
									0
								}
							};
						}
					}
					else if (num != 261539006U)
					{
						if (num == 357586156U)
						{
							if (type == "MASetNPCRegenerationCore")
							{
								return new Dictionary<string, int>
								{
									{
										"NPCSpawnID",
										0
									},
									{
										"allowRegeneration",
										1
									},
									{
										"MinDelay",
										0
									},
									{
										"MaxDelay",
										0
									}
								};
							}
						}
					}
					else if (type == "MASetNPCPathingCore")
					{
						return new Dictionary<string, int>
						{
							{
								"NPCSpawnID",
								0
							},
							{
								"pathingActive",
								1
							},
							{
								"duration",
								0
							},
							{
								"MinDelay",
								0
							},
							{
								"MaxDelay",
								0
							}
						};
					}
				}
				else if (num <= 659803843U)
				{
					if (num != 581831193U)
					{
						if (num == 659803843U)
						{
							if (type == "MACompleteCellCore")
							{
								return new Dictionary<string, int>
								{
									{
										"MinDelay",
										0
									},
									{
										"MaxDelay",
										0
									}
								};
							}
						}
					}
					else if (type == "MATransferMapCore")
					{
						return new Dictionary<string, int>
						{
							{
								"MapID",
								0
							},
							{
								"CellID",
								0
							},
							{
								"SpawnID",
								0
							},
							{
								"MinDelay",
								0
							},
							{
								"MaxDelay",
								0
							}
						};
					}
				}
				else if (num != 841299701U)
				{
					if (num != 940743260U)
					{
						if (num == 942827152U)
						{
							if (type == "MASetNPCPhaseCore")
							{
								return new Dictionary<string, int>
								{
									{
										"spawnID",
										0
									},
									{
										"phaseIndex",
										0
									},
									{
										"MinDelay",
										0
									},
									{
										"MaxDelay",
										0
									}
								};
							}
						}
					}
					else if (type == "MASetAreaLockCore")
					{
						return new Dictionary<string, int>
						{
							{
								"lockState",
								1
							},
							{
								"MinDelay",
								0
							},
							{
								"MaxDelay",
								0
							}
						};
					}
				}
				else if (type == "MAReleaseSpectatorsCore")
				{
					return new Dictionary<string, int>
					{
						{
							"MinDelay",
							0
						},
						{
							"MaxDelay",
							0
						}
					};
				}
			}
			else if (num <= 1325377522U)
			{
				if (num <= 1072340017U)
				{
					if (num != 956730431U)
					{
						if (num == 1072340017U)
						{
							if (type == "MACastSpellCore")
							{
								return new Dictionary<string, int>
								{
									{
										"SpellId",
										0
									},
									{
										"SpellMode",
										2
									},
									{
										"SpellModeValue",
										0
									},
									{
										"CastAsLevelMultiplier",
										0
									},
									{
										"IsAOE",
										1
									},
									{
										"TargetType",
										2
									},
									{
										"MinDelay",
										0
									},
									{
										"MaxDelay",
										0
									}
								};
							}
						}
					}
					else if (type == "MASetPlayerTeamIDCore")
					{
						return new Dictionary<string, int>
						{
							{
								"teamID",
								0
							},
							{
								"MinDelay",
								0
							},
							{
								"MaxDelay",
								0
							}
						};
					}
				}
				else if (num != 1223555999U)
				{
					if (num != 1304703332U)
					{
						if (num == 1325377522U)
						{
							if (type == "MAGiveItemCore")
							{
								return new Dictionary<string, int>
								{
									{
										"ItemID",
										0
									},
									{
										"Quantity",
										0
									},
									{
										"AutoEquip",
										1
									},
									{
										"MinDelay",
										0
									},
									{
										"MaxDelay",
										0
									}
								};
							}
						}
					}
					else if (type == "MASetNPCReactionCore")
					{
						return new Dictionary<string, int>
						{
							{
								"NPCSpawnID",
								0
							},
							{
								"Reaction",
								2
							},
							{
								"MinDelay",
								0
							},
							{
								"MaxDelay",
								0
							}
						};
					}
				}
				else if (type == "MANPCDespawnCore")
				{
					return new Dictionary<string, int>
					{
						{
							"NPCSpawnID",
							0
						},
						{
							"MinDelay",
							0
						},
						{
							"MaxDelay",
							0
						}
					};
				}
			}
			else if (num <= 1576760225U)
			{
				if (num != 1381992001U)
				{
					if (num == 1576760225U)
					{
						if (type == "MAAdjustScoreCore")
						{
							return new Dictionary<string, int>
							{
								{
									"teamID",
									0
								},
								{
									"adjustment",
									0
								},
								{
									"MinDelay",
									0
								},
								{
									"MaxDelay",
									0
								}
							};
						}
					}
				}
				else if (type == "MAEquipItemCore")
				{
					return new Dictionary<string, int>
					{
						{
							"ItemID",
							0
						},
						{
							"MinDelay",
							0
						},
						{
							"MaxDelay",
							0
						}
					};
				}
			}
			else if (num != 1604174671U)
			{
				if (num != 1693897584U)
				{
					if (num == 2008159644U)
					{
						if (type == "MASetMachineStateCore")
						{
							return new Dictionary<string, int>
							{
								{
									"MachineID",
									0
								},
								{
									"State",
									0
								},
								{
									"MinDelay",
									0
								},
								{
									"MaxDelay",
									0
								}
							};
						}
					}
				}
				else if (type == "MANpcNotifyCellCore")
				{
					return new Dictionary<string, int>
					{
						{
							"NPCSpawnID",
							0
						},
						{
							"cellID",
							0
						},
						{
							"Message",
							3
						},
						{
							"NotificationType",
							2
						},
						{
							"MinDelay",
							0
						},
						{
							"MaxDelay",
							0
						}
					};
				}
			}
			else if (type == "MARemoveItemCore")
			{
				return new Dictionary<string, int>
				{
					{
						"ItemID",
						0
					},
					{
						"Quantity",
						0
					},
					{
						"MinDelay",
						0
					},
					{
						"MaxDelay",
						0
					}
				};
			}
		}
		else if (num <= 2896779206U)
		{
			if (num <= 2182774231U)
			{
				if (num <= 2067580689U)
				{
					if (num != 2055097827U)
					{
						if (num == 2067580689U)
						{
							if (type == "MATriggerMachineCore")
							{
								return new Dictionary<string, int>
								{
									{
										"MachineID",
										0
									},
									{
										"MinDelay",
										0
									},
									{
										"MaxDelay",
										0
									}
								};
							}
						}
					}
					else if (type == "MATeleportCore")
					{
						return new Dictionary<string, int>
						{
							{
								"NPCSpawnID",
								0
							},
							{
								"MinDelay",
								0
							},
							{
								"MaxDelay",
								0
							}
						};
					}
				}
				else if (num != 2140813251U)
				{
					if (num == 2182774231U)
					{
						if (type == "MAExitInstanceCore")
						{
							return new Dictionary<string, int>
							{
								{
									"MinDelay",
									0
								},
								{
									"MaxDelay",
									0
								}
							};
						}
					}
				}
				else if (type == "MACinematicCore")
				{
					return new Dictionary<string, int>
					{
						{
							"Name",
							3
						},
						{
							"MinDelay",
							0
						},
						{
							"MaxDelay",
							0
						}
					};
				}
			}
			else if (num <= 2519048449U)
			{
				if (num != 2335105410U)
				{
					if (num == 2519048449U)
					{
						if (type == "MACloseInstanceCore")
						{
							return new Dictionary<string, int>
							{
								{
									"MapID",
									0
								},
								{
									"CellID",
									0
								},
								{
									"SpawnID",
									0
								},
								{
									"MinDelay",
									0
								},
								{
									"MaxDelay",
									0
								}
							};
						}
					}
				}
				else if (type == "MADialogueCore")
				{
					return new Dictionary<string, int>
					{
						{
							"DialogueID",
							0
						},
						{
							"SkipCompleteAction",
							1
						},
						{
							"PlayerOnly",
							1
						},
						{
							"MinDelay",
							0
						},
						{
							"MaxDelay",
							0
						}
					};
				}
			}
			else if (num != 2562800256U)
			{
				if (num != 2722749809U)
				{
					if (num == 2896779206U)
					{
						if (type == "MANPCCastSpellCore")
						{
							return new Dictionary<string, int>
							{
								{
									"NPCSpawnID",
									0
								},
								{
									"SpellId",
									0
								},
								{
									"MinDelay",
									0
								},
								{
									"MaxDelay",
									0
								}
							};
						}
					}
				}
				else if (type == "MATransferTeamToMapCore")
				{
					return new Dictionary<string, int>
					{
						{
							"MapID",
							0
						},
						{
							"CellID",
							0
						},
						{
							"SpawnID",
							0
						},
						{
							"teamID",
							0
						},
						{
							"MinDelay",
							0
						},
						{
							"MaxDelay",
							0
						}
					};
				}
			}
			else if (type == "MAAdjustCountCore")
			{
				return new Dictionary<string, int>
				{
					{
						"MachineID",
						0
					},
					{
						"Adjustment",
						0
					},
					{
						"Absolute",
						1
					},
					{
						"MinDelay",
						0
					},
					{
						"MaxDelay",
						0
					}
				};
			}
		}
		else if (num <= 3698435404U)
		{
			if (num <= 3591593570U)
			{
				if (num != 3413597917U)
				{
					if (num == 3591593570U)
					{
						if (type == "MASetNPCStateCore")
						{
							return new Dictionary<string, int>
							{
								{
									"NPCSpawnID",
									0
								},
								{
									"State",
									0
								},
								{
									"MinDelay",
									0
								},
								{
									"MaxDelay",
									0
								}
							};
						}
					}
				}
				else if (type == "MASetNPCLevelCore")
				{
					return new Dictionary<string, int>
					{
						{
							"NPCSpawnID",
							0
						},
						{
							"level",
							0
						},
						{
							"MinDelay",
							0
						},
						{
							"MaxDelay",
							0
						}
					};
				}
			}
			else if (num != 3621156571U)
			{
				if (num != 3646000768U)
				{
					if (num == 3698435404U)
					{
						if (type == "MAAdjustWarMeterCore")
						{
							return new Dictionary<string, int>
							{
								{
									"warID",
									0
								},
								{
									"adjustment",
									0
								},
								{
									"MinDelay",
									0
								},
								{
									"MaxDelay",
									0
								}
							};
						}
					}
				}
				else if (type == "MASetPlayerSpawnCore")
				{
					return new Dictionary<string, int>
					{
						{
							"spawnID",
							0
						},
						{
							"MinDelay",
							0
						},
						{
							"MaxDelay",
							0
						}
					};
				}
			}
			else if (type == "MATransferCellCore")
			{
				return new Dictionary<string, int>
				{
					{
						"CellID",
						0
					},
					{
						"SpawnID",
						0
					},
					{
						"MinDelay",
						0
					},
					{
						"MaxDelay",
						0
					}
				};
			}
		}
		else if (num <= 3804777480U)
		{
			if (num != 3765853321U)
			{
				if (num == 3804777480U)
				{
					if (type == "MANotifyTeamCellCore")
					{
						return new Dictionary<string, int>
						{
							{
								"Message",
								0
							},
							{
								"NotificationType",
								2
							},
							{
								"teamID",
								0
							},
							{
								"MinDelay",
								0
							},
							{
								"MaxDelay",
								0
							}
						};
					}
				}
			}
			else if (type == "MAQuestStringSetCore")
			{
				return new Dictionary<string, int>
				{
					{
						"QSIndex",
						0
					},
					{
						"QSValue",
						0
					}
				};
			}
		}
		else if (num != 3833550693U)
		{
			if (num != 3937781081U)
			{
				if (num == 4174053304U)
				{
					if (type == "MASetNPCMovementBehaviorCore")
					{
						return new Dictionary<string, int>
						{
							{
								"NPCSpawnID",
								0
							},
							{
								"behavior",
								2
							},
							{
								"MinDelay",
								0
							},
							{
								"MaxDelay",
								0
							}
						};
					}
				}
			}
			else if (type == "MAQuestObjectiveCore")
			{
				return new Dictionary<string, int>
				{
					{
						"QuestID",
						0
					},
					{
						"QOID",
						0
					},
					{
						"MinDelay",
						0
					},
					{
						"MaxDelay",
						0
					}
				};
			}
		}
		else if (type == "MAAbandonQuestCore")
		{
			return new Dictionary<string, int>
			{
				{
					"questID",
					0
				}
			};
		}
		return new Dictionary<string, int>();
	}

	// Token: 0x04002F14 RID: 12052
	private UINPCEditorV2.Tab tab;

	// Token: 0x04002F15 RID: 12053
	private int selectedSpawnID = -1;

	// Token: 0x04002F16 RID: 12054
	private int selectedSpawnListNpcID = -1;

	// Token: 0x04002F17 RID: 12055
	private string searchText = "";

	// Token: 0x04002F18 RID: 12056
	private readonly HashSet<int> collapsedSpawns = new HashSet<int>();

	// Token: 0x04002F19 RID: 12057
	private Rect leftRect;

	// Token: 0x04002F1A RID: 12058
	private Rect rightRect;

	// Token: 0x04002F1B RID: 12059
	private const int ContentWindowId = 385760;

	// Token: 0x04002F1C RID: 12060
	private const int ListWindowId = 385761;

	// Token: 0x04002F1D RID: 12061
	private const float ListW = 320f;

	// Token: 0x04002F1E RID: 12062
	private const float ContentW = 396f;

	// Token: 0x04002F1F RID: 12063
	private Vector2 listScroll;

	// Token: 0x04002F20 RID: 12064
	private Vector2 contentScroll;

	// Token: 0x04002F21 RID: 12065
	private bool requestClose;

	// Token: 0x04002F22 RID: 12066
	private bool showContent;

	// Token: 0x04002F23 RID: 12067
	private string openCombo;

	// Token: 0x04002F24 RID: 12068
	private string seedKey;

	// Token: 0x04002F25 RID: 12069
	private readonly Dictionary<string, string> form = new Dictionary<string, string>();

	// Token: 0x04002F26 RID: 12070
	private readonly Dictionary<string, int> drop = new Dictionary<string, int>();

	// Token: 0x04002F27 RID: 12071
	private string addSpawnID = "-1";

	// Token: 0x04002F28 RID: 12072
	private string addNpcID = "";

	// Token: 0x04002F29 RID: 12073
	private string addName = "";

	// Token: 0x04002F2A RID: 12074
	private string addLevel = "1";

	// Token: 0x04002F2B RID: 12075
	private int addReactionIdx;

	// Token: 0x04002F2C RID: 12076
	private int selectedPathID = int.MaxValue;

	// Token: 0x04002F2D RID: 12077
	private string pathX = "0";

	// Token: 0x04002F2E RID: 12078
	private string pathY = "0";

	// Token: 0x04002F2F RID: 12079
	private string pathZ = "0";

	// Token: 0x04002F30 RID: 12080
	private string pathRotY = "0";

	// Token: 0x04002F31 RID: 12081
	private UINPCEditorV2.ReqView reqView;

	// Token: 0x04002F32 RID: 12082
	private int reqSelIndex = -1;

	// Token: 0x04002F33 RID: 12083
	private string reqAddFriendly = "";

	// Token: 0x04002F34 RID: 12084
	private UINPCEditorV2.EvView evView;

	// Token: 0x04002F35 RID: 12085
	private int evSelIndex = -1;

	// Token: 0x04002F36 RID: 12086
	private int actSelIndex = -1;

	// Token: 0x04002F37 RID: 12087
	private string actAddType = "";

	// Token: 0x04002F38 RID: 12088
	private int gizmoSpawnID = -1;

	// Token: 0x04002F39 RID: 12089
	private Transform gizmoTarget;

	// Token: 0x04002F3A RID: 12090
	private static readonly List<string> SpeedOptions = new List<string>
	{
		"Walk",
		"Run"
	};

	// Token: 0x04002F3B RID: 12091
	private static readonly List<string> MoveOptions = new List<string>
	{
		"None",
		"Wander",
		"Loop",
		"Pingpong",
		"OneWay"
	};

	// Token: 0x04002F3C RID: 12092
	private static readonly List<string> ComparisonOptions = new List<string>
	{
		"=",
		">=",
		"<=",
		">",
		"<"
	};

	// Token: 0x04002F3D RID: 12093
	private static readonly List<string> ReactionOptions = new List<string>
	{
		"None",
		"Friendly",
		"Hostile",
		"Neutral",
		"Passive",
		"PassiveAggressive",
		"AgroAll",
		"AgroOtherKind",
		"AgroIgnore"
	};

	// Token: 0x04002F3E RID: 12094
	private static readonly List<string> EventTypeOptions = new List<string>
	{
		"Death",
		"Spawn",
		"SpellCast",
		"SpellCharge",
		"PathNodeReached",
		"CombatEnter",
		"CombatExit",
		"HealthPercent",
		"CombatPhase",
		"Idle"
	};

	// Token: 0x04002F3F RID: 12095
	private static readonly List<string> RequirementFriendlyNames = new List<string>
	{
		"Bit Flag Required",
		"Bit Flag Value Required",
		"Class Equipped Required",
		"Item Equipped Required",
		"Item Required",
		"Level Required",
		"Machine State Required",
		"Map Required",
		"NPC State Required",
		"Quest Completed",
		"Quest Objective Completed",
		"Quest Objective Required",
		"Quest Required",
		"Quest String Required",
		"Trade Skill Level Required",
		"User Required",
		"War Progress Required",
		"All Monsters Cleared"
	};

	// Token: 0x04002F40 RID: 12096
	private static readonly List<string> EventActionTypeOptions = new List<string>
	{
		"MACastSpellCore",
		"MASetMachineStateCore",
		"MATriggerMachineCore",
		"MASetNPCStateCore",
		"MASetNPCReactionCore",
		"MASetNPCRegenerationCore",
		"MASetNPCPathingCore",
		"MASetNPCMovementBehaviorCore",
		"MASetNPCLevelCore",
		"MASetNPCPhaseCore",
		"MANPCCastSpellCore",
		"MANPCDespawnCore",
		"MATeleportCore",
		"MAGiveItemCore",
		"MAEquipItemCore",
		"MARemoveItemCore",
		"MANotifyCellCore",
		"MANpcNotifyCellCore",
		"MANotifyTeamCellCore",
		"MACinematicCore",
		"MADialogueCore",
		"MAQuestObjectiveCore",
		"MAQuestStringSetCore",
		"MAAbandonQuestCore",
		"MAAdjustWarMeterCore",
		"MAAdjustScoreCore",
		"MAAdjustCountCore",
		"MASetAreaLockCore",
		"MASetAreaFlagCore",
		"MASetPlayerSpawnCore",
		"MASetPlayerTeamIDCore",
		"MATransferCellCore",
		"MATransferMapCore",
		"MATransferTeamToMapCore",
		"MACloseInstanceCore",
		"MAExitInstanceCore",
		"MACompleteCellCore",
		"MAReleaseSpectatorsCore"
	};

	// Token: 0x04002F41 RID: 12097
	private static readonly HashSet<string> StringActionFields = new HashSet<string>
	{
		"Message",
		"key",
		"value",
		"Name"
	};

	// Token: 0x04002F42 RID: 12098
	private GUIStyle headerStyle;

	// Token: 0x04002F43 RID: 12099
	private GUIStyle rowStyle;

	// Token: 0x04002F44 RID: 12100
	private GUIStyle rowSelStyle;

	// Token: 0x04002F45 RID: 12101
	private GUIStyle windowStyle;

	// Token: 0x04002F46 RID: 12102
	private Texture2D panelBg;

	// Token: 0x04002F47 RID: 12103
	private const float LabelW = 140f;

	// Token: 0x04002F48 RID: 12104
	private const float FieldW = 200f;

	// Token: 0x04002F49 RID: 12105
	private const int PreviewLayer = 21;

	// Token: 0x04002F4A RID: 12106
	private const int PreviewSize = 240;

	// Token: 0x04002F4B RID: 12107
	private RenderTexture previewRT;

	// Token: 0x04002F4C RID: 12108
	private Camera previewCam;

	// Token: 0x04002F4D RID: 12109
	private GameObject rigGO;

	// Token: 0x04002F4E RID: 12110
	private Transform rigAnchor;

	// Token: 0x04002F4F RID: 12111
	private NPCPreviewGenerator previewGen;

	// Token: 0x04002F50 RID: 12112
	private int previewNpcID = -1;

	// Token: 0x04002F51 RID: 12113
	private bool previewFramed;

	// Token: 0x04002F52 RID: 12114
	private Coroutine previewCo;

	// Token: 0x04002F53 RID: 12115
	private Vector2 reqTypeScroll;

	// Token: 0x04002F54 RID: 12116
	private GUIStyle hintOkStyle;

	// Token: 0x04002F55 RID: 12117
	private GUIStyle hintBadStyle;

	// Token: 0x04002F56 RID: 12118
	private Vector2 actTypeScroll;

	// Token: 0x02000D96 RID: 3478
	private enum Tab
	{
		// Token: 0x04005148 RID: 20808
		Details,
		// Token: 0x04005149 RID: 20809
		Edit,
		// Token: 0x0400514A RID: 20810
		Paths,
		// Token: 0x0400514B RID: 20811
		AddNPC,
		// Token: 0x0400514C RID: 20812
		Requirements,
		// Token: 0x0400514D RID: 20813
		Events
	}

	// Token: 0x02000D97 RID: 3479
	private enum ReqView
	{
		// Token: 0x0400514F RID: 20815
		List,
		// Token: 0x04005150 RID: 20816
		Edit,
		// Token: 0x04005151 RID: 20817
		Add
	}

	// Token: 0x02000D98 RID: 3480
	private enum EvView
	{
		// Token: 0x04005153 RID: 20819
		List,
		// Token: 0x04005154 RID: 20820
		Detail,
		// Token: 0x04005155 RID: 20821
		ActionsList,
		// Token: 0x04005156 RID: 20822
		ActionDetail,
		// Token: 0x04005157 RID: 20823
		AddEvent,
		// Token: 0x04005158 RID: 20824
		AddAction
	}
}
