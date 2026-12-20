using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using StatCurves;
using UnityEngine;

// Token: 0x020006A9 RID: 1705
public class UINPCColorEditor : MonoBehaviour
{
	// Token: 0x170004D5 RID: 1237
	// (get) Token: 0x06002FDE RID: 12254 RVA: 0x00147DB3 File Offset: 0x00145FB3
	// (set) Token: 0x06002FDF RID: 12255 RVA: 0x00147DBA File Offset: 0x00145FBA
	public static UINPCColorEditor Instance { get; private set; }

	// Token: 0x06002FE0 RID: 12256 RVA: 0x00147DC4 File Offset: 0x00145FC4
	public static void Toggle()
	{
		if (UINPCColorEditor.Instance != null)
		{
			UINPCColorEditor.Instance.requestClose = true;
			return;
		}
		GameObject gameObject = new GameObject("UINPCColorEditor");
		UnityEngine.Object.DontDestroyOnLoad(gameObject);
		UINPCColorEditor.Instance = gameObject.AddComponent<UINPCColorEditor>();
		Entities instance = Entities.Instance;
		object obj;
		if (instance == null)
		{
			obj = null;
		}
		else
		{
			Player me = instance.me;
			obj = ((me != null) ? me.Target : null);
		}
		NPC npc = obj as NPC;
		if (npc != null)
		{
			UINPCColorEditor.Instance.SetTarget(npc, false);
			return;
		}
		UINPCColorEditor.Instance.pendingUiAction = new Action(UINPCColorEditor.Instance.RequestSpawnHumanoid);
	}

	// Token: 0x06002FE1 RID: 12257 RVA: 0x00147E54 File Offset: 0x00146054
	private void OnDestroy()
	{
		UICamera.externalUIBlock = false;
		UICamera.externalInputFocus = false;
		if (this.npc != null)
		{
			NPCAssetPreloader.ColorPreviewEntities.Remove(this.npc);
			if (this.localPreview)
			{
				Game instance = Game.Instance;
				if (instance != null)
				{
					instance.RemoveLocalPreviewNPC(this.npc);
				}
			}
		}
		this.orbit.End();
		this.lighting.Release();
		this.bounds.Release();
		this.picker.Dispose();
		this.assets.Dispose();
		if (this.panelBg != null)
		{
			UnityEngine.Object.Destroy(this.panelBg);
			this.panelBg = null;
		}
		if (UIItemColorEditor.Instance == null)
		{
			UIItemPreviewWindow.Close();
		}
		if (UINPCColorEditor.Instance == this)
		{
			UINPCColorEditor.Instance = null;
		}
	}

	// Token: 0x170004D6 RID: 1238
	// (get) Token: 0x06002FE2 RID: 12258 RVA: 0x00147F20 File Offset: 0x00146120
	private bool lookupPending
	{
		get
		{
			return this.lookup > UINPCColorEditor.Lookup.None;
		}
	}

	// Token: 0x170004D7 RID: 1239
	// (get) Token: 0x06002FE3 RID: 12259 RVA: 0x00147F2B File Offset: 0x0014612B
	private UINPCColorEditor.BodyField[] BodyFields
	{
		get
		{
			if (!this.humanoid)
			{
				return UINPCColorEditor.PrefabBodyFields;
			}
			return UINPCColorEditor.HumanoidBodyFields;
		}
	}

	// Token: 0x170004D8 RID: 1240
	// (get) Token: 0x06002FE4 RID: 12260 RVA: 0x00147F40 File Offset: 0x00146140
	private EquipItemSlot[] Slots
	{
		get
		{
			if (!this.humanoid)
			{
				return UINPCColorEditor.PrefabSlots;
			}
			return UINPCColorEditor.HumanoidSlots;
		}
	}

	// Token: 0x06002FE5 RID: 12261 RVA: 0x00147F58 File Offset: 0x00146158
	private void SetTarget(NPC target, bool local = false)
	{
		if (this.npc != null)
		{
			NPCAssetPreloader.ColorPreviewEntities.Remove(this.npc);
			if (this.localPreview && this.npc != target)
			{
				Game instance = Game.Instance;
				if (instance != null)
				{
					instance.RemoveLocalPreviewNPC(this.npc);
				}
			}
		}
		this.localPreview = local;
		this.orbit.ModelSpin = 0f;
		this.orbit.Reframe(false);
		this.npc = target;
		this.npcID = target.ID;
		this.humanoid = (target.baseAsset != null && target.baseAsset.gender != "N");
		NPCAssetPreloader.ColorPreviewEntities.Add(target);
		this.ResetToServerAsset();
		this.selected = null;
		this.itemResults.Clear();
		this.templateResults.Clear();
		this.status = "";
	}

	// Token: 0x06002FE6 RID: 12262 RVA: 0x00148040 File Offset: 0x00146240
	private void ResetToServerAsset()
	{
		this.original = ((this.npc != null) ? this.npc.baseAsset : null);
		this.working = ((this.original != null) ? UINPCColorEditor.CloneAsset(this.original) : null);
		this.lastApplied = null;
		this.sourceNote = "";
		this.copiedFromNpcID = 0;
		this.ResetAdvanced();
		this.saveMode = UINPCColorEditor.SaveMode.None;
		this.pendingApply = false;
		this.pendingRevert = false;
		if (this.selected != null)
		{
			this.Seed(this.selected.Value);
		}
	}

	// Token: 0x06002FE7 RID: 12263 RVA: 0x001480D7 File Offset: 0x001462D7
	private static EntityAsset CloneAsset(EntityAsset source)
	{
		return new EntityAsset(source);
	}

	// Token: 0x170004D9 RID: 1241
	// (get) Token: 0x06002FE8 RID: 12264 RVA: 0x001480DF File Offset: 0x001462DF
	private bool TargetLost
	{
		get
		{
			return this.npc == null || Entities.Instance == null || Entities.Instance.GetNpcById(this.npcID) != this.npc;
		}
	}

	// Token: 0x170004DA RID: 1242
	// (get) Token: 0x06002FE9 RID: 12265 RVA: 0x00148110 File Offset: 0x00146310
	private string NpcLabel
	{
		get
		{
			if (this.npc != null)
			{
				return string.Concat(new string[]
				{
					this.npc.name,
					" (",
					this.localPreview ? "local preview" : ("NPC " + ((this.original != null) ? this.original.NPCID : 0).ToString()),
					", ",
					this.humanoid ? "humanoid" : "prefab",
					")",
					this.sourceNote
				});
			}
			return "(no NPC)";
		}
	}

	// Token: 0x06002FEA RID: 12266 RVA: 0x001481B9 File Offset: 0x001463B9
	private static string ItemName(int itemID)
	{
		return ItemNameCache.Name(itemID);
	}

	// Token: 0x06002FEB RID: 12267 RVA: 0x001481C4 File Offset: 0x001463C4
	private EquipItem WorkingEquip(EquipItemSlot slot)
	{
		EquipItem result;
		if (this.working == null || !this.working.equips.TryGetValue(slot, out result))
		{
			return null;
		}
		return result;
	}

	// Token: 0x06002FEC RID: 12268 RVA: 0x001481F1 File Offset: 0x001463F1
	private EquipItem WorkingNpcEquip(int index)
	{
		EntityAsset entityAsset = this.working;
		if (((entityAsset != null) ? entityAsset.npcEquips : null) == null || index < 0 || index >= this.working.npcEquips.Count)
		{
			return null;
		}
		return this.working.npcEquips[index];
	}

	// Token: 0x06002FED RID: 12269 RVA: 0x00148231 File Offset: 0x00146431
	private void Select(UINPCColorEditor.Section section)
	{
		this.selected = new UINPCColorEditor.Section?(section);
		this.picker.OpenChannel = -1;
		this.Seed(section);
	}

	// Token: 0x06002FEE RID: 12270 RVA: 0x00148254 File Offset: 0x00146454
	private void Seed(UINPCColorEditor.Section section)
	{
		string[] source;
		switch (section.Kind)
		{
		case UINPCColorEditor.SectionKind.Body:
			this.channelLabels = (from f in this.BodyFields
			select f.Label).ToArray<string>();
			source = (from f in this.BodyFields
			select f.Get(this.working)).ToArray<string>();
			break;
		case UINPCColorEditor.SectionKind.Equip:
			this.channelLabels = UINPCColorEditor.EquipChannels;
			source = UINPCColorEditor.EquipColors(this.WorkingEquip(section.Slot));
			break;
		case UINPCColorEditor.SectionKind.NpcEquip:
			this.channelLabels = UINPCColorEditor.EquipChannels;
			source = UINPCColorEditor.EquipColors(this.WorkingNpcEquip(section.Index));
			break;
		default:
			this.channelLabels = new string[0];
			source = new string[0];
			break;
		}
		this.hex = source.Select(new Func<string, string>(IMGUIColorPicker.NormalizeHex)).ToArray<string>();
		this.hsv = this.hex.Select(new Func<string, Vector3>(IMGUIColorPicker.HexToHsv)).ToArray<Vector3>();
	}

	// Token: 0x06002FEF RID: 12271 RVA: 0x00148364 File Offset: 0x00146564
	private static string[] EquipColors(EquipItem item)
	{
		if (item != null)
		{
			return new string[]
			{
				item.ColorR,
				item.ColorG,
				item.ColorB
			};
		}
		return new string[]
		{
			"",
			"",
			""
		};
	}

	// Token: 0x06002FF0 RID: 12272 RVA: 0x001483B4 File Offset: 0x001465B4
	private void OnChannelEdited(int channel)
	{
		if (this.selected == null || this.working == null || !IMGUIColorPicker.IsValidHex(this.hex[channel]))
		{
			return;
		}
		UINPCColorEditor.Section value = this.selected.Value;
		switch (value.Kind)
		{
		case UINPCColorEditor.SectionKind.Body:
			this.BodyFields[channel].Set(this.working, this.hex[channel]);
			break;
		case UINPCColorEditor.SectionKind.Equip:
			this.ReplaceEquip(value.Slot, delegate(EquipItem item)
			{
				UINPCColorEditor.SetChannel(item, channel, this.hex[channel]);
			});
			break;
		case UINPCColorEditor.SectionKind.NpcEquip:
			this.ReplaceNpcEquip(value.Index, delegate(EquipItem item)
			{
				UINPCColorEditor.SetChannel(item, channel, this.hex[channel]);
			});
			break;
		}
		this.Edited((value.Kind == UINPCColorEditor.SectionKind.Equip) ? new EquipItemSlot?(value.Slot) : null, false);
	}

	// Token: 0x06002FF1 RID: 12273 RVA: 0x001484AA File Offset: 0x001466AA
	private static void SetChannel(EquipItem item, int channel, string value)
	{
		if (channel == 0)
		{
			item.ColorR = value;
			return;
		}
		if (channel == 1)
		{
			item.ColorG = value;
			return;
		}
		item.ColorB = value;
	}

	// Token: 0x06002FF2 RID: 12274 RVA: 0x001484CC File Offset: 0x001466CC
	private void ReplaceEquip(EquipItemSlot slot, Action<EquipItem> change)
	{
		EquipItem equipItem = this.WorkingEquip(slot);
		if (equipItem != null)
		{
			EquipItem equipItem2 = new EquipItem(equipItem);
			change(equipItem2);
			this.working.equips[slot] = equipItem2;
		}
	}

	// Token: 0x06002FF3 RID: 12275 RVA: 0x00148504 File Offset: 0x00146704
	private void ReplaceNpcEquip(int index, Action<EquipItem> change)
	{
		EquipItem equipItem = this.WorkingNpcEquip(index);
		if (equipItem != null)
		{
			EquipItem equipItem2 = new EquipItem(equipItem);
			change(equipItem2);
			this.working.npcEquips[index] = equipItem2;
		}
	}

	// Token: 0x06002FF4 RID: 12276 RVA: 0x0014853C File Offset: 0x0014673C
	private void Edited(EquipItemSlot? fastSlot = null, bool scaleOnly = false)
	{
		this.lastEditTime = Time.unscaledTime;
		this.QueueOutfitRefresh();
		if (fastSlot != null && this.TryApplyFast(fastSlot.Value))
		{
			return;
		}
		if (!scaleOnly)
		{
			this.pendingNonScale = true;
		}
		this.pendingApply = true;
	}

	// Token: 0x06002FF5 RID: 12277 RVA: 0x00148579 File Offset: 0x00146779
	private bool CanRemove(EquipItemSlot slot)
	{
		if (!this.humanoid)
		{
			return true;
		}
		if (slot == EquipItemSlot.Armor)
		{
			return this.working.equips.ContainsKey(EquipItemSlot.Class);
		}
		return slot != EquipItemSlot.Class || this.working.equips.ContainsKey(EquipItemSlot.Armor);
	}

	// Token: 0x06002FF6 RID: 12278 RVA: 0x001485B2 File Offset: 0x001467B2
	private bool HasRequiredBody(EntityAsset asset)
	{
		return !this.humanoid || asset.equips.ContainsKey(EquipItemSlot.Armor) || asset.equips.ContainsKey(EquipItemSlot.Class);
	}

	// Token: 0x06002FF7 RID: 12279 RVA: 0x001485D8 File Offset: 0x001467D8
	private void RemoveSelected()
	{
		if (this.selected == null)
		{
			return;
		}
		UINPCColorEditor.Section value = this.selected.Value;
		if (value.Kind == UINPCColorEditor.SectionKind.Equip && this.CanRemove(value.Slot))
		{
			this.working.equips.Remove(value.Slot);
			this.status = "Removed " + value.Slot.ToString() + ".";
		}
		else
		{
			if (value.Kind != UINPCColorEditor.SectionKind.NpcEquip || this.WorkingNpcEquip(value.Index) == null)
			{
				return;
			}
			this.working.npcEquips.RemoveAt(value.Index);
			this.status = "Removed extra part " + (value.Index + 1).ToString() + ".";
		}
		this.selected = null;
		this.Edited(null, false);
	}

	// Token: 0x06002FF8 RID: 12280 RVA: 0x001486C8 File Offset: 0x001468C8
	private void AddItem(Item item, EquipItemSlot slot)
	{
		EquipItem equipItem = new EquipItem(item);
		if (slot == EquipItemSlot.NpcEquip)
		{
			this.working.npcEquips.Add(equipItem);
			this.requestedSection = new UINPCColorEditor.Section?(new UINPCColorEditor.Section
			{
				Kind = UINPCColorEditor.SectionKind.NpcEquip,
				Index = this.working.npcEquips.Count - 1
			});
		}
		else
		{
			this.working.equips[slot] = equipItem;
			this.requestedSection = new UINPCColorEditor.Section?(new UINPCColorEditor.Section
			{
				Kind = UINPCColorEditor.SectionKind.Equip,
				Slot = slot
			});
		}
		this.status = string.Concat(new string[]
		{
			"Added ",
			item.Name,
			" (",
			item.ID.ToString(),
			") to ",
			slot.ToString(),
			".",
			(!this.humanoid && slot != EquipItemSlot.NpcEquip && item.Mesh0 != 0) ? (" Mesh0 is " + item.Mesh0.ToString() + ", so prefab NPCs won't mount it (needs 0).") : ""
		});
		this.Edited(null, false);
	}

	// Token: 0x06002FF9 RID: 12281 RVA: 0x00148804 File Offset: 0x00146A04
	private void StartFromScratch()
	{
		if (!this.humanoid || this.working == null)
		{
			return;
		}
		foreach (EquipItemSlot equipItemSlot in this.working.equips.Keys.OrderBy(delegate(EquipItemSlot s)
		{
			if (s != EquipItemSlot.Class)
			{
				return 0;
			}
			return 1;
		}).ToList<EquipItemSlot>())
		{
			if (this.CanRemove(equipItemSlot))
			{
				this.working.equips.Remove(equipItemSlot);
			}
		}
		this.working.Hair = 0;
		this.working.Braid = 0;
		this.working.Beard = 0;
		this.working.Stache = 0;
		this.working.Face = 0;
		this.sourceNote = " — from scratch";
		this.selected = null;
		this.status = "Started from scratch: kept the body armor and weapon the rig needs.";
		this.Edited(null, false);
	}

	// Token: 0x06002FFA RID: 12282 RVA: 0x00148920 File Offset: 0x00146B20
	private void SendItemSearch()
	{
		EquipItemSlot slot = this.AddSlots()[Mathf.Clamp(this.addSlotIndex, 0, this.AddSlots().Length - 1)];
		Game.Instance.aec.sendRequest(new RequestGetItemVisuals
		{
			Search = this.itemSearch.Trim(),
			Slot = (int)slot
		});
		this.StartLookup(UINPCColorEditor.Lookup.ItemSearch, "Searching items...");
	}

	// Token: 0x06002FFB RID: 12283 RVA: 0x00148984 File Offset: 0x00146B84
	private void SendRandomAdd(bool randomList)
	{
		EquipItemSlot[] array = this.AddSlots();
		EquipItemSlot equipItemSlot = array[Mathf.Clamp(this.addSlotIndex, 0, array.Length - 1)];
		this.randomAddSlot = equipItemSlot;
		Game.Instance.aec.sendRequest(new RequestGetItemVisuals
		{
			Random = true,
			Slots = Enumerable.Repeat<int>((int)equipItemSlot, randomList ? 10 : 1).ToList<int>(),
			MountableOnly = (!this.humanoid && equipItemSlot != EquipItemSlot.NpcEquip)
		});
		this.StartLookup(randomList ? UINPCColorEditor.Lookup.RandomList : UINPCColorEditor.Lookup.RandomAdd, "Rolling random " + ((equipItemSlot == EquipItemSlot.NpcEquip) ? "extra parts" : equipItemSlot.ToString()) + "...");
	}

	// Token: 0x06002FFC RID: 12284 RVA: 0x00148A38 File Offset: 0x00146C38
	private void SendTemplateSearch()
	{
		Game.Instance.aec.sendRequest(new RequestGetNpcTemplates
		{
			Search = this.templateSearch.Trim(),
			Prefab = !this.humanoid
		});
		this.StartLookup(UINPCColorEditor.Lookup.TemplateSearch, "Searching NPC templates...");
	}

	// Token: 0x06002FFD RID: 12285 RVA: 0x00148A85 File Offset: 0x00146C85
	private void SendTemplateVisual(int templateID)
	{
		Game.Instance.aec.sendRequest(new RequestGetNpcTemplateVisual
		{
			NpcID = templateID
		});
		this.StartLookup(UINPCColorEditor.Lookup.TemplateVisual, "Loading template " + templateID.ToString() + "...");
	}

	// Token: 0x06002FFE RID: 12286 RVA: 0x00148ABF File Offset: 0x00146CBF
	private void StartLookup(UINPCColorEditor.Lookup kind, string message)
	{
		this.lookup = kind;
		this.lookupSentTime = Time.unscaledTime;
		this.status = message;
	}

	// Token: 0x170004DB RID: 1243
	// (get) Token: 0x06002FFF RID: 12287 RVA: 0x00148ADA File Offset: 0x00146CDA
	public bool AwaitingLookup
	{
		get
		{
			return this.lookupPending;
		}
	}

	// Token: 0x06003000 RID: 12288 RVA: 0x00148AE4 File Offset: 0x00146CE4
	public void OnItemSearchResults(ResponseGetItemVisuals response)
	{
		ItemNameCache.Remember(response.Items);
		UINPCColorEditor.Lookup lookup = this.lookup;
		this.lookup = UINPCColorEditor.Lookup.None;
		if (lookup == UINPCColorEditor.Lookup.SpawnHumanoid)
		{
			List<Item> items = response.Items;
			this.SpawnHumanoid((items != null) ? items.FirstOrDefault<Item>() : null, response.Message);
			return;
		}
		if (lookup == UINPCColorEditor.Lookup.RandomSlot)
		{
			List<Item> items2 = response.Items;
			this.ApplyRandomSlotItem((items2 != null) ? items2.FirstOrDefault<Item>() : null, response.Message);
			return;
		}
		if (lookup == UINPCColorEditor.Lookup.RandomAdd)
		{
			List<Item> items3 = response.Items;
			Item item = (items3 != null) ? items3.FirstOrDefault<Item>() : null;
			if (item == null)
			{
				this.status = (response.Message ?? "No loadable item found for that slot.");
				return;
			}
			this.AddItem(item, this.randomAddSlot);
			return;
		}
		else
		{
			if (lookup == UINPCColorEditor.Lookup.RandomList)
			{
				this.itemResults = (from i in response.Items ?? new List<Item>()
				group i by i.ID into g
				select g.First<Item>()).ToList<Item>();
				this.resultScroll = Vector2.zero;
				this.status = (response.Message ?? (this.itemResults.Count.ToString() + " random item(s). Click one to add it."));
				return;
			}
			if (lookup == UINPCColorEditor.Lookup.RandomGear)
			{
				this.ApplyRandomGear(response.Items ?? new List<Item>());
				return;
			}
			this.itemResults = (response.Items ?? new List<Item>());
			this.resultScroll = Vector2.zero;
			this.status = (response.Message ?? (this.itemResults.Count.ToString() + " item(s) found."));
			return;
		}
	}

	// Token: 0x06003001 RID: 12289 RVA: 0x00148C9C File Offset: 0x00146E9C
	public void OnTemplateSearchResults(ResponseGetNpcTemplates response)
	{
		this.lookup = UINPCColorEditor.Lookup.None;
		this.templateResults = (response.Templates ?? new List<ComNpcTemplateSummary>());
		this.resultScroll = Vector2.zero;
		this.status = (response.Message ?? (this.templateResults.Count.ToString() + " template(s) found."));
	}

	// Token: 0x06003002 RID: 12290 RVA: 0x00148D00 File Offset: 0x00146F00
	public void OnTemplateVisual(ResponseGetNpcTemplateVisual response)
	{
		UINPCColorEditor.Lookup lookup = this.lookup;
		this.lookup = UINPCColorEditor.Lookup.None;
		if (response.Asset == null)
		{
			this.status = (response.Message ?? "Template not found.");
			return;
		}
		if (lookup == UINPCColorEditor.Lookup.SpawnPrefab)
		{
			this.SpawnLocal(response.Asset, "Preview: " + response.Name);
			this.sourceNote = string.Concat(new string[]
			{
				" — copy of ",
				response.Name,
				" (",
				response.NpcID.ToString(),
				")"
			});
			this.copiedFromNpcID = response.NpcID;
			return;
		}
		if (response.Asset.gender != "N" != this.humanoid || this.working == null)
		{
			this.status = "Template " + response.NpcID.ToString() + " is a different kind of NPC; can't preview it on this one.";
			return;
		}
		this.working = UINPCColorEditor.CloneAsset(response.Asset);
		this.sourceNote = string.Concat(new string[]
		{
			" — copy of ",
			response.Name,
			" (",
			response.NpcID.ToString(),
			")"
		});
		this.copiedFromNpcID = response.NpcID;
		this.ResetAdvanced();
		this.selected = null;
		this.status = string.Concat(new string[]
		{
			"Loaded ",
			response.Name,
			". Scale range ",
			response.SizeScaleMin.ToString("0.##"),
			"-",
			response.SizeScaleMax.ToString("0.##"),
			" (previewing the middle)."
		});
		this.orbit.Reframe(true);
		if (lookup == UINPCColorEditor.Lookup.RandomTemplate)
		{
			this.RandomizePrefabTint();
			this.status = string.Concat(new string[]
			{
				"Randomized: ",
				response.Name,
				" (",
				response.NpcID.ToString(),
				") with a random tint."
			});
		}
		this.Edited(null, false);
	}

	// Token: 0x06003003 RID: 12291 RVA: 0x00148F21 File Offset: 0x00147121
	private bool CanReplaceTarget()
	{
		if (this.npc != null && !this.localPreview && this.lastApplied != null)
		{
			this.status = "Revert or close the preview on this NPC first.";
			return false;
		}
		return true;
	}

	// Token: 0x06003004 RID: 12292 RVA: 0x00148F4C File Offset: 0x0014714C
	private void RequestSpawnHumanoid()
	{
		if (this.lookupPending || !this.CanReplaceTarget())
		{
			return;
		}
		Game.Instance.aec.sendRequest(new RequestGetItemVisuals
		{
			Search = 2.ToString()
		});
		this.StartLookup(UINPCColorEditor.Lookup.SpawnHumanoid, "Spawning a humanoid preview...");
	}

	// Token: 0x06003005 RID: 12293 RVA: 0x00148F9C File Offset: 0x0014719C
	private void RequestSpawnPrefab()
	{
		if (this.lookupPending || !this.CanReplaceTarget())
		{
			return;
		}
		Game.Instance.aec.sendRequest(new RequestGetNpcTemplateVisual
		{
			Random = true,
			Prefab = true
		});
		this.StartLookup(UINPCColorEditor.Lookup.SpawnPrefab, "Spawning a random prefab preview...");
	}

	// Token: 0x06003006 RID: 12294 RVA: 0x00148FE8 File Offset: 0x001471E8
	private void SpawnHumanoid(Item body, string message)
	{
		if (body == null || (body.EquipSlot != EquipItemSlot.Armor && body.EquipSlot != EquipItemSlot.Class))
		{
			this.status = (message ?? ("Item " + 2.ToString() + " isn't an Armor/Class item; can't build a humanoid preview."));
			return;
		}
		Entities instance = Entities.Instance;
		EntityAsset entityAsset;
		if (instance == null)
		{
			entityAsset = null;
		}
		else
		{
			Player me = instance.me;
			entityAsset = ((me != null) ? me.baseAsset : null);
		}
		EntityAsset entityAsset2 = entityAsset;
		EntityAsset entityAsset3 = new EntityAsset
		{
			gender = ((entityAsset2 != null && entityAsset2.gender == "F") ? "F" : "M"),
			ColorSkinA = ((entityAsset2 != null) ? entityAsset2.ColorSkinA : null),
			ColorSkinB = ((entityAsset2 != null) ? entityAsset2.ColorSkinB : null),
			ColorHair = ((entityAsset2 != null) ? entityAsset2.ColorHair : null),
			ColorEye = ((entityAsset2 != null) ? entityAsset2.ColorEye : null),
			ColorLip = ((entityAsset2 != null) ? entityAsset2.ColorLip : null),
			ColorBrow = ((entityAsset2 != null) ? entityAsset2.ColorBrow : null),
			Hair = ((entityAsset2 != null) ? entityAsset2.Hair : 0),
			Braid = ((entityAsset2 != null) ? entityAsset2.Braid : 0),
			Beard = ((entityAsset2 != null) ? entityAsset2.Beard : 0),
			Stache = ((entityAsset2 != null) ? entityAsset2.Stache : 0),
			Face = ((entityAsset2 != null) ? entityAsset2.Face : 0)
		};
		entityAsset3.equips[body.EquipSlot] = new EquipItem(body);
		this.SpawnLocal(entityAsset3, "Preview NPC");
	}

	// Token: 0x06003007 RID: 12295 RVA: 0x00149164 File Offset: 0x00147364
	private void SpawnLocal(EntityAsset asset, string name)
	{
		Entities instance = Entities.Instance;
		Player player = (instance != null) ? instance.me : null;
		if (player == null || Game.Instance == null)
		{
			this.status = "Can't spawn: no player.";
			return;
		}
		Vector3 a = player.rotation * Vector3.forward;
		Vector3 vector = player.position + a * 2.5f;
		EntityStats entityStats = new EntityStats();
		entityStats[Stat.Health] = 100f;
		entityStats[Stat.MaxHealth] = 100f;
		ComEntity comEntity = new ComEntity
		{
			type = Entity.Type.NPC,
			name = name,
			NPCID = asset.NPCID,
			Level = 1,
			baseAsset = asset,
			react = Entity.Reaction.Passive,
			areaID = player.areaID,
			cellID = player.cellID,
			posX = vector.x,
			posY = vector.y,
			posZ = vector.z,
			rotY = player.rotation.eulerAngles.y + 180f,
			statsBaseline = entityStats.GetValues(),
			statsCurrent = (float[])entityStats.GetValues().Clone(),
			ApopIDs = new List<int>(),
			AnimationOverrides = new Dictionary<string, string>(),
			questObjectiveItems = new Dictionary<int, List<int>>()
		};
		NPC npc = Game.Instance.SpawnLocalPreviewNPC(comEntity);
		if (npc == null)
		{
			this.status = "Can't spawn right now (the area isn't ready).";
			return;
		}
		this.SetTarget(npc, true);
		this.status = "Spawned a local preview NPC (only you can see it; removed when the editor closes).";
	}

	// Token: 0x06003008 RID: 12296 RVA: 0x001492E8 File Offset: 0x001474E8
	private void Randomize()
	{
		if (this.npc == null || this.working == null || this.lookupPending)
		{
			return;
		}
		if (!this.humanoid)
		{
			Game.Instance.aec.sendRequest(new RequestGetNpcTemplateVisual
			{
				Random = true,
				Prefab = true
			});
			this.StartLookup(UINPCColorEditor.Lookup.RandomTemplate, "Rolling a random prefab...");
			return;
		}
		this.working.gender = ((UINPCColorEditor.rng.Next(2) == 0) ? "M" : "F");
		this.working.Hair = UINPCColorEditor.RandomStyle(StylesUtil.HairStyles.Keys);
		this.working.Braid = ((UINPCColorEditor.rng.Next(3) == 0) ? UINPCColorEditor.RandomStyle(StylesUtil.BraidStyles.Keys) : 0);
		bool flag = this.working.gender == "M" && UINPCColorEditor.rng.Next(2) == 0;
		this.working.Beard = (flag ? UINPCColorEditor.RandomStyle(StylesUtil.BeardStyles.Keys) : 0);
		this.working.Stache = (flag ? UINPCColorEditor.RandomStyle(StylesUtil.StacheStyles.Keys) : 0);
		float x = UINPCColorEditor.RandomRange(0.02f, 0.1f);
		float num = UINPCColorEditor.RandomRange(0.2f, 0.6f);
		float num2 = UINPCColorEditor.RandomRange(0.35f, 0.95f);
		this.working.ColorSkinA = IMGUIColorPicker.HsvToHex(new Vector3(x, num, num2));
		this.working.ColorSkinB = IMGUIColorPicker.HsvToHex(new Vector3(x, Mathf.Min(1f, num + 0.1f), num2 * 0.75f));
		this.working.ColorHair = UINPCColorEditor.RandomColor();
		this.working.ColorBrow = IMGUIColorPicker.HsvToHex(Vector3.Scale(IMGUIColorPicker.HexToHsv(this.working.ColorHair), new Vector3(1f, 1f, 0.8f)));
		this.working.ColorEye = UINPCColorEditor.RandomColor();
		this.working.ColorLip = IMGUIColorPicker.HsvToHex(new Vector3((UINPCColorEditor.rng.Next(2) == 0) ? UINPCColorEditor.RandomRange(0.95f, 1f) : UINPCColorEditor.RandomRange(0f, 0.04f), UINPCColorEditor.RandomRange(0.3f, 0.7f), UINPCColorEditor.RandomRange(0.4f, 0.85f)));
		List<int> list = new List<int>
		{
			2
		};
		EquipItemSlot[] array = new EquipItemSlot[7];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.408B9C4EABA37683D9C0B5F33E2CC12BDD5F6B91308B4276DE8BCA2732798C6C).FieldHandle);
		foreach (EquipItemSlot item in array)
		{
			if (UINPCColorEditor.rng.Next(10) < 6)
			{
				list.Add((int)item);
			}
		}
		Game.Instance.aec.sendRequest(new RequestGetItemVisuals
		{
			Random = true,
			Slots = list
		});
		this.StartLookup(UINPCColorEditor.Lookup.RandomGear, "Rolling random gear...");
	}

	// Token: 0x06003009 RID: 12297 RVA: 0x001495C8 File Offset: 0x001477C8
	private void ApplyRandomGear(List<Item> items)
	{
		if (this.working == null)
		{
			return;
		}
		foreach (EquipItemSlot equipItemSlot in this.working.equips.Keys.ToList<EquipItemSlot>())
		{
			if (Array.IndexOf<EquipItemSlot>(UINPCColorEditor.HumanoidSlots, equipItemSlot) >= 0 && equipItemSlot != EquipItemSlot.Class)
			{
				this.working.equips.Remove(equipItemSlot);
			}
		}
		foreach (Item item in items)
		{
			this.working.equips[item.EquipSlot] = new EquipItem(item);
		}
		if (!this.HasRequiredBody(this.working) && this.original != null)
		{
			foreach (EquipItemSlot key in new EquipItemSlot[]
			{
				EquipItemSlot.Armor,
				EquipItemSlot.Class
			})
			{
				EquipItem value;
				if (this.original.equips.TryGetValue(key, out value))
				{
					this.working.equips[key] = value;
				}
			}
		}
		this.sourceNote = " — randomized";
		this.selected = null;
		this.status = "Randomized: " + items.Count.ToString() + " random item(s), new look and colors.";
		this.Edited(null, false);
	}

	// Token: 0x0600300A RID: 12298 RVA: 0x00149758 File Offset: 0x00147958
	private void RequestRandomItem(UINPCColorEditor.Section section)
	{
		if (this.lookupPending)
		{
			return;
		}
		EquipItemSlot equipItemSlot = (section.Kind == UINPCColorEditor.SectionKind.NpcEquip) ? EquipItemSlot.NpcEquip : section.Slot;
		this.randomTarget = section;
		Game.Instance.aec.sendRequest(new RequestGetItemVisuals
		{
			Random = true,
			Slots = new List<int>
			{
				(int)equipItemSlot
			},
			MountableOnly = (!this.humanoid && section.Kind == UINPCColorEditor.SectionKind.Equip)
		});
		this.StartLookup(UINPCColorEditor.Lookup.RandomSlot, "Rolling a random " + ((equipItemSlot == EquipItemSlot.NpcEquip) ? "extra part" : equipItemSlot.ToString()) + "...");
	}

	// Token: 0x0600300B RID: 12299 RVA: 0x00149800 File Offset: 0x00147A00
	private void ApplyRandomSlotItem(Item item, string message)
	{
		if (item == null || this.working == null)
		{
			this.status = (message ?? "No loadable item found for that slot.");
			return;
		}
		if (this.randomTarget.Kind == UINPCColorEditor.SectionKind.NpcEquip)
		{
			if (this.WorkingNpcEquip(this.randomTarget.Index) == null)
			{
				return;
			}
			this.working.npcEquips[this.randomTarget.Index] = new EquipItem(item);
		}
		else
		{
			this.working.equips[this.randomTarget.Slot] = new EquipItem(item);
		}
		this.requestedSection = new UINPCColorEditor.Section?(this.randomTarget);
		this.status = string.Concat(new string[]
		{
			"Random ",
			(this.randomTarget.Kind == UINPCColorEditor.SectionKind.NpcEquip) ? "extra part" : this.randomTarget.Slot.ToString(),
			": ",
			item.Name,
			" (",
			item.ID.ToString(),
			")."
		});
		this.Edited(null, false);
	}

	// Token: 0x0600300C RID: 12300 RVA: 0x0014992C File Offset: 0x00147B2C
	private void RandomizeSelectedColors()
	{
		for (int i = 0; i < this.hex.Length; i++)
		{
			this.hex[i] = UINPCColorEditor.RandomColor();
			this.hsv[i] = IMGUIColorPicker.HexToHsv(this.hex[i]);
			this.OnChannelEdited(i);
		}
		GUIUtility.keyboardControl = 0;
		this.status = "Random colors.";
	}

	// Token: 0x0600300D RID: 12301 RVA: 0x0014998A File Offset: 0x00147B8A
	private void RandomizePrefabTint()
	{
		this.working.ColorR = UINPCColorEditor.RandomColor();
		this.working.ColorG = UINPCColorEditor.RandomColor();
		this.working.ColorB = UINPCColorEditor.RandomColor();
	}

	// Token: 0x0600300E RID: 12302 RVA: 0x001499BC File Offset: 0x00147BBC
	private static int RandomStyle(IEnumerable<int> ids)
	{
		List<int> list = (from i in ids
		where i != 0
		select i).ToList<int>();
		if (list.Count != 0)
		{
			return list[UINPCColorEditor.rng.Next(list.Count)];
		}
		return 0;
	}

	// Token: 0x0600300F RID: 12303 RVA: 0x00149A14 File Offset: 0x00147C14
	private static float RandomRange(float min, float max)
	{
		return min + (float)UINPCColorEditor.rng.NextDouble() * (max - min);
	}

	// Token: 0x06003010 RID: 12304 RVA: 0x00149A27 File Offset: 0x00147C27
	private static string RandomColor()
	{
		return IMGUIColorPicker.HsvToHex(new Vector3((float)UINPCColorEditor.rng.NextDouble(), UINPCColorEditor.RandomRange(0.25f, 0.95f), UINPCColorEditor.RandomRange(0.25f, 0.95f)));
	}

	// Token: 0x06003011 RID: 12305 RVA: 0x00149A5C File Offset: 0x00147C5C
	private EquipItemSlot[] AddSlots()
	{
		if (!this.humanoid)
		{
			return UINPCColorEditor.PrefabSlots.Concat(new EquipItemSlot[]
			{
				EquipItemSlot.NpcEquip
			}).ToArray<EquipItemSlot>();
		}
		return UINPCColorEditor.HumanoidSlots;
	}

	// Token: 0x06003012 RID: 12306 RVA: 0x00149A88 File Offset: 0x00147C88
	private void LateUpdate()
	{
		NPC npc = this.TargetLost ? null : this.npc;
		if (npc != null && this.orbitEnabled && !this.requestClose)
		{
			this.orbit.Begin();
		}
		else
		{
			this.orbit.End();
		}
		Vector2 vector = new Vector2(Input.mousePosition.x, (float)Screen.height - Input.mousePosition.y);
		this.orbit.Tick(npc, this.windowRect.Contains(vector) || this.picker.PopupContains(vector) || UIItemPreviewWindow.ContainsScreenPoint(vector));
		this.lighting.Tick((npc != null && npc.assetController != null) ? npc.assetController.currentAsset : null);
		this.bounds.Tick((npc != null && npc.assetController != null) ? npc.assetController.currentAsset : null);
	}

	// Token: 0x06003013 RID: 12307 RVA: 0x00149B7C File Offset: 0x00147D7C
	private void Update()
	{
		if (this.requestClose)
		{
			this.HandleClose();
			return;
		}
		if (this.TargetLost)
		{
			if (this.npc != null)
			{
				NPCAssetPreloader.ColorPreviewEntities.Remove(this.npc);
				this.npc = null;
				this.status = "Target NPC is gone (despawned or respawned). Target an NPC and press Use Target.";
			}
		}
		else if (this.lastApplied != null && this.npc.baseAsset != this.lastApplied)
		{
			this.ResetToServerAsset();
			this.status = "Server asset update replaced the preview.";
		}
		if (this.saving && Time.unscaledTime - this.saveSentTime > 15f)
		{
			this.saving = false;
			this.status = "No response from the server. It may be running a build without NPC saving, or rejected the request. Most likely nothing was saved.";
		}
		if (this.lookupPending && Time.unscaledTime - this.lookupSentTime > 10f)
		{
			this.lookup = UINPCColorEditor.Lookup.None;
			this.status = "No response from the server; it may be running a build without these lookups.";
		}
		if (this.pendingUiAction != null)
		{
			Action action = this.pendingUiAction;
			this.pendingUiAction = null;
			action();
		}
		this.assets.Tick();
		ItemNameCache.Tick();
		if (this.outfitRefreshAt >= 0f && Time.unscaledTime >= this.outfitRefreshAt)
		{
			this.outfitRefreshAt = -1f;
			if (UIItemPreviewWindow.IsOpen && UIItemPreviewWindow.Owner == this)
			{
				this.ShowOutfit(true);
			}
		}
		if (this.requestRetarget)
		{
			this.requestRetarget = false;
			Entities instance = Entities.Instance;
			object obj;
			if (instance == null)
			{
				obj = null;
			}
			else
			{
				Player me = instance.me;
				obj = ((me != null) ? me.Target : null);
			}
			NPC npc = obj as NPC;
			if (npc == null)
			{
				this.status = "Target an NPC first.";
			}
			else if (npc != this.npc)
			{
				if (this.npc != null && !this.localPreview && this.lastApplied != null)
				{
					this.status = "Revert or close before switching NPCs.";
				}
				else
				{
					this.SetTarget(npc, false);
				}
			}
		}
		if (this.requestedSection != null)
		{
			this.Select(this.requestedSection.Value);
			this.requestedSection = null;
		}
		if (this.npc == null)
		{
			return;
		}
		if (this.pendingRevert)
		{
			this.TryApply(true);
			return;
		}
		if (this.pendingApply && Time.unscaledTime - this.lastEditTime >= (this.humanoid ? 0.15f : 0.3f))
		{
			this.TryApply(false);
		}
	}

	// Token: 0x06003014 RID: 12308 RVA: 0x00149DA8 File Offset: 0x00147FA8
	private void HandleClose()
	{
		if (this.localPreview)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		if (!this.TargetLost && (this.lastApplied != null || this.pendingApply) && !this.revertedOnClose)
		{
			this.pendingRevert = true;
			if (!this.TryApply(true))
			{
				return;
			}
			this.revertedOnClose = true;
		}
		AssetController assetController = (this.npc != null) ? this.npc.assetController : null;
		if (this.closeWaitFrames < 1 || (assetController != null && !assetController.IsAssetLoadComplete))
		{
			this.closeWaitFrames++;
			return;
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06003015 RID: 12309 RVA: 0x00149E4C File Offset: 0x0014804C
	private bool TryApplyFast(EquipItemSlot slot)
	{
		if (!this.humanoid || this.pendingApply || this.npc == null || this.npc.overrideAsset != null || this.working == null)
		{
			return false;
		}
		PlayerAssetController playerAssetController = this.npc.playerAssetController;
		EquipItem equipItem = this.WorkingEquip(slot);
		if (playerAssetController == null || equipItem == null || !playerAssetController.TryPreviewAttachedEquipColors(slot, equipItem))
		{
			return false;
		}
		EntityAsset entityAsset = UINPCColorEditor.CloneAsset(this.working);
		this.npc.baseAsset = entityAsset;
		playerAssetController.Init(entityAsset, this.npc);
		this.lastApplied = entityAsset;
		return true;
	}

	// Token: 0x06003016 RID: 12310 RVA: 0x00149EE4 File Offset: 0x001480E4
	private bool TryApply(bool revert)
	{
		if (this.npc == null || this.original == null)
		{
			this.pendingApply = (this.pendingRevert = false);
			return true;
		}
		if (this.npc.overrideAsset != null)
		{
			this.status = "Can't preview while this NPC has an override asset.";
			this.pendingApply = (this.pendingRevert = false);
			return true;
		}
		AssetController assetController = this.npc.assetController;
		if (assetController == null || !assetController.IsAssetLoadComplete)
		{
			return false;
		}
		if (revert)
		{
			this.working = UINPCColorEditor.CloneAsset(this.original);
			this.sourceNote = "";
			this.copiedFromNpcID = 0;
			this.ResetAdvanced();
		}
		if (!this.HasRequiredBody(this.working))
		{
			this.status = "Not applied: a humanoid NPC needs an Armor or Class item. Add one back.";
			this.pendingApply = (this.pendingRevert = false);
			return true;
		}
		EntityAsset entityAsset = UINPCColorEditor.CloneAsset(this.working);
		this.lastApplied = entityAsset;
		if (!revert && !this.pendingNonScale && !this.humanoid && assetController.currentAsset != null)
		{
			this.npc.baseAsset = entityAsset;
			assetController.Init(entityAsset, this.npc);
			assetController.currentAsset.transform.localScale = Vector3.one * entityAsset.ScaleFactor;
			this.pendingApply = false;
			return true;
		}
		this.npc.UpdateAsset(entityAsset);
		this.lastApplied = this.npc.baseAsset;
		this.pendingApply = false;
		this.pendingNonScale = false;
		if (revert)
		{
			this.pendingRevert = false;
			this.selected = null;
			this.status = "Reverted.";
		}
		return true;
	}

	// Token: 0x06003017 RID: 12311 RVA: 0x0014A078 File Offset: 0x00148278
	private bool BodyEdited()
	{
		return this.BodyFields.Any((UINPCColorEditor.BodyField f) => IMGUIColorPicker.NormalizeHex(f.Get(this.working)) != IMGUIColorPicker.NormalizeHex(f.Get(this.original))) || this.working.Hair != this.original.Hair || this.working.Braid != this.original.Braid || this.working.Beard != this.original.Beard || this.working.Stache != this.original.Stache || this.working.Face != this.original.Face || this.working.gender != this.original.gender || !Mathf.Approximately(this.working.ScaleFactor, this.original.ScaleFactor) || this.working.prefab != this.original.prefab;
	}

	// Token: 0x06003018 RID: 12312 RVA: 0x0014A17C File Offset: 0x0014837C
	private bool EquipEdited(EquipItemSlot slot)
	{
		EquipItem a;
		this.original.equips.TryGetValue(slot, out a);
		return !UINPCColorEditor.SameEquip(a, this.WorkingEquip(slot));
	}

	// Token: 0x06003019 RID: 12313 RVA: 0x0014A1B0 File Offset: 0x001483B0
	private static bool SameEquip(EquipItem a, EquipItem b)
	{
		if (a == null || b == null)
		{
			return a == b;
		}
		return a.ID == b.ID && a.IsRaw == b.IsRaw && a.BlendModeR == b.BlendModeR && a.BlendModeG == b.BlendModeG && a.BlendModeB == b.BlendModeB && IMGUIColorPicker.NormalizeHex(a.ColorR) == IMGUIColorPicker.NormalizeHex(b.ColorR) && IMGUIColorPicker.NormalizeHex(a.ColorG) == IMGUIColorPicker.NormalizeHex(b.ColorG) && IMGUIColorPicker.NormalizeHex(a.ColorB) == IMGUIColorPicker.NormalizeHex(b.ColorB);
	}

	// Token: 0x0600301A RID: 12314 RVA: 0x0014A26B File Offset: 0x0014846B
	private void Awake()
	{
		this.assets.OnRejected = delegate(string message)
		{
			this.status = message;
		};
	}

	// Token: 0x0600301B RID: 12315 RVA: 0x0014A284 File Offset: 0x00148484
	private void ResetAdvanced()
	{
		this.pickedBundleID = null;
		this.pickedPrefab = false;
		ContentAssetPicker contentAssetPicker = this.assets;
		EntityAsset entityAsset = this.working;
		contentAssetPicker.SetCurrent((entityAsset != null) ? entityAsset.bundle : null);
	}

	// Token: 0x170004DC RID: 1244
	// (get) Token: 0x0600301C RID: 12316 RVA: 0x0014A2B6 File Offset: 0x001484B6
	private bool CanOverwrite
	{
		get
		{
			return this.npc != null && !this.localPreview && this.original != null && this.original.NPCID > 0;
		}
	}

	// Token: 0x0600301D RID: 12317 RVA: 0x0014A2E0 File Offset: 0x001484E0
	private void SendSave(bool asNew)
	{
		this.saveMode = UINPCColorEditor.SaveMode.None;
		if (this.working == null || this.saving)
		{
			return;
		}
		int num = 0;
		string text = this.newNpcName.Trim();
		if (asNew)
		{
			this.saveAsNewError = "";
			if (text.Length == 0 || text.Length > 50)
			{
				this.saveAsNewError = "New NPC name must be 1-" + 50.ToString() + " characters.";
			}
			else if (this.statsSourceText.Trim().Length > 0 && (!int.TryParse(this.statsSourceText.Trim(), out num) || num <= 0))
			{
				this.saveAsNewError = "Stats from must be an NPC ID, or blank for default stats.";
			}
			if (this.saveAsNewError.Length > 0)
			{
				this.status = this.saveAsNewError;
				this.saveMode = UINPCColorEditor.SaveMode.SaveAsNew;
				return;
			}
		}
		else if (!this.CanOverwrite)
		{
			return;
		}
		RequestSaveNpcAppearance requestSaveNpcAppearance = new RequestSaveNpcAppearance();
		requestSaveNpcAppearance.NpcID = (asNew ? 0 : this.original.NPCID);
		requestSaveNpcAppearance.AsNew = asNew;
		requestSaveNpcAppearance.NewName = (asNew ? text : null);
		requestSaveNpcAppearance.SourceNpcID = num;
		requestSaveNpcAppearance.CopiedFromNpcID = this.copiedFromNpcID;
		requestSaveNpcAppearance.Gender = (this.humanoid ? ((this.working.gender == "F") ? "F" : "M") : "N");
		requestSaveNpcAppearance.ColorR = UINPCColorEditor.SaveColor(this.working.ColorR);
		requestSaveNpcAppearance.ColorG = UINPCColorEditor.SaveColor(this.working.ColorG);
		requestSaveNpcAppearance.ColorB = UINPCColorEditor.SaveColor(this.working.ColorB);
		requestSaveNpcAppearance.SkinA = UINPCColorEditor.SaveColor(this.working.ColorSkinA);
		requestSaveNpcAppearance.SkinB = UINPCColorEditor.SaveColor(this.working.ColorSkinB);
		requestSaveNpcAppearance.Hair = UINPCColorEditor.SaveColor(this.working.ColorHair);
		requestSaveNpcAppearance.Eye = UINPCColorEditor.SaveColor(this.working.ColorEye);
		requestSaveNpcAppearance.Lip = UINPCColorEditor.SaveColor(this.working.ColorLip);
		requestSaveNpcAppearance.Brow = UINPCColorEditor.SaveColor(this.working.ColorBrow);
		requestSaveNpcAppearance.HairStyle = this.working.Hair;
		requestSaveNpcAppearance.Braid = this.working.Braid;
		requestSaveNpcAppearance.Stache = this.working.Stache;
		requestSaveNpcAppearance.Beard = this.working.Beard;
		requestSaveNpcAppearance.Face = this.working.Face;
		requestSaveNpcAppearance.Scale = this.working.ScaleFactor;
		requestSaveNpcAppearance.Equips = (from e in this.working.equips.Values.Concat(this.working.npcEquips ?? new List<EquipItem>())
		where e != null
		select new ComNpcEquipColors
		{
			ItemID = e.ID,
			ColorR = UINPCColorEditor.SaveColor(e.ColorR),
			ColorG = UINPCColorEditor.SaveColor(e.ColorG),
			ColorB = UINPCColorEditor.SaveColor(e.ColorB),
			BlendModeR = new byte?(e.BlendModeR),
			BlendModeG = new byte?(e.BlendModeG),
			BlendModeB = new byte?(e.BlendModeB)
		}).ToList<ComNpcEquipColors>();
		RequestSaveNpcAppearance requestSaveNpcAppearance2 = requestSaveNpcAppearance;
		if (!this.humanoid)
		{
			requestSaveNpcAppearance2.AssetBundleID = this.pickedBundleID;
			requestSaveNpcAppearance2.AssetName = (this.pickedPrefab ? this.working.prefab : null);
		}
		Game.Instance.aec.sendRequest(requestSaveNpcAppearance2);
		this.saving = true;
		this.saveSentTime = Time.unscaledTime;
		this.status = (asNew ? "Saving as a new NPC..." : ("Saving NPC " + this.original.NPCID.ToString() + "..."));
	}

	// Token: 0x0600301E RID: 12318 RVA: 0x0014A660 File Offset: 0x00148860
	private static string SaveColor(string value)
	{
		string text = IMGUIColorPicker.NormalizeHex(value);
		if (!IMGUIColorPicker.IsValidHex(text))
		{
			return null;
		}
		return text;
	}

	// Token: 0x0600301F RID: 12319 RVA: 0x0014A67F File Offset: 0x0014887F
	public static void OnSaveResponse(ResponseSaveNpcAppearance response)
	{
		if (UINPCColorEditor.Instance == null)
		{
			Chat.Notify(response.Message, "[FFB71C]", Chat.FilterType.Notification);
			return;
		}
		UINPCColorEditor.Instance.saving = false;
		UINPCColorEditor.Instance.status = response.Message;
	}

	// Token: 0x06003020 RID: 12320 RVA: 0x0014A6BC File Offset: 0x001488BC
	private void DrawSaveSection()
	{
		GUILayout.Space(8f);
		GUILayout.Label("Save to database", Array.Empty<GUILayoutOption>());
		GUI.enabled = !this.saving;
		UINPCColorEditor.SaveMode saveMode = this.saveMode;
		if (saveMode != UINPCColorEditor.SaveMode.ConfirmOverwrite)
		{
			if (saveMode != UINPCColorEditor.SaveMode.SaveAsNew)
			{
				GUILayout.Label(this.localPreview ? "A local preview can only be saved as a new NPC." : "Saves colors, styles, scale (min = max) and equipment.", this.warnStyle, Array.Empty<GUILayoutOption>());
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				GUI.enabled = (!this.saving && this.CanOverwrite);
				if (GUILayout.Button(IMGUIColorPicker.Tip("Save", "Overwrite this NPC in the database; changes every spawn of it"), Array.Empty<GUILayoutOption>()))
				{
					this.pendingUiAction = delegate()
					{
						this.saveMode = UINPCColorEditor.SaveMode.ConfirmOverwrite;
					};
				}
				GUI.enabled = !this.saving;
				if (GUILayout.Button(IMGUIColorPicker.Tip("Save as New", "Create a new NPC with this look"), Array.Empty<GUILayoutOption>()))
				{
					this.pendingUiAction = delegate()
					{
						string text = (this.npc != null) ? this.npc.name.Replace("Preview: ", "").Replace("Preview NPC", "New NPC") : "New NPC";
						this.newNpcName = ((text.Length + 7 <= 50) ? (text + " (Copy)") : text.Substring(0, Math.Min(text.Length, 50)));
						int num = (this.original != null && this.original.NPCID > 0) ? this.original.NPCID : this.copiedFromNpcID;
						this.statsSourceText = ((num > 0) ? num.ToString() : "");
						this.saveAsNewError = "";
						this.saveMode = UINPCColorEditor.SaveMode.SaveAsNew;
					};
				}
				GUILayout.EndHorizontal();
				GUILayout.Label("", Array.Empty<GUILayoutOption>());
			}
			else
			{
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				GUILayout.Label("Name", new GUILayoutOption[]
				{
					GUILayout.Width(70f)
				});
				this.newNpcName = GUILayout.TextField(this.newNpcName, 50, Array.Empty<GUILayoutOption>());
				GUILayout.EndHorizontal();
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				if (GUILayout.Button("Create NPC", Array.Empty<GUILayoutOption>()))
				{
					this.pendingUiAction = delegate()
					{
						this.SendSave(true);
					};
				}
				if (GUILayout.Button("Cancel", Array.Empty<GUILayoutOption>()))
				{
					this.pendingUiAction = delegate()
					{
						this.saveMode = UINPCColorEditor.SaveMode.None;
					};
				}
				GUILayout.EndHorizontal();
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				GUILayout.Label(IMGUIColorPicker.Tip("Stats from", "Copy stats, reaction, sounds and dialogue from this NPC ID. Blank = default stats (level 1, friendly)"), new GUILayoutOption[]
				{
					GUILayout.Width(70f)
				});
				this.statsSourceText = GUILayout.TextField(this.statsSourceText, 10, new GUILayoutOption[]
				{
					GUILayout.Width(80f)
				});
				GUILayout.Label("NPC ID, optional (blank = default stats)", Array.Empty<GUILayoutOption>());
				GUILayout.EndHorizontal();
				GUILayout.Label(this.saveAsNewError, this.warnStyle, Array.Empty<GUILayoutOption>());
			}
		}
		else
		{
			GUILayout.Label(string.Concat(new string[]
			{
				"Overwrite NPC ",
				this.original.NPCID.ToString(),
				" (",
				(this.npc != null) ? this.npc.name : "",
				") for every spawn of it?"
			}), this.warnStyle, Array.Empty<GUILayoutOption>());
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			if (GUILayout.Button("Yes, overwrite", Array.Empty<GUILayoutOption>()))
			{
				this.pendingUiAction = delegate()
				{
					this.SendSave(false);
				};
			}
			if (GUILayout.Button("Cancel", Array.Empty<GUILayoutOption>()))
			{
				this.pendingUiAction = delegate()
				{
					this.saveMode = UINPCColorEditor.SaveMode.None;
				};
			}
			GUILayout.EndHorizontal();
			GUILayout.Label("", Array.Empty<GUILayoutOption>());
		}
		GUI.enabled = true;
	}

	// Token: 0x06003021 RID: 12321 RVA: 0x0014A9B8 File Offset: 0x00148BB8
	private bool ListRow(string label, bool isSelected, bool edited)
	{
		Color backgroundColor = GUI.backgroundColor;
		if (edited)
		{
			GUI.backgroundColor = UINPCColorEditor.EditedTint;
		}
		bool result = GUILayout.Button(label + (edited ? " *" : ""), isSelected ? this.rowSelStyle : (edited ? this.rowEditedStyle : this.rowStyle), Array.Empty<GUILayoutOption>());
		GUI.backgroundColor = backgroundColor;
		return result;
	}

	// Token: 0x06003022 RID: 12322 RVA: 0x0014AA1C File Offset: 0x00148C1C
	private void EnsureStyles()
	{
		GUI.skin.settings.cursorColor = Color.white;
		if (this.windowStyle != null)
		{
			return;
		}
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
		this.rowEditedStyle = new GUIStyle(this.rowStyle);
		this.rowEditedStyle.normal.textColor = (this.rowEditedStyle.hover.textColor = (this.rowEditedStyle.active.textColor = UINPCColorEditor.EditedTextColor));
		this.warnStyle = new GUIStyle(GUI.skin.label)
		{
			wordWrap = true
		};
		this.warnStyle.normal.textColor = new Color(1f, 0.75f, 0.3f);
		this.warnInlineStyle = new GUIStyle(this.warnStyle)
		{
			wordWrap = false
		};
	}

	// Token: 0x06003023 RID: 12323 RVA: 0x0014ABD8 File Offset: 0x00148DD8
	private void OnGUI()
	{
		this.EnsureStyles();
		this.windowRect.height = Mathf.Clamp((float)Screen.height - this.windowRect.y - 10f, 260f, 820f);
		this.windowRect = GUI.Window(1835267, this.windowRect, new GUI.WindowFunction(this.DrawWindow), "NPC Appearance Editor", this.windowStyle);
		this.picker.DrawPopup(1835283, this.windowRect, this.windowStyle);
		UICamera.externalUIBlock = (this.windowRect.Contains(Event.current.mousePosition) || this.picker.PopupContains(Event.current.mousePosition) || UIItemPreviewWindow.ContainsScreenPoint(Event.current.mousePosition));
		UICamera.externalInputFocus = (GUIUtility.keyboardControl != 0);
	}

	// Token: 0x06003024 RID: 12324 RVA: 0x0014ACB8 File Offset: 0x00148EB8
	private void DrawWindow(int id)
	{
		if (Event.current.type == EventType.MouseDown)
		{
			this.lastDownButton = Event.current.button;
		}
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUI.enabled = (this.npc != null && (this.lastApplied != null || this.pendingApply));
		if (GUILayout.Button(IMGUIColorPicker.Tip("Revert All", "Undo every change back to the NPC's original look"), Array.Empty<GUILayoutOption>()))
		{
			this.pendingUiAction = delegate()
			{
				this.pendingRevert = true;
			};
		}
		GUI.enabled = true;
		if (GUILayout.Button(IMGUIColorPicker.Tip("Use Target", "Edit the NPC you have targeted"), Array.Empty<GUILayoutOption>()))
		{
			this.pendingUiAction = delegate()
			{
				this.requestRetarget = true;
			};
		}
		if (GUILayout.Button(IMGUIColorPicker.Tip("Close (reverts)", "Close the editor and undo unsaved preview changes"), Array.Empty<GUILayoutOption>()))
		{
			this.pendingUiAction = delegate()
			{
				this.requestClose = true;
			};
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUI.enabled = !this.lookupPending;
		if (GUILayout.Button(IMGUIColorPicker.Tip("Spawn Humanoid", "Spawn a local preview humanoid at your position (only you see it)"), Array.Empty<GUILayoutOption>()))
		{
			this.pendingUiAction = new Action(this.RequestSpawnHumanoid);
		}
		if (GUILayout.Button(IMGUIColorPicker.Tip("Spawn Prefab", "Spawn a local preview of a random prefab NPC at your position (only you see it)"), Array.Empty<GUILayoutOption>()))
		{
			this.pendingUiAction = new Action(this.RequestSpawnPrefab);
		}
		GUI.enabled = (!this.lookupPending && this.npc != null);
		if (GUILayout.Button(IMGUIColorPicker.Tip("Randomize", "Randomize the whole look: colors, styles and gear"), Array.Empty<GUILayoutOption>()))
		{
			this.pendingUiAction = new Action(this.Randomize);
		}
		GUI.enabled = true;
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		this.orbitEnabled = GUILayout.Toggle(this.orbitEnabled, IMGUIColorPicker.Tip(" Orbit cam", "Take over the camera to orbit the preview (press ? for the controls)"), Array.Empty<GUILayoutOption>());
		this.orbit.AutoSpin = GUILayout.Toggle(this.orbit.AutoSpin, IMGUIColorPicker.Tip(" Auto-spin", "Slowly orbit the camera on its own"), Array.Empty<GUILayoutOption>());
		if (GUILayout.Button(IMGUIColorPicker.Tip("Reset view", "Re-center the camera and reset the spin"), Array.Empty<GUILayoutOption>()))
		{
			this.orbit.Reframe(false);
			this.orbit.ModelSpin = 0f;
		}
		if (GUILayout.Button(IMGUIColorPicker.Tip("?", this.showOrbitHelp ? "Hide the camera controls" : "Show the camera controls"), new GUILayoutOption[]
		{
			GUILayout.Width(24f)
		}))
		{
			this.pendingUiAction = delegate()
			{
				this.showOrbitHelp = !this.showOrbitHelp;
			};
		}
		GUILayout.EndHorizontal();
		if (this.showOrbitHelp)
		{
			GUILayout.Label("<b>Orbit cam</b> (mouse outside the editor window)\nLeft-drag: turn around the character\nRight-drag: orbit all the way around (over the top and underneath)\nScroll: zoom in / out\nMiddle-drag: move the view up / down\nAuto-spin: orbit slowly on its own\nSpin slider: turn the character itself (preview only)\nReset view: re-center the camera and spin\nUntick Orbit cam to get the normal game camera back.", IMGUIColorPicker.HelpBoxStyle, Array.Empty<GUILayoutOption>());
		}
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label(IMGUIColorPicker.Tip("Spin NPC", "Turn the character itself (preview only, not saved)"), new GUILayoutOption[]
		{
			GUILayout.Width(70f)
		});
		this.orbit.ModelSpin = GUILayout.HorizontalSlider(this.orbit.ModelSpin, -180f, 180f, Array.Empty<GUILayoutOption>());
		GUILayout.Label(Mathf.RoundToInt(this.orbit.ModelSpin).ToString() + "°", new GUILayoutOption[]
		{
			GUILayout.Width(40f)
		});
		GUILayout.EndHorizontal();
		this.lighting.Unlit = GUILayout.Toggle(this.lighting.Unlit, IMGUIColorPicker.Tip(" No lighting", "Render the NPC without scene lighting"), Array.Empty<GUILayoutOption>());
		GUILayout.Label(this.NpcLabel, Array.Empty<GUILayoutOption>());
		GUILayout.Label(this.status, this.warnStyle, Array.Empty<GUILayoutOption>());
		this.contentScroll = GUILayout.BeginScrollView(this.contentScroll, Array.Empty<GUILayoutOption>());
		if (this.npc != null && this.working != null)
		{
			this.DrawSectionList();
			GUILayout.Space(6f);
			if (this.selected != null)
			{
				this.DrawSection(this.selected.Value);
			}
			else
			{
				GUILayout.Label("Select a part above, or add one.", Array.Empty<GUILayoutOption>());
			}
			this.DrawSaveSection();
		}
		GUILayout.EndScrollView();
		IMGUIColorPicker.DrawTooltip(this.windowRect);
		GUI.DragWindow(new Rect(0f, 0f, 10000f, 20f));
		IMGUIColorPicker.DropFocusOnLayoutChange(ref this.lastControlCount);
	}

	// Token: 0x06003025 RID: 12325 RVA: 0x0014B0F4 File Offset: 0x001492F4
	private void DrawSectionList()
	{
		GUILayout.Label("Parts", Array.Empty<GUILayoutOption>());
		this.listScroll = GUILayout.BeginScrollView(this.listScroll, new GUILayoutOption[]
		{
			GUILayout.Height(170f)
		});
		this.SectionRow(new UINPCColorEditor.Section
		{
			Kind = UINPCColorEditor.SectionKind.Body
		}, "Body" + (this.humanoid ? " (colors, styles, scale)" : " (tint, skin, scale)"), this.BodyEdited());
		foreach (EquipItemSlot slot in (from s in this.working.equips.Keys
		where Array.IndexOf<EquipItemSlot>(this.Slots, s) >= 0
		orderby s.ToString()
		select s).ToList<EquipItemSlot>())
		{
			EquipItem equipItem = this.WorkingEquip(slot);
			if (equipItem != null)
			{
				this.SectionRow(new UINPCColorEditor.Section
				{
					Kind = UINPCColorEditor.SectionKind.Equip,
					Slot = slot
				}, string.Concat(new string[]
				{
					slot.ToString(),
					": ",
					UINPCColorEditor.ItemName(equipItem.ID),
					" (",
					equipItem.ID.ToString(),
					")"
				}), this.EquipEdited(slot));
			}
		}
		if (!this.humanoid && this.working.npcEquips != null)
		{
			for (int i = 0; i < this.working.npcEquips.Count; i++)
			{
				EquipItem equipItem2 = this.working.npcEquips[i];
				if (equipItem2 != null)
				{
					bool edited = this.original.npcEquips == null || i >= this.original.npcEquips.Count || !UINPCColorEditor.SameEquip(equipItem2, this.original.npcEquips[i]);
					this.SectionRow(new UINPCColorEditor.Section
					{
						Kind = UINPCColorEditor.SectionKind.NpcEquip,
						Index = i
					}, "Extra " + (i + 1).ToString() + ": " + (equipItem2.AssetName ?? UINPCColorEditor.ItemName(equipItem2.ID)), edited);
				}
			}
		}
		this.SectionRow(new UINPCColorEditor.Section
		{
			Kind = UINPCColorEditor.SectionKind.AddEquip
		}, "+ Add / swap item...", false);
		this.SectionRow(new UINPCColorEditor.Section
		{
			Kind = UINPCColorEditor.SectionKind.Template
		}, this.humanoid ? "+ Copy from template / start from scratch..." : "+ Copy from prefab template...", false);
		GUILayout.EndScrollView();
	}

	// Token: 0x06003026 RID: 12326 RVA: 0x0014B3BC File Offset: 0x001495BC
	private void SectionRow(UINPCColorEditor.Section section, string label, bool edited)
	{
		bool isSelected = this.selected != null && UINPCColorEditor.SameSection(this.selected.Value, section);
		if (!this.ListRow(label, isSelected, edited))
		{
			return;
		}
		if (this.lastDownButton == 1)
		{
			this.ToggleInPreview(section);
			return;
		}
		if (this.lastDownButton == 0)
		{
			this.requestedSection = new UINPCColorEditor.Section?(section);
		}
	}

	// Token: 0x06003027 RID: 12327 RVA: 0x0014B41C File Offset: 0x0014961C
	private void ToggleInPreview(UINPCColorEditor.Section section)
	{
		if ((section.Kind != UINPCColorEditor.SectionKind.Equip && section.Kind != UINPCColorEditor.SectionKind.NpcEquip) || this.working == null)
		{
			return;
		}
		if (!UIItemPreviewWindow.IsOpen || UIItemPreviewWindow.Owner != this)
		{
			this.outfit.Clear();
		}
		bool flag = this.outfit.Count == 0 || !UIItemPreviewWindow.IsOpen;
		int num = this.outfit.FindIndex((UINPCColorEditor.Section s) => UINPCColorEditor.SameSection(s, section));
		if (num >= 0)
		{
			this.outfit.RemoveAt(num);
		}
		else
		{
			if (section.Kind == UINPCColorEditor.SectionKind.Equip)
			{
				bool weapon = UINPCColorEditor.IsWeaponKey(section.Slot);
				this.outfit.RemoveAll((UINPCColorEditor.Section s) => s.Kind == UINPCColorEditor.SectionKind.Equip && (s.Slot == section.Slot || (weapon && UINPCColorEditor.IsWeaponKey(s.Slot))));
			}
			this.outfit.Add(section);
		}
		this.ShowOutfit(!flag);
	}

	// Token: 0x06003028 RID: 12328 RVA: 0x0014B521 File Offset: 0x00149721
	private static bool IsWeaponKey(EquipItemSlot slot)
	{
		return slot == EquipItemSlot.Weapon || ItemSlots.IsWeaponSlot(slot);
	}

	// Token: 0x06003029 RID: 12329 RVA: 0x0014B530 File Offset: 0x00149730
	private void QueueOutfitRefresh()
	{
		if (this.outfit.Count > 0 && UIItemPreviewWindow.IsOpen && UIItemPreviewWindow.Owner == this)
		{
			this.outfitRefreshAt = Time.unscaledTime + 0.35f;
		}
	}

	// Token: 0x0600302A RID: 12330 RVA: 0x0014B560 File Offset: 0x00149760
	private void ShowOutfit(bool keepView)
	{
		if (this.working == null)
		{
			return;
		}
		EntityAsset entityAsset = new EntityAsset(this.working);
		entityAsset.equips = new Dictionary<EquipItemSlot, EquipItem>();
		entityAsset.npcEquips = new List<EquipItem>();
		entityAsset.CastItem = null;
		entityAsset.Current = EquipItemSlot.Weapon;
		entityAsset.WeaponRequired = EquipItemSlot.Weapon;
		if (this.humanoid)
		{
			EquipItem equipItem = this.WorkingEquip(EquipItemSlot.Class);
			if (equipItem == null)
			{
				Player me = Entities.Instance.me;
				if (me != null)
				{
					EntityAsset baseAsset = me.baseAsset;
					if (baseAsset != null)
					{
						baseAsset.equips.TryGetValue(EquipItemSlot.Class, out equipItem);
					}
				}
			}
			if (equipItem != null)
			{
				entityAsset.equips[EquipItemSlot.Class] = equipItem;
			}
		}
		List<EquipItem> list = new List<EquipItem>();
		foreach (UINPCColorEditor.Section section in this.outfit)
		{
			EquipItem equipItem2 = (section.Kind == UINPCColorEditor.SectionKind.Equip) ? this.WorkingEquip(section.Slot) : this.WorkingNpcEquip(section.Index);
			if (equipItem2 != null)
			{
				list.Add(equipItem2);
				if (section.Kind == UINPCColorEditor.SectionKind.NpcEquip)
				{
					entityAsset.npcEquips.Add(equipItem2);
				}
				else
				{
					entityAsset.equips[section.Slot] = equipItem2;
					if (this.humanoid && ItemSlots.IsWeaponSlot(section.Slot))
					{
						entityAsset.WeaponRequired = section.Slot;
					}
				}
			}
		}
		string title = (list.Count == 0) ? (this.humanoid ? "Class only" : "Body only") : ((list.Count == 1) ? ((list[0].AssetName ?? UINPCColorEditor.ItemName(list[0].ID)) + " (" + list[0].ID.ToString() + ")") : (list.Count.ToString() + " items"));
		UIItemPreviewWindow.Show(entityAsset, title, this.windowRect, null, keepView, this);
	}

	// Token: 0x0600302B RID: 12331 RVA: 0x0014B764 File Offset: 0x00149964
	private static bool SameSection(UINPCColorEditor.Section a, UINPCColorEditor.Section b)
	{
		return a.Kind == b.Kind && a.Slot == b.Slot && a.Index == b.Index;
	}

	// Token: 0x0600302C RID: 12332 RVA: 0x0014B794 File Offset: 0x00149994
	private void DrawSection(UINPCColorEditor.Section section)
	{
		switch (section.Kind)
		{
		case UINPCColorEditor.SectionKind.Body:
			this.DrawBody();
			return;
		case UINPCColorEditor.SectionKind.Equip:
			this.DrawEquip(section, this.WorkingEquip(section.Slot));
			return;
		case UINPCColorEditor.SectionKind.NpcEquip:
			this.DrawEquip(section, this.WorkingNpcEquip(section.Index));
			return;
		case UINPCColorEditor.SectionKind.AddEquip:
			this.DrawAddEquip();
			return;
		case UINPCColorEditor.SectionKind.Template:
			this.DrawTemplate();
			return;
		default:
			return;
		}
	}

	// Token: 0x0600302D RID: 12333 RVA: 0x0014B800 File Offset: 0x00149A00
	private void DrawChannels(Func<int, bool> shows = null, Action<int> underChannel = null)
	{
		for (int i = 0; i < this.hex.Length; i++)
		{
			if (shows == null || shows(i))
			{
				if (this.picker.DrawChannel(i, this.channelLabels[i], ref this.hex[i], ref this.hsv[i], this.warnInlineStyle, delegate(Action action)
				{
					this.pendingUiAction = action;
				}))
				{
					this.OnChannelEdited(i);
				}
				if (underChannel != null)
				{
					underChannel(i);
				}
			}
		}
	}

	// Token: 0x0600302E RID: 12334 RVA: 0x0014B880 File Offset: 0x00149A80
	private void DrawCopyPaste(string prefix)
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		if (GUILayout.Button(IMGUIColorPicker.Tip("Copy Values", "Copy these colors to the clipboard"), Array.Empty<GUILayoutOption>()))
		{
			GUIUtility.systemCopyBuffer = prefix + " " + string.Join(" ", this.channelLabels.Select((string label, int i) => label.Replace(" ", "") + "=" + this.hex[i]));
			this.status = "Copied to clipboard.";
		}
		if (GUILayout.Button(IMGUIColorPicker.Tip("Paste Values", "Apply colors from the clipboard, e.g. Copy Values from the item editor"), Array.Empty<GUILayoutOption>()))
		{
			this.pendingUiAction = new Action(this.PasteValues);
		}
		GUILayout.EndHorizontal();
	}

	// Token: 0x0600302F RID: 12335 RVA: 0x0014B920 File Offset: 0x00149B20
	private void DrawAdvanced()
	{
		GUILayout.Space(4f);
		if (GUILayout.Button(IMGUIColorPicker.Tip((this.showAdvanced ? "▼" : "►") + " Advanced: bundle, prefab", "Change which bundle and prefab this NPC uses"), GUI.skin.label, Array.Empty<GUILayoutOption>()))
		{
			this.pendingUiAction = delegate()
			{
				this.showAdvanced = !this.showAdvanced;
			};
		}
		if (!this.showAdvanced)
		{
			return;
		}
		Action<Action> defer = delegate(Action action)
		{
			this.pendingUiAction = action;
		};
		this.assets.DrawBundleField(defer, delegate(ComBundleSummary picked)
		{
			this.working.bundle = picked.Bundle;
			this.pickedBundleID = new int?(picked.ID);
			this.status = "Bundle set to " + picked.Bundle.FileName + ". Pick a prefab from it to preview.";
		});
		this.assets.DrawNameField("Prefab", "Prefabs in the bundle; only ones with EntityAssetData and an Animator can be used", this.working.prefab, this.assets.PrefabOptions(ContentAssetPicker.Naming.Plain, false), null, ContentAssetPicker.Naming.Plain, false, false, defer, delegate(string value)
		{
			this.working.prefab = value;
			this.pickedPrefab = true;
			this.Edited(null, false);
			this.orbit.Reframe(true);
		});
		if (!string.IsNullOrEmpty(this.assets.Status))
		{
			GUILayout.Label(this.assets.Status, this.warnStyle, Array.Empty<GUILayoutOption>());
		}
	}

	// Token: 0x06003030 RID: 12336 RVA: 0x0014BA20 File Offset: 0x00149C20
	private void DrawBody()
	{
		this.DrawChannels(null, null);
		this.DrawCopyPaste("NPCID=" + this.working.NPCID.ToString());
		GUILayout.Space(6f);
		if (this.humanoid)
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label("Gender", new GUILayoutOption[]
			{
				GUILayout.Width(70f)
			});
			string text = (GUILayout.Toolbar((this.working.gender == "F") ? 1 : 0, new string[]
			{
				"Male",
				"Female"
			}, Array.Empty<GUILayoutOption>()) == 1) ? "F" : "M";
			if (text != this.working.gender)
			{
				this.working.gender = text;
				this.Edited(null, false);
			}
			GUILayout.EndHorizontal();
			this.StyleStepper("Hair", this.working.Hair, StylesUtil.HairStyles.Keys, (int id) => this.HairName(id), delegate(int v)
			{
				this.working.Hair = v;
			});
			this.StyleStepper("Braid", this.working.Braid, StylesUtil.BraidStyles.Keys, delegate(int id)
			{
				BraidStyle braidStyle;
				if (!StylesUtil.BraidStyles.TryGetValue(id, out braidStyle))
				{
					return null;
				}
				return braidStyle.BraidDisplayName;
			}, delegate(int v)
			{
				this.working.Braid = v;
			});
			this.StyleStepper("Beard", this.working.Beard, StylesUtil.BeardStyles.Keys, delegate(int id)
			{
				BeardStyle beardStyle;
				if (!StylesUtil.BeardStyles.TryGetValue(id, out beardStyle))
				{
					return null;
				}
				return beardStyle.BeardDisplayName;
			}, delegate(int v)
			{
				this.working.Beard = v;
			});
			this.StyleStepper("Stache", this.working.Stache, StylesUtil.StacheStyles.Keys, delegate(int id)
			{
				StacheStyle stacheStyle;
				if (!StylesUtil.StacheStyles.TryGetValue(id, out stacheStyle))
				{
					return null;
				}
				return stacheStyle.StacheDisplayName;
			}, delegate(int v)
			{
				this.working.Stache = v;
			});
			this.StyleStepper("Face", this.working.Face, new int[]
			{
				0,
				1
			}, delegate(int id)
			{
				if (id != 1)
				{
					return "default";
				}
				return "no face texture";
			}, delegate(int v)
			{
				this.working.Face = v;
			});
		}
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label(IMGUIColorPicker.Tip("Scale", "Preview scale; saved as both the min and max size scale"), new GUILayoutOption[]
		{
			GUILayout.Width(70f)
		});
		float num = GUILayout.HorizontalSlider(this.working.ScaleFactor, 0.25f, 3f, Array.Empty<GUILayoutOption>());
		GUILayout.Label(this.working.ScaleFactor.ToString("0.00"), new GUILayoutOption[]
		{
			GUILayout.Width(36f)
		});
		GUILayout.EndHorizontal();
		num = Mathf.Round(num * 20f) / 20f;
		if (!Mathf.Approximately(num, this.working.ScaleFactor))
		{
			this.working.ScaleFactor = num;
			this.Edited(null, true);
		}
		GUILayout.Label(this.humanoid ? "Gender and scale changes rebuild the whole model (orb)." : "Templates store a min/max scale; this previews one value.", this.warnStyle, Array.Empty<GUILayoutOption>());
		if (!this.humanoid)
		{
			this.DrawAdvanced();
		}
	}

	// Token: 0x06003031 RID: 12337 RVA: 0x0014BD6C File Offset: 0x00149F6C
	private string HairName(int id)
	{
		HairStyle hairStyle;
		if (!StylesUtil.HairStyles.TryGetValue(id, out hairStyle))
		{
			return null;
		}
		if (!(this.working.gender == "F"))
		{
			return hairStyle.MaleHairDisplayName;
		}
		return hairStyle.FemaleHairDisplayName;
	}

	// Token: 0x06003032 RID: 12338 RVA: 0x0014BDB0 File Offset: 0x00149FB0
	private void StyleStepper(string label, int value, IEnumerable<int> ids, Func<int, string> displayName, Action<int> set)
	{
		List<int> list = (from i in new int[1].Concat(from i in ids
		where i != 0
		select i).Distinct<int>()
		orderby i
		select i).ToList<int>();
		int num = Mathf.Max(0, list.IndexOf(value));
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label(label, new GUILayoutOption[]
		{
			GUILayout.Width(70f)
		});
		int num2 = num;
		if (GUILayout.Button("-", new GUILayoutOption[]
		{
			GUILayout.Width(22f)
		}))
		{
			num2 = (num - 1 + list.Count) % list.Count;
		}
		string text = (value == 0 && label != "Face") ? "none" : displayName(value);
		GUILayout.Label(value.ToString() + (string.IsNullOrEmpty(text) ? "" : (" " + text)), Array.Empty<GUILayoutOption>());
		if (GUILayout.Button("+", new GUILayoutOption[]
		{
			GUILayout.Width(22f)
		}))
		{
			num2 = (num + 1) % list.Count;
		}
		GUILayout.EndHorizontal();
		if (num2 != num && list.Count > 0)
		{
			set(list[num2]);
			this.Edited(null, false);
		}
	}

	// Token: 0x06003033 RID: 12339 RVA: 0x0014BF2C File Offset: 0x0014A12C
	private void DrawEquip(UINPCColorEditor.Section section, EquipItem item)
	{
		if (item == null)
		{
			GUILayout.Label("This part is no longer equipped.", Array.Empty<GUILayoutOption>());
			return;
		}
		GUILayout.Label(UINPCColorEditor.ItemName(item.ID) + "  [ID " + item.ID.ToString() + "]", Array.Empty<GUILayoutOption>());
		EquipItemSlot colorSlot = (section.Kind == UINPCColorEditor.SectionKind.NpcEquip) ? EquipItemSlot.NpcEquip : section.Slot;
		int blendChannels = IMGUIColorPicker.BlendModeChannels(colorSlot, item.ID, item.ColorType);
		this.DrawChannels((int i) => IMGUIColorPicker.ShowsColorChannel(colorSlot, item.ID, i), delegate(int i)
		{
			if (i < blendChannels)
			{
				this.DrawEquipBlendMode(section, item, i);
			}
		});
		this.DrawCopyPaste("NPCID=" + this.working.NPCID.ToString());
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		bool flag = section.Kind == UINPCColorEditor.SectionKind.NpcEquip || this.CanRemove(section.Slot);
		GUI.enabled = flag;
		if (GUILayout.Button(IMGUIColorPicker.Tip("Remove", flag ? "Remove this item from the NPC" : "A humanoid needs Armor or Class; swap it instead"), Array.Empty<GUILayoutOption>()))
		{
			this.pendingUiAction = new Action(this.RemoveSelected);
		}
		GUI.enabled = (section.Kind == UINPCColorEditor.SectionKind.Equip);
		if (GUILayout.Button(IMGUIColorPicker.Tip("Swap item...", "Replace this item with another one for the same slot"), Array.Empty<GUILayoutOption>()))
		{
			EquipItemSlot slot = section.Slot;
			this.pendingUiAction = delegate()
			{
				this.addSlotIndex = Math.Max(0, Array.IndexOf<EquipItemSlot>(this.AddSlots(), slot));
				this.itemResults.Clear();
				this.requestedSection = new UINPCColorEditor.Section?(new UINPCColorEditor.Section
				{
					Kind = UINPCColorEditor.SectionKind.AddEquip
				});
			};
		}
		GUI.enabled = true;
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUI.enabled = !this.lookupPending;
		if (GUILayout.Button(IMGUIColorPicker.Tip("Random item", "Replace this item with a random one for the same slot"), Array.Empty<GUILayoutOption>()))
		{
			UINPCColorEditor.Section target = section;
			this.pendingUiAction = delegate()
			{
				this.RequestRandomItem(target);
			};
		}
		GUI.enabled = true;
		if (GUILayout.Button(IMGUIColorPicker.Tip("Random colors", "Random R / G / B for this item on this NPC"), Array.Empty<GUILayoutOption>()))
		{
			this.pendingUiAction = new Action(this.RandomizeSelectedColors);
		}
		GUILayout.EndHorizontal();
		GUILayout.Label(flag ? "Changes here apply to this NPC only, not the item's own colors." : "A humanoid NPC needs a body armor (Armor or Class); swap instead of removing the last one.", this.warnStyle, Array.Empty<GUILayoutOption>());
	}

	// Token: 0x06003034 RID: 12340 RVA: 0x0014C1C8 File Offset: 0x0014A3C8
	private void DrawEquipBlendMode(UINPCColorEditor.Section section, EquipItem item, int channel)
	{
		byte[] array = new byte[]
		{
			item.BlendModeR,
			item.BlendModeG,
			item.BlendModeB
		};
		if (IMGUIColorPicker.DrawBlendMode(UINPCColorEditor.EquipChannels[channel], ref array[channel]))
		{
			byte r = array[0];
			byte g = array[1];
			byte b = array[2];
			Action<EquipItem> change = delegate(EquipItem copy)
			{
				copy.BlendModeR = r;
				copy.BlendModeG = g;
				copy.BlendModeB = b;
			};
			if (section.Kind == UINPCColorEditor.SectionKind.Equip)
			{
				this.ReplaceEquip(section.Slot, change);
			}
			else
			{
				this.ReplaceNpcEquip(section.Index, change);
			}
			this.Edited(null, false);
		}
	}

	// Token: 0x06003035 RID: 12341 RVA: 0x0014C270 File Offset: 0x0014A470
	private void DrawAddEquip()
	{
		EquipItemSlot[] array = this.AddSlots();
		GUILayout.Label("Slot", Array.Empty<GUILayoutOption>());
		int newSlot = GUILayout.SelectionGrid(Mathf.Clamp(this.addSlotIndex, 0, array.Length - 1), array.Select(delegate(EquipItemSlot s)
		{
			if (s != EquipItemSlot.NpcEquip)
			{
				return s.ToString();
			}
			return "Extra";
		}).ToArray<string>(), 3, Array.Empty<GUILayoutOption>());
		if (newSlot != this.addSlotIndex)
		{
			this.pendingUiAction = delegate()
			{
				this.addSlotIndex = newSlot;
				this.itemResults.Clear();
			};
		}
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		this.itemSearch = GUILayout.TextField(this.itemSearch, 50, Array.Empty<GUILayoutOption>());
		GUI.enabled = !this.lookupPending;
		if (GUILayout.Button("Search", new GUILayoutOption[]
		{
			GUILayout.Width(70f)
		}))
		{
			this.pendingUiAction = new Action(this.SendItemSearch);
		}
		GUI.enabled = true;
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUI.enabled = !this.lookupPending;
		if (GUILayout.Button(IMGUIColorPicker.Tip("Random", "Add one random item for the chosen slot"), Array.Empty<GUILayoutOption>()))
		{
			this.pendingUiAction = delegate()
			{
				this.SendRandomAdd(false);
			};
		}
		if (GUILayout.Button(IMGUIColorPicker.Tip(10.ToString() + " random", "List " + 10.ToString() + " random items for the chosen slot to pick from"), Array.Empty<GUILayoutOption>()))
		{
			this.pendingUiAction = delegate()
			{
				this.SendRandomAdd(true);
			};
		}
		GUI.enabled = true;
		GUILayout.EndHorizontal();
		GUILayout.Label("Item ID or part of a name, or roll random ones. Click a result to add it" + ((this.WorkingEquip(array[Mathf.Clamp(this.addSlotIndex, 0, array.Length - 1)]) != null) ? " (replaces what's in that slot)." : "."), Array.Empty<GUILayoutOption>());
		this.resultScroll = GUILayout.BeginScrollView(this.resultScroll, new GUILayoutOption[]
		{
			GUILayout.Height(160f)
		});
		EquipItemSlot targetSlot = array[Mathf.Clamp(this.addSlotIndex, 0, array.Length - 1)];
		foreach (Item item in this.itemResults)
		{
			if (GUILayout.Button(string.Concat(new string[]
			{
				item.Name,
				" (",
				item.ID.ToString(),
				")",
				(item.Mesh0 != 0 && !this.humanoid && targetSlot != EquipItemSlot.NpcEquip) ? ("  [Mesh0 " + item.Mesh0.ToString() + "]") : ""
			}), this.rowStyle, Array.Empty<GUILayoutOption>()))
			{
				Item picked = item;
				this.pendingUiAction = delegate()
				{
					this.AddItem(picked, targetSlot);
				};
			}
		}
		GUILayout.EndScrollView();
	}

	// Token: 0x06003036 RID: 12342 RVA: 0x0014C590 File Offset: 0x0014A790
	private void DrawTemplate()
	{
		if (this.humanoid)
		{
			if (GUILayout.Button(IMGUIColorPicker.Tip("Start from Scratch (keep body armor + weapon)", "Remove everything except the body armor and weapon"), Array.Empty<GUILayoutOption>()))
			{
				this.pendingUiAction = new Action(this.StartFromScratch);
			}
			GUILayout.Space(4f);
		}
		GUILayout.Label(this.humanoid ? "Copy from a humanoid template" : "Copy from a prefab template (gender N)", Array.Empty<GUILayoutOption>());
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		this.templateSearch = GUILayout.TextField(this.templateSearch, 50, Array.Empty<GUILayoutOption>());
		GUI.enabled = !this.lookupPending;
		if (GUILayout.Button("Search", new GUILayoutOption[]
		{
			GUILayout.Width(70f)
		}))
		{
			this.pendingUiAction = new Action(this.SendTemplateSearch);
		}
		GUI.enabled = true;
		GUILayout.EndHorizontal();
		GUILayout.Label("NPC ID or part of a name (blank lists the first few). Click one to load its look.", Array.Empty<GUILayoutOption>());
		this.resultScroll = GUILayout.BeginScrollView(this.resultScroll, new GUILayoutOption[]
		{
			GUILayout.Height(160f)
		});
		foreach (ComNpcTemplateSummary comNpcTemplateSummary in this.templateResults)
		{
			string text = this.humanoid ? comNpcTemplateSummary.Gender : comNpcTemplateSummary.AssetName;
			if (GUILayout.Button(string.Concat(new string[]
			{
				comNpcTemplateSummary.Name,
				" (",
				comNpcTemplateSummary.ID.ToString(),
				")  ",
				text
			}), this.rowStyle, Array.Empty<GUILayoutOption>()))
			{
				int templateID = comNpcTemplateSummary.ID;
				this.pendingUiAction = delegate()
				{
					this.SendTemplateVisual(templateID);
				};
			}
		}
		GUILayout.EndScrollView();
	}

	// Token: 0x06003037 RID: 12343 RVA: 0x0014C770 File Offset: 0x0014A970
	private void PasteValues()
	{
		if (this.selected == null || this.npc == null)
		{
			return;
		}
		List<int> list = IMGUIColorPicker.ParsePaste(GUIUtility.systemCopyBuffer, this.channelLabels, this.hex, null);
		if (list.Count == 0)
		{
			this.status = "Nothing to paste: the clipboard has no hex colors matching this part (e.g. 1EB5C4 or Hair=1EB5C4).";
			return;
		}
		foreach (int num in list)
		{
			this.hsv[num] = IMGUIColorPicker.HexToHsv(this.hex[num]);
			this.OnChannelEdited(num);
		}
		GUIUtility.keyboardControl = 0;
		this.status = "Pasted " + list.Count.ToString() + " color(s).";
	}

	// Token: 0x06003039 RID: 12345 RVA: 0x0014C960 File Offset: 0x0014AB60
	// Note: this type is marked as 'beforefieldinit'.
	static UINPCColorEditor()
	{
		EquipItemSlot[] array = new EquipItemSlot[13];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.9DD64276F20B8F3E9CFD18C040E5591BB1E867CA657D7AACF4F23CD3D5F62B35).FieldHandle);
		UINPCColorEditor.HumanoidSlots = array;
		EquipItemSlot[] array2 = new EquipItemSlot[3];
		RuntimeHelpers.InitializeArray(array2, fieldof(<PrivateImplementationDetails>.183AC0D77EE092573395EC9141E114E52262B889890F4DE8DDF0205A1F06712C).FieldHandle);
		UINPCColorEditor.PrefabSlots = array2;
		UINPCColorEditor.rng = new System.Random();
		UINPCColorEditor.EditedTextColor = new Color(1f, 0.62f, 0.25f);
		UINPCColorEditor.EditedTint = new Color(1f, 0.7f, 0.35f);
	}

	// Token: 0x04002E03 RID: 11779
	private const float HumanoidApplyDebounce = 0.15f;

	// Token: 0x04002E04 RID: 11780
	private const float PrefabApplyDebounce = 0.3f;

	// Token: 0x04002E05 RID: 11781
	private const float LookupTimeout = 10f;

	// Token: 0x04002E06 RID: 11782
	private static readonly UINPCColorEditor.BodyField[] HumanoidBodyFields = new UINPCColorEditor.BodyField[]
	{
		new UINPCColorEditor.BodyField("Skin A", (EntityAsset a) => a.ColorSkinA, delegate(EntityAsset a, string v)
		{
			a.ColorSkinA = v;
		}),
		new UINPCColorEditor.BodyField("Skin B", (EntityAsset a) => a.ColorSkinB, delegate(EntityAsset a, string v)
		{
			a.ColorSkinB = v;
		}),
		new UINPCColorEditor.BodyField("Hair", (EntityAsset a) => a.ColorHair, delegate(EntityAsset a, string v)
		{
			a.ColorHair = v;
		}),
		new UINPCColorEditor.BodyField("Eye", (EntityAsset a) => a.ColorEye, delegate(EntityAsset a, string v)
		{
			a.ColorEye = v;
		}),
		new UINPCColorEditor.BodyField("Lip", (EntityAsset a) => a.ColorLip, delegate(EntityAsset a, string v)
		{
			a.ColorLip = v;
		}),
		new UINPCColorEditor.BodyField("Brow", (EntityAsset a) => a.ColorBrow, delegate(EntityAsset a, string v)
		{
			a.ColorBrow = v;
		})
	};

	// Token: 0x04002E07 RID: 11783
	private static readonly UINPCColorEditor.BodyField[] PrefabBodyFields = new UINPCColorEditor.BodyField[]
	{
		new UINPCColorEditor.BodyField("Body R", (EntityAsset a) => a.ColorR, delegate(EntityAsset a, string v)
		{
			a.ColorR = v;
		}),
		new UINPCColorEditor.BodyField("Body G", (EntityAsset a) => a.ColorG, delegate(EntityAsset a, string v)
		{
			a.ColorG = v;
		}),
		new UINPCColorEditor.BodyField("Body B", (EntityAsset a) => a.ColorB, delegate(EntityAsset a, string v)
		{
			a.ColorB = v;
		}),
		new UINPCColorEditor.BodyField("Skin A", (EntityAsset a) => a.ColorSkinA, delegate(EntityAsset a, string v)
		{
			a.ColorSkinA = v;
		}),
		new UINPCColorEditor.BodyField("Skin B", (EntityAsset a) => a.ColorSkinB, delegate(EntityAsset a, string v)
		{
			a.ColorSkinB = v;
		})
	};

	// Token: 0x04002E08 RID: 11784
	private static readonly string[] EquipChannels = new string[]
	{
		"R",
		"G",
		"B"
	};

	// Token: 0x04002E09 RID: 11785
	private static readonly EquipItemSlot[] HumanoidSlots;

	// Token: 0x04002E0A RID: 11786
	private static readonly EquipItemSlot[] PrefabSlots;

	// Token: 0x04002E0B RID: 11787
	private NPC npc;

	// Token: 0x04002E0C RID: 11788
	private int npcID;

	// Token: 0x04002E0D RID: 11789
	private bool humanoid;

	// Token: 0x04002E0E RID: 11790
	private EntityAsset original;

	// Token: 0x04002E0F RID: 11791
	private EntityAsset working;

	// Token: 0x04002E10 RID: 11792
	private EntityAsset lastApplied;

	// Token: 0x04002E11 RID: 11793
	private string sourceNote = "";

	// Token: 0x04002E12 RID: 11794
	private UINPCColorEditor.Section? selected;

	// Token: 0x04002E13 RID: 11795
	private UINPCColorEditor.Section? requestedSection;

	// Token: 0x04002E14 RID: 11796
	private string[] channelLabels = new string[0];

	// Token: 0x04002E15 RID: 11797
	private string[] hex = new string[0];

	// Token: 0x04002E16 RID: 11798
	private Vector3[] hsv = new Vector3[0];

	// Token: 0x04002E17 RID: 11799
	private string itemSearch = "";

	// Token: 0x04002E18 RID: 11800
	private int addSlotIndex;

	// Token: 0x04002E19 RID: 11801
	private List<Item> itemResults = new List<Item>();

	// Token: 0x04002E1A RID: 11802
	private string templateSearch = "";

	// Token: 0x04002E1B RID: 11803
	private List<ComNpcTemplateSummary> templateResults = new List<ComNpcTemplateSummary>();

	// Token: 0x04002E1C RID: 11804
	private UINPCColorEditor.Section randomTarget;

	// Token: 0x04002E1D RID: 11805
	private EquipItemSlot randomAddSlot;

	// Token: 0x04002E1E RID: 11806
	private UINPCColorEditor.Lookup lookup;

	// Token: 0x04002E1F RID: 11807
	private bool localPreview;

	// Token: 0x04002E20 RID: 11808
	private const int DefaultBodyItemID = 2;

	// Token: 0x04002E21 RID: 11809
	private const float SpawnDistance = 2.5f;

	// Token: 0x04002E22 RID: 11810
	private static readonly System.Random rng;

	// Token: 0x04002E23 RID: 11811
	private float lookupSentTime;

	// Token: 0x04002E24 RID: 11812
	private bool pendingApply;

	// Token: 0x04002E25 RID: 11813
	private bool pendingNonScale;

	// Token: 0x04002E26 RID: 11814
	private float lastEditTime;

	// Token: 0x04002E27 RID: 11815
	private bool pendingRevert;

	// Token: 0x04002E28 RID: 11816
	private bool requestClose;

	// Token: 0x04002E29 RID: 11817
	private bool requestRetarget;

	// Token: 0x04002E2A RID: 11818
	private int closeWaitFrames;

	// Token: 0x04002E2B RID: 11819
	private bool revertedOnClose;

	// Token: 0x04002E2C RID: 11820
	private string status = "";

	// Token: 0x04002E2D RID: 11821
	private Action pendingUiAction;

	// Token: 0x04002E2E RID: 11822
	private readonly IMGUIColorPicker picker = new IMGUIColorPicker();

	// Token: 0x04002E2F RID: 11823
	private readonly PreviewOrbitCamera orbit = new PreviewOrbitCamera();

	// Token: 0x04002E30 RID: 11824
	private readonly PreviewLighting lighting = new PreviewLighting();

	// Token: 0x04002E31 RID: 11825
	private readonly PreviewBoundsGuard bounds = new PreviewBoundsGuard();

	// Token: 0x04002E32 RID: 11826
	private bool showOrbitHelp;

	// Token: 0x04002E33 RID: 11827
	private bool orbitEnabled = true;

	// Token: 0x04002E34 RID: 11828
	private Rect windowRect = new Rect((float)(Screen.width - 400), 80f, 380f, 600f);

	// Token: 0x04002E35 RID: 11829
	private const int PickerWindowId = 1835283;

	// Token: 0x04002E36 RID: 11830
	private const int WindowId = 1835267;

	// Token: 0x04002E37 RID: 11831
	private Vector2 listScroll;

	// Token: 0x04002E38 RID: 11832
	private Vector2 contentScroll;

	// Token: 0x04002E39 RID: 11833
	private Vector2 resultScroll;

	// Token: 0x04002E3A RID: 11834
	private const int RandomListSize = 10;

	// Token: 0x04002E3B RID: 11835
	private const float SaveTimeout = 15f;

	// Token: 0x04002E3C RID: 11836
	private const int MaxNpcNameLength = 50;

	// Token: 0x04002E3D RID: 11837
	private UINPCColorEditor.SaveMode saveMode;

	// Token: 0x04002E3E RID: 11838
	private string newNpcName = "";

	// Token: 0x04002E3F RID: 11839
	private string statsSourceText = "";

	// Token: 0x04002E40 RID: 11840
	private string saveAsNewError = "";

	// Token: 0x04002E41 RID: 11841
	private bool saving;

	// Token: 0x04002E42 RID: 11842
	private float saveSentTime;

	// Token: 0x04002E43 RID: 11843
	private int copiedFromNpcID;

	// Token: 0x04002E44 RID: 11844
	private readonly ContentAssetPicker assets = new ContentAssetPicker
	{
		CheckEntityPrefabs = true
	};

	// Token: 0x04002E45 RID: 11845
	private bool showAdvanced;

	// Token: 0x04002E46 RID: 11846
	private int? pickedBundleID;

	// Token: 0x04002E47 RID: 11847
	private bool pickedPrefab;

	// Token: 0x04002E48 RID: 11848
	private GUIStyle windowStyle;

	// Token: 0x04002E49 RID: 11849
	private GUIStyle rowStyle;

	// Token: 0x04002E4A RID: 11850
	private GUIStyle rowSelStyle;

	// Token: 0x04002E4B RID: 11851
	private GUIStyle rowEditedStyle;

	// Token: 0x04002E4C RID: 11852
	private GUIStyle warnStyle;

	// Token: 0x04002E4D RID: 11853
	private GUIStyle warnInlineStyle;

	// Token: 0x04002E4E RID: 11854
	private static readonly Color EditedTextColor;

	// Token: 0x04002E4F RID: 11855
	private static readonly Color EditedTint;

	// Token: 0x04002E50 RID: 11856
	private Texture2D panelBg;

	// Token: 0x04002E51 RID: 11857
	private int lastControlCount;

	// Token: 0x04002E52 RID: 11858
	private readonly List<UINPCColorEditor.Section> outfit = new List<UINPCColorEditor.Section>();

	// Token: 0x04002E53 RID: 11859
	private float outfitRefreshAt = -1f;

	// Token: 0x04002E54 RID: 11860
	private const float OutfitRefreshDebounce = 0.35f;

	// Token: 0x04002E55 RID: 11861
	private int lastDownButton;

	// Token: 0x02000D7B RID: 3451
	private sealed class BodyField
	{
		// Token: 0x06004BC9 RID: 19401 RVA: 0x001C8E92 File Offset: 0x001C7092
		public BodyField(string label, Func<EntityAsset, string> get, Action<EntityAsset, string> set)
		{
			this.Label = label;
			this.Get = get;
			this.Set = set;
		}

		// Token: 0x040050E1 RID: 20705
		public readonly string Label;

		// Token: 0x040050E2 RID: 20706
		public readonly Func<EntityAsset, string> Get;

		// Token: 0x040050E3 RID: 20707
		public readonly Action<EntityAsset, string> Set;
	}

	// Token: 0x02000D7C RID: 3452
	private enum SectionKind
	{
		// Token: 0x040050E5 RID: 20709
		Body,
		// Token: 0x040050E6 RID: 20710
		Equip,
		// Token: 0x040050E7 RID: 20711
		NpcEquip,
		// Token: 0x040050E8 RID: 20712
		AddEquip,
		// Token: 0x040050E9 RID: 20713
		Template
	}

	// Token: 0x02000D7D RID: 3453
	private struct Section
	{
		// Token: 0x040050EA RID: 20714
		public UINPCColorEditor.SectionKind Kind;

		// Token: 0x040050EB RID: 20715
		public EquipItemSlot Slot;

		// Token: 0x040050EC RID: 20716
		public int Index;
	}

	// Token: 0x02000D7E RID: 3454
	private enum Lookup
	{
		// Token: 0x040050EE RID: 20718
		None,
		// Token: 0x040050EF RID: 20719
		ItemSearch,
		// Token: 0x040050F0 RID: 20720
		TemplateSearch,
		// Token: 0x040050F1 RID: 20721
		TemplateVisual,
		// Token: 0x040050F2 RID: 20722
		SpawnHumanoid,
		// Token: 0x040050F3 RID: 20723
		SpawnPrefab,
		// Token: 0x040050F4 RID: 20724
		RandomGear,
		// Token: 0x040050F5 RID: 20725
		RandomTemplate,
		// Token: 0x040050F6 RID: 20726
		RandomSlot,
		// Token: 0x040050F7 RID: 20727
		RandomAdd,
		// Token: 0x040050F8 RID: 20728
		RandomList
	}

	// Token: 0x02000D7F RID: 3455
	private enum SaveMode
	{
		// Token: 0x040050FA RID: 20730
		None,
		// Token: 0x040050FB RID: 20731
		ConfirmOverwrite,
		// Token: 0x040050FC RID: 20732
		SaveAsNew
	}
}
