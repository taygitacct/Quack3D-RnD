using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using AQ3D.DialogueSystem;
using CinemaDirector;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x020002A1 RID: 673
public class DialogueSlotManager : MonoBehaviour
{
	// Token: 0x1700026F RID: 623
	// (get) Token: 0x06001382 RID: 4994 RVA: 0x0007328E File Offset: 0x0007148E
	public bool HasEdits
	{
		get
		{
			return this.editedFrames.Count > 0 || this.deletedFrames.Count > 0 || this.orderEdited || this.settingsEdited || this.charactersEdited;
		}
	}

	// Token: 0x17000270 RID: 624
	// (get) Token: 0x06001383 RID: 4995 RVA: 0x000732C4 File Offset: 0x000714C4
	public bool CharactersEdited
	{
		get
		{
			return this.charactersEdited;
		}
	}

	// Token: 0x17000271 RID: 625
	// (get) Token: 0x06001384 RID: 4996 RVA: 0x000732CC File Offset: 0x000714CC
	public int EditedFrameCount
	{
		get
		{
			return this.editedFrames.Count;
		}
	}

	// Token: 0x17000272 RID: 626
	// (get) Token: 0x06001385 RID: 4997 RVA: 0x000732D9 File Offset: 0x000714D9
	public int DeletedFrameCount
	{
		get
		{
			return this.deletedFrames.Count;
		}
	}

	// Token: 0x17000273 RID: 627
	// (get) Token: 0x06001386 RID: 4998 RVA: 0x000732E6 File Offset: 0x000714E6
	public bool OrderEdited
	{
		get
		{
			return this.orderEdited;
		}
	}

	// Token: 0x17000274 RID: 628
	// (get) Token: 0x06001387 RID: 4999 RVA: 0x000732EE File Offset: 0x000714EE
	public bool SettingsEdited
	{
		get
		{
			return this.settingsEdited;
		}
	}

	// Token: 0x17000275 RID: 629
	// (get) Token: 0x06001388 RID: 5000 RVA: 0x000732F6 File Offset: 0x000714F6
	public bool CanUndo
	{
		get
		{
			return this.undoStack.Count > 0;
		}
	}

	// Token: 0x17000276 RID: 630
	// (get) Token: 0x06001389 RID: 5001 RVA: 0x00073306 File Offset: 0x00071506
	public bool CanRedo
	{
		get
		{
			return this.redoStack.Count > 0;
		}
	}

	// Token: 0x17000277 RID: 631
	// (get) Token: 0x0600138A RID: 5002 RVA: 0x00073316 File Offset: 0x00071516
	public bool NeedsReload
	{
		get
		{
			return this.needsReload;
		}
	}

	// Token: 0x0600138B RID: 5003 RVA: 0x0007331E File Offset: 0x0007151E
	public bool IsEdited(DialogueFrame frame)
	{
		return frame != null && this.editedFrames.Contains(frame.ID);
	}

	// Token: 0x0600138C RID: 5004 RVA: 0x00073338 File Offset: 0x00071538
	private DialogueSlotManager.DialogueSettings SettingsOf(DialogueOutline d)
	{
		return new DialogueSlotManager.DialogueSettings
		{
			Starts = DialogueSlotManager.CharactersOf(this.previewRawCharacters),
			Name = d.Name,
			About = d.About,
			BackgroundImage = d.BackgroundImage,
			CompleteAction = d.CompleteAction,
			SoundTrack = d.SoundTrack,
			SoundTrackBundle = d.SoundTrackBundle,
			SoundTrackID = d.SoundTrackID,
			EndSoundTrackID = d.EndSoundTrackID,
			SceneType = d.SceneType,
			LightingType = d.LightingType
		};
	}

	// Token: 0x0600138D RID: 5005 RVA: 0x000733D4 File Offset: 0x000715D4
	private void ApplySettings(DialogueOutline d, DialogueSlotManager.DialogueSettings s)
	{
		if (s.Starts != null && this.previewRawCharacters != null)
		{
			List<DialogueCharacter> list = new List<DialogueCharacter>();
			using (IEnumerator<DialogueSlotManager.CharacterStart> enumerator = (from x in s.Starts
			orderby x.SlotID
			select x).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					DialogueSlotManager.CharacterStart start = enumerator.Current;
					DialogueCharacter dialogueCharacter;
					if ((dialogueCharacter = this.previewRawCharacters.FirstOrDefault((DialogueCharacter x) => x.SlotID == start.SlotID)) == null)
					{
						(dialogueCharacter = new DialogueCharacter()).SlotID = start.SlotID;
					}
					DialogueCharacter dialogueCharacter2 = dialogueCharacter;
					dialogueCharacter2.NPCID = start.NPCID;
					dialogueCharacter2.StartOffset = DialogueSlotManager.Copy(start.Offset);
					dialogueCharacter2.StartRotation = DialogueSlotManager.Copy(start.Rotation);
					dialogueCharacter2.StartScale = start.Scale;
					dialogueCharacter2.NameOverride = start.NameOverride;
					list.Add(dialogueCharacter2);
				}
			}
			this.previewRawCharacters.Clear();
			this.previewRawCharacters.AddRange(list);
		}
		d.Name = s.Name;
		d.About = s.About;
		d.BackgroundImage = s.BackgroundImage;
		d.CompleteAction = s.CompleteAction;
		d.SoundTrack = s.SoundTrack;
		d.SoundTrackBundle = s.SoundTrackBundle;
		d.SoundTrackID = s.SoundTrackID;
		d.EndSoundTrackID = s.EndSoundTrackID;
		d.SceneType = s.SceneType;
		d.LightingType = s.LightingType;
	}

	// Token: 0x0600138E RID: 5006 RVA: 0x00073594 File Offset: 0x00071794
	private static List<DialogueSlotManager.CharacterStart> CharactersOf(List<DialogueCharacter> characters)
	{
		return (from c in characters ?? new List<DialogueCharacter>()
		orderby c.SlotID
		select new DialogueSlotManager.CharacterStart
		{
			SlotID = c.SlotID,
			NPCID = c.NPCID,
			Offset = DialogueSlotManager.Copy(c.StartOffset),
			Rotation = DialogueSlotManager.Copy(c.StartRotation),
			Scale = c.StartScale,
			NameOverride = (string.IsNullOrEmpty(c.NameOverride) ? null : c.NameOverride)
		}).ToList<DialogueSlotManager.CharacterStart>();
	}

	// Token: 0x0600138F RID: 5007 RVA: 0x000735F8 File Offset: 0x000717F8
	private static string SettingsKey(DialogueSlotManager.DialogueSettings s)
	{
		List<DialogueSlotManager.CharacterStart> starts = s.Starts;
		s.Starts = null;
		string result = JsonConvert.SerializeObject(s, DialogueSlotManager.EditJson);
		s.Starts = starts;
		return result;
	}

	// Token: 0x06001390 RID: 5008 RVA: 0x00073625 File Offset: 0x00071825
	private static string CharactersKey(DialogueSlotManager.DialogueSettings s)
	{
		return JsonConvert.SerializeObject(s.Starts ?? new List<DialogueSlotManager.CharacterStart>(), DialogueSlotManager.EditJson);
	}

	// Token: 0x06001391 RID: 5009 RVA: 0x00073640 File Offset: 0x00071840
	private string StateJson()
	{
		return JsonConvert.SerializeObject(new DialogueSlotManager.EditState
		{
			Settings = this.SettingsOf(this.dialogueOutline),
			Frames = this.dialogueOutline.FrameCollection
		}, DialogueSlotManager.EditJson);
	}

	// Token: 0x06001392 RID: 5010 RVA: 0x00073674 File Offset: 0x00071874
	private void ResetEdits()
	{
		this.undoStack.Clear();
		this.redoStack.Clear();
		this.editedFrames.Clear();
		this.deletedFrames.Clear();
		this.orderEdited = false;
		this.settingsEdited = false;
		this.charactersEdited = false;
		this.needsReload = false;
		this.Saving = false;
		this.saveGeneration++;
		this.saveSending = null;
		this.SaveConflicts = null;
		this.editOriginal = ((this.dialogueOutline != null) ? this.StateJson() : null);
		if (this.carriedEdits != null && this.dialogueOutline != null)
		{
			this.editOriginal = this.carriedEdits.Original;
			this.undoStack.AddRange(this.carriedEdits.Undo);
			this.redoStack.AddRange(this.carriedEdits.Redo);
			this.carriedEdits = null;
			this.RecountEdits();
		}
	}

	// Token: 0x06001393 RID: 5011 RVA: 0x00073760 File Offset: 0x00071960
	public void BeginEdit()
	{
		if (this.dialogueOutline == null)
		{
			return;
		}
		string text = this.StateJson();
		if (this.undoStack.Count == 0 || this.undoStack[this.undoStack.Count - 1] != text)
		{
			this.undoStack.Add(text);
			if (this.undoStack.Count > 100)
			{
				this.undoStack.RemoveAt(0);
			}
		}
		this.redoStack.Clear();
	}

	// Token: 0x06001394 RID: 5012 RVA: 0x000737DC File Offset: 0x000719DC
	public void PreviewEdited(DialogueFrame frame)
	{
		if (frame != null)
		{
			this.editedFrames.Add(frame.ID);
		}
		this.needsReload = this.LoadChanged();
		this.RebuildPreview();
		Action previewChanged = DialogueSlotManager.PreviewChanged;
		if (previewChanged == null)
		{
			return;
		}
		previewChanged();
	}

	// Token: 0x06001395 RID: 5013 RVA: 0x00073814 File Offset: 0x00071A14
	public void PreviewSettingsEdited()
	{
		this.RecountEdits();
		this.CamSlot.InitLighting((DialogueCameraSlot.LightingType)this.dialogueOutline.LightingType);
		this.ShowSceneType();
		this.ShowSoundTrack();
		this.RebuildPreview();
		Action previewChanged = DialogueSlotManager.PreviewChanged;
		if (previewChanged == null)
		{
			return;
		}
		previewChanged();
	}

	// Token: 0x06001396 RID: 5014 RVA: 0x00073854 File Offset: 0x00071A54
	private void ShowSoundTrack()
	{
		string text = string.IsNullOrEmpty(this.dialogueOutline.SoundTrack) ? null : this.dialogueOutline.SoundTrack;
		if (text == this.shownSoundTrack)
		{
			return;
		}
		this.shownSoundTrack = text;
		string text2 = text ?? this.mapSoundTrack;
		if (!string.IsNullOrEmpty(text2))
		{
			base.StartCoroutine(SoundTracks.Instance.Play(text2, this.mapSoundTrack));
		}
	}

	// Token: 0x06001397 RID: 5015 RVA: 0x000738C4 File Offset: 0x00071AC4
	private void ShowSceneType()
	{
		DialogueSceneType sceneType = this.dialogueOutline.SceneType;
		if (sceneType == this.shownSceneType)
		{
			if (sceneType == DialogueSceneType.BackgroundImage && this.dialogueOutline.BackgroundImage != this.shownBackground && !string.IsNullOrEmpty(this.dialogueOutline.BackgroundImage))
			{
				this.shownBackground = this.dialogueOutline.BackgroundImage;
				base.StartCoroutine(this.loadBackground(this.dialogueOutline.BackgroundImage));
			}
			return;
		}
		this.shownSceneType = sceneType;
		this.shownBackground = this.dialogueOutline.BackgroundImage;
		if (sceneType != DialogueSceneType.LoadedStage)
		{
			this.UnloadStage();
		}
		if (sceneType == DialogueSceneType.BackgroundImage && !string.IsNullOrEmpty(this.dialogueOutline.BackgroundImage))
		{
			base.StartCoroutine(this.loadBackground(this.dialogueOutline.BackgroundImage));
		}
		else
		{
			this.BGSlot.SetSphereActive(false);
		}
		this.SlotManager.SetPosition(sceneType, 0, 0f);
	}

	// Token: 0x06001398 RID: 5016 RVA: 0x000739AC File Offset: 0x00071BAC
	public void Undo()
	{
		if (!this.CanUndo)
		{
			return;
		}
		this.redoStack.Add(this.StateJson());
		string state = this.undoStack[this.undoStack.Count - 1];
		this.undoStack.RemoveAt(this.undoStack.Count - 1);
		this.SetState(state);
	}

	// Token: 0x06001399 RID: 5017 RVA: 0x00073A0C File Offset: 0x00071C0C
	public void Redo()
	{
		if (!this.CanRedo)
		{
			return;
		}
		this.undoStack.Add(this.StateJson());
		string state = this.redoStack[this.redoStack.Count - 1];
		this.redoStack.RemoveAt(this.redoStack.Count - 1);
		this.SetState(state);
	}

	// Token: 0x0600139A RID: 5018 RVA: 0x00073A6B File Offset: 0x00071C6B
	public void RevertEdits()
	{
		if (!this.HasEdits || this.editOriginal == null)
		{
			return;
		}
		this.BeginEdit();
		this.SetState(this.editOriginal);
	}

	// Token: 0x0600139B RID: 5019 RVA: 0x00073A90 File Offset: 0x00071C90
	private void SetState(string json)
	{
		DialogueSlotManager.EditState editState = JsonConvert.DeserializeObject<DialogueSlotManager.EditState>(json, DialogueSlotManager.EditJson);
		this.dialogueOutline.FrameCollection = editState.Frames;
		this.ApplySettings(this.dialogueOutline, editState.Settings);
		this.CamSlot.InitLighting((DialogueCameraSlot.LightingType)this.dialogueOutline.LightingType);
		this.ShowSceneType();
		this.ShowSoundTrack();
		this.RecountEdits();
		this.RebuildPreview();
		Action previewChanged = DialogueSlotManager.PreviewChanged;
		if (previewChanged == null)
		{
			return;
		}
		previewChanged();
	}

	// Token: 0x0600139C RID: 5020 RVA: 0x00073B0C File Offset: 0x00071D0C
	private void RecountEdits()
	{
		this.editedFrames.Clear();
		DialogueSlotManager.EditState editState = JsonConvert.DeserializeObject<DialogueSlotManager.EditState>(this.editOriginal, DialogueSlotManager.EditJson);
		Dictionary<int, string> dictionary = editState.Frames.ToDictionary((DialogueFrame f) => f.ID, new Func<DialogueFrame, string>(DialogueSlotManager.FrameKey));
		foreach (DialogueFrame dialogueFrame in this.dialogueOutline.FrameCollection)
		{
			string a;
			if (!dictionary.TryGetValue(dialogueFrame.ID, out a) || a != DialogueSlotManager.FrameKey(dialogueFrame))
			{
				this.editedFrames.Add(dialogueFrame.ID);
			}
		}
		this.deletedFrames.Clear();
		this.deletedFrames.AddRange(from f in editState.Frames
		select f.ID into id
		where !this.dialogueOutline.FrameCollection.Any((DialogueFrame f) => f.ID == id)
		select id);
		this.orderEdited = !(from f in editState.Frames
		select f.ID).SequenceEqual(from f in this.dialogueOutline.FrameCollection
		select f.ID);
		DialogueSlotManager.DialogueSettings s = this.SettingsOf(this.dialogueOutline);
		this.settingsEdited = (DialogueSlotManager.SettingsKey(editState.Settings) != DialogueSlotManager.SettingsKey(s));
		this.charactersEdited = (DialogueSlotManager.CharactersKey(editState.Settings) != DialogueSlotManager.CharactersKey(s));
		this.needsReload = this.LoadChanged();
	}

	// Token: 0x0600139D RID: 5021 RVA: 0x00073CD0 File Offset: 0x00071ED0
	private static string FrameKey(DialogueFrame frame)
	{
		JObject jobject = JObject.FromObject(frame, JsonSerializer.Create(DialogueSlotManager.EditJson));
		JArray jarray = jobject["SlotData"] as JArray;
		if (jarray != null)
		{
			foreach (JObject jobject2 in jarray.OfType<JObject>())
			{
				bool? flag = jobject2.Value<bool?>("OwnOffset");
				bool flag2 = true;
				if (!(flag.GetValueOrDefault() == flag2 & flag != null))
				{
					jobject2.Remove("OffsetPosition");
					jobject2.Remove("OffsetRotation");
					jobject2.Remove("Scale");
				}
			}
		}
		return jobject.ToString(Formatting.None, Array.Empty<JsonConverter>());
	}

	// Token: 0x0600139E RID: 5022 RVA: 0x00073D90 File Offset: 0x00071F90
	private static ComVector3 Copy(ComVector3 v)
	{
		if (v == null)
		{
			return null;
		}
		return new ComVector3(v.x, v.y, v.z);
	}

	// Token: 0x0600139F RID: 5023 RVA: 0x00073DB0 File Offset: 0x00071FB0
	public DialogueCharacter SlotCharacterData(int slotid)
	{
		if (this.previewRawCharacters == null)
		{
			return null;
		}
		return this.previewRawCharacters.FirstOrDefault((DialogueCharacter c) => c.SlotID == slotid);
	}

	// Token: 0x060013A0 RID: 5024 RVA: 0x00073DEB File Offset: 0x00071FEB
	public static bool HasStart(DialogueCharacter c)
	{
		return c != null && c.StartScale > 0f;
	}

	// Token: 0x060013A1 RID: 5025 RVA: 0x00073E00 File Offset: 0x00072000
	public void SetCharacterStart(int slotid, Vector3 offset, Vector3 rotation, float scale)
	{
		DialogueCharacter dialogueCharacter = this.SlotCharacterData(slotid);
		if (dialogueCharacter == null)
		{
			return;
		}
		dialogueCharacter.StartOffset = offset;
		dialogueCharacter.StartRotation = rotation;
		dialogueCharacter.StartScale = Mathf.Max(0.01f, scale);
		foreach (DialogueFrame dialogueFrame in this.dialogueOutline.FrameCollection)
		{
			if (dialogueFrame.SlotData != null)
			{
				foreach (SlotPosition slotPosition in dialogueFrame.SlotData)
				{
					if (slotPosition.SlotID == slotid && !slotPosition.OwnOffset)
					{
						DialogueSlotManager.TakeStart(slotPosition, dialogueCharacter);
					}
				}
			}
		}
	}

	// Token: 0x060013A2 RID: 5026 RVA: 0x00073EC8 File Offset: 0x000720C8
	public void SetCharacterName(int slotid, string name)
	{
		DialogueCharacter dialogueCharacter = this.SlotCharacterData(slotid);
		if (dialogueCharacter != null)
		{
			dialogueCharacter.NameOverride = (string.IsNullOrEmpty(name) ? null : name);
		}
	}

	// Token: 0x060013A3 RID: 5027 RVA: 0x00073EF4 File Offset: 0x000720F4
	public void SetSlotHidden(DialogueFrame frame, int slotid, bool hidden)
	{
		SlotPosition slotPosition = this.ShotFor(frame, slotid, true);
		if (slotPosition == null)
		{
			return;
		}
		slotPosition.Hidden = hidden;
		if (hidden)
		{
			slotPosition.OwnOffset = true;
		}
	}

	// Token: 0x060013A4 RID: 5028 RVA: 0x00073F20 File Offset: 0x00072120
	public void SetCharacter(int slotid, int npcID)
	{
		if (this.previewRawCharacters == null)
		{
			return;
		}
		DialogueCharacter dialogueCharacter = this.SlotCharacterData(slotid);
		if (dialogueCharacter != null)
		{
			dialogueCharacter.NPCID = npcID;
			return;
		}
		this.previewRawCharacters.Add(new DialogueCharacter
		{
			SlotID = slotid,
			NPCID = npcID
		});
		this.previewRawCharacters.Sort((DialogueCharacter a, DialogueCharacter b) => a.SlotID.CompareTo(b.SlotID));
		this.SetCharacterStart(slotid, Vector3.zero, Vector3.zero, 1f);
	}

	// Token: 0x060013A5 RID: 5029 RVA: 0x00073FA8 File Offset: 0x000721A8
	public bool SlotNeedsReload(int slotid)
	{
		if (this.previewRawCharacters == null)
		{
			return false;
		}
		int num;
		bool flag = this.loadedSlotNpcs.TryGetValue(slotid, out num);
		DialogueCharacter dialogueCharacter = this.SlotCharacterData(slotid);
		return flag != (dialogueCharacter != null) || (flag && num != dialogueCharacter.NPCID);
	}

	// Token: 0x060013A6 RID: 5030 RVA: 0x00073FF0 File Offset: 0x000721F0
	public void RemoveCharacter(int slotid)
	{
		if (this.previewRawCharacters != null)
		{
			this.previewRawCharacters.RemoveAll((DialogueCharacter c) => c.SlotID == slotid);
		}
	}

	// Token: 0x060013A7 RID: 5031 RVA: 0x0007402C File Offset: 0x0007222C
	public void UseStartingOffset(DialogueFrame frame, int slotid)
	{
		SlotPosition slotPosition = (frame.SlotData != null) ? frame.SlotData.Find((SlotPosition x) => x.SlotID == slotid) : null;
		if (slotPosition == null)
		{
			return;
		}
		slotPosition.OwnOffset = false;
		DialogueCharacter c = this.SlotCharacterData(slotid);
		if (DialogueSlotManager.HasStart(c))
		{
			DialogueSlotManager.TakeStart(slotPosition, c);
		}
	}

	// Token: 0x060013A8 RID: 5032 RVA: 0x00074090 File Offset: 0x00072290
	private static void TakeStart(SlotPosition slot, DialogueCharacter c)
	{
		slot.OffsetPosition = (DialogueSlotManager.Copy(c.StartOffset) ?? new ComVector3());
		slot.OffsetRotation = (DialogueSlotManager.Copy(c.StartRotation) ?? new ComVector3());
		slot.Scale = c.StartScale;
	}

	// Token: 0x060013A9 RID: 5033 RVA: 0x000740E0 File Offset: 0x000722E0
	private bool LoadChanged()
	{
		if (this.previewLoadKey == null || this.previewRawCharacters == null || this.dialogueOutline == null)
		{
			return false;
		}
		DialogueOutline d = new DialogueOutline
		{
			Characters = this.previewRawCharacters,
			FrameCollection = this.dialogueOutline.FrameCollection
		};
		this.ApplySettings(d, this.SettingsOf(this.dialogueOutline));
		return DialogueSlotManager.PreviewLoadKey(d) != this.previewLoadKey;
	}

	// Token: 0x060013AA RID: 5034 RVA: 0x00074150 File Offset: 0x00072350
	private void KeepLoadedCharacters()
	{
		this.previewRawCharacters = ((this.dialogueOutline.Characters != null) ? new List<DialogueCharacter>(this.dialogueOutline.Characters) : new List<DialogueCharacter>());
		this.loadedSlotNpcs.Clear();
		foreach (DialogueCharacter dialogueCharacter in from c in this.previewRawCharacters
		where string.IsNullOrEmpty(c.CutsceneName)
		select c)
		{
			this.loadedSlotNpcs[dialogueCharacter.SlotID] = dialogueCharacter.NPCID;
		}
	}

	// Token: 0x060013AB RID: 5035 RVA: 0x00074208 File Offset: 0x00072408
	public void ReloadWithEdits()
	{
		if (!this.PreviewReady || this.dialogueOutline == null)
		{
			return;
		}
		DialogueOutline d = new DialogueOutline
		{
			ID = this.dialogueOutline.ID,
			BackgroundPrefab = this.dialogueOutline.BackgroundPrefab,
			BackgroundBundle = this.dialogueOutline.BackgroundBundle,
			scenePostionOffset = this.dialogueOutline.scenePostionOffset,
			sceneRotation = this.dialogueOutline.sceneRotation,
			NPCAssets = this.dialogueOutline.NPCAssets,
			Characters = new List<DialogueCharacter>(this.previewRawCharacters ?? new List<DialogueCharacter>()),
			FrameCollection = JsonConvert.DeserializeObject<DialogueFrame[]>(JsonConvert.SerializeObject(this.dialogueOutline.FrameCollection, DialogueSlotManager.EditJson), DialogueSlotManager.EditJson)
		};
		this.ApplySettings(d, this.SettingsOf(this.dialogueOutline));
		DialogueSlotManager.CarriedEdits carriedEdits = new DialogueSlotManager.CarriedEdits
		{
			Original = this.editOriginal,
			Undo = new List<string>(this.undoStack),
			Redo = new List<string>(this.redoStack)
		};
		int dialogueID = this.DialogueID;
		int previewStartFrame = this.PreviewStartFrame;
		this.currentFrame = null;
		DialogueSlotManager.Close(false);
		this.carriedEdits = carriedEdits;
		this.previewReloadOutline = d;
		DialogueSlotManager.OpenInEditor(dialogueID, previewStartFrame);
	}

	// Token: 0x17000278 RID: 632
	// (get) Token: 0x060013AC RID: 5036 RVA: 0x00074346 File Offset: 0x00072546
	// (set) Token: 0x060013AD RID: 5037 RVA: 0x0007434D File Offset: 0x0007254D
	public static string PreviewShotsError { get; private set; }

	// Token: 0x17000279 RID: 633
	// (get) Token: 0x060013AE RID: 5038 RVA: 0x00074355 File Offset: 0x00072555
	public List<DialogueShot> PreviewShots
	{
		get
		{
			return DialogueSlotManager.previewShots;
		}
	}

	// Token: 0x060013AF RID: 5039 RVA: 0x0007435C File Offset: 0x0007255C
	private void LoadPreviewShots()
	{
		if (DialogueSlotManager.previewShots != null || DialogueSlotManager.previewShotsLoading)
		{
			return;
		}
		DialogueSlotManager.previewShotsLoading = true;
		base.StartCoroutine(this.LoadPreviewShotsRoutine());
	}

	// Token: 0x060013B0 RID: 5040 RVA: 0x00074380 File Offset: 0x00072580
	private IEnumerator LoadPreviewShotsRoutine()
	{
		using (UnityWebRequest www = UnityWebRequest.Get(Main.WebServiceURL + "/Utilities/GetDialogueShots"))
		{
			yield return www.SendWebRequest();
			DialogueSlotManager.previewShotsLoading = false;
			if (www.result != UnityWebRequest.Result.Success)
			{
				if (!DialogueSlotManager.LoadLocalShots())
				{
					DialogueSlotManager.PreviewShotsError = "The shot list isn't available (" + www.error + "): the web API may need updating, or its login can't read DialoguePositionGroups. A DialogueShots.json (DialogueEditor_ShotListJson.sql) works instead.";
				}
				Action previewChanged = DialogueSlotManager.PreviewChanged;
				if (previewChanged != null)
				{
					previewChanged();
				}
				yield break;
			}
			try
			{
				DialogueSlotManager.previewShots = JsonConvert.DeserializeObject<List<DialogueShot>>(www.downloadHandler.text);
				DialogueSlotManager.PreviewShotsError = null;
			}
			catch (Exception ex)
			{
				DialogueSlotManager.PreviewShotsError = "Couldn't read the shot list: " + ex.Message;
			}
		}
		UnityWebRequest www = null;
		Action previewChanged2 = DialogueSlotManager.PreviewChanged;
		if (previewChanged2 != null)
		{
			previewChanged2();
		}
		yield break;
		yield break;
	}

	// Token: 0x060013B1 RID: 5041 RVA: 0x00074388 File Offset: 0x00072588
	private static bool LoadLocalShots()
	{
		foreach (string text in new string[]
		{
			Path.Combine(Path.GetDirectoryName(Application.dataPath) ?? "", "DialogueShots.json"),
			Path.Combine(Application.persistentDataPath, "DialogueShots.json")
		})
		{
			if (File.Exists(text))
			{
				try
				{
					DialogueSlotManager.previewShots = JsonConvert.DeserializeObject<List<DialogueShot>>(File.ReadAllText(text));
					DialogueSlotManager.PreviewShotsError = "Shots from " + text + " (the web API's list isn't available).";
					return DialogueSlotManager.previewShots != null;
				}
				catch (Exception ex)
				{
					DialogueSlotManager.PreviewShotsError = "Couldn't read " + text + ": " + ex.Message;
					return false;
				}
			}
		}
		return false;
	}

	// Token: 0x060013B2 RID: 5042 RVA: 0x00074450 File Offset: 0x00072650
	public void UseShot(DialogueFrame frame, DialogueShot shot)
	{
		List<SlotPosition> list = new List<SlotPosition>();
		using (List<SlotPosition>.Enumerator enumerator = (shot.Slots ?? new List<SlotPosition>()).GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				SlotPosition s = enumerator.Current;
				SlotPosition slotPosition = (frame.SlotData != null) ? frame.SlotData.Find((SlotPosition x) => x.SlotID == s.SlotID) : null;
				DialogueCharacter c = this.SlotCharacterData(s.SlotID);
				if (slotPosition != null && !slotPosition.OwnOffset && DialogueSlotManager.HasStart(c))
				{
					slotPosition = null;
				}
				SlotPosition slotPosition2 = new SlotPosition
				{
					SlotID = s.SlotID,
					Position = ((s.Position != null) ? new ComVector3(s.Position.x, s.Position.y, s.Position.z) : new ComVector3()),
					Rotation = ((s.Rotation != null) ? new ComVector3(s.Rotation.x, s.Rotation.y, s.Rotation.z) : new ComVector3()),
					FOV = s.FOV,
					OffsetPosition = ((slotPosition != null && slotPosition.OffsetPosition != null) ? slotPosition.OffsetPosition : new ComVector3()),
					OffsetRotation = ((slotPosition != null && slotPosition.OffsetRotation != null) ? slotPosition.OffsetRotation : new ComVector3()),
					Scale = ((slotPosition != null) ? slotPosition.Scale : 1f),
					AudioPan = ((slotPosition != null) ? slotPosition.AudioPan : 0f),
					OwnOffset = (slotPosition != null && slotPosition.OwnOffset)
				};
				if (slotPosition == null && DialogueSlotManager.HasStart(c))
				{
					DialogueSlotManager.TakeStart(slotPosition2, c);
				}
				list.Add(slotPosition2);
			}
		}
		frame.SlotData = list;
		frame.ShotGroupID = shot.GroupID;
	}

	// Token: 0x1700027A RID: 634
	// (get) Token: 0x060013B3 RID: 5043 RVA: 0x00074688 File Offset: 0x00072888
	public static int ScenePointCount
	{
		get
		{
			return DialogueSlotPositioner.ScenePoints().Count;
		}
	}

	// Token: 0x1700027B RID: 635
	// (get) Token: 0x060013B4 RID: 5044 RVA: 0x00074694 File Offset: 0x00072894
	public static List<DialogueSlotPositioner.ScenePoint> ScenePoints
	{
		get
		{
			return DialogueSlotPositioner.ScenePoints();
		}
	}

	// Token: 0x060013B5 RID: 5045 RVA: 0x0007469C File Offset: 0x0007289C
	public static int? ShownScenePoint(int sceneIndex)
	{
		DialogueSlotPositioner.ScenePoint scenePoint;
		if (!DialogueSlotPositioner.FindScenePoint(sceneIndex, out scenePoint))
		{
			return null;
		}
		return new int?(scenePoint.Index);
	}

	// Token: 0x1700027C RID: 636
	// (get) Token: 0x060013B6 RID: 5046 RVA: 0x000746C8 File Offset: 0x000728C8
	public static bool HasDialogueScene
	{
		get
		{
			return DialogueScene.currentDialogueScene != null;
		}
	}

	// Token: 0x1700027D RID: 637
	// (get) Token: 0x060013B7 RID: 5047 RVA: 0x000746D5 File Offset: 0x000728D5
	public Camera PreviewCamera
	{
		get
		{
			if (!(this.CamSlot.ActiveCam != null))
			{
				return null;
			}
			return this.CamSlot.ActiveCam.GetComponent<Camera>();
		}
	}

	// Token: 0x1700027E RID: 638
	// (get) Token: 0x060013B8 RID: 5048 RVA: 0x000746FC File Offset: 0x000728FC
	public Transform PreviewStage
	{
		get
		{
			return this.SlotManager.transform;
		}
	}

	// Token: 0x1700027F RID: 639
	// (get) Token: 0x060013B9 RID: 5049 RVA: 0x00074709 File Offset: 0x00072909
	public int PreviewSlotCount
	{
		get
		{
			return this.SlotManager.SlotCount;
		}
	}

	// Token: 0x060013BA RID: 5050 RVA: 0x00074716 File Offset: 0x00072916
	public Transform PreviewSlot(int slotid)
	{
		return this.SlotManager.GetSlot(slotid);
	}

	// Token: 0x060013BB RID: 5051 RVA: 0x00074724 File Offset: 0x00072924
	public float PreviewStepLength(int slotid, string step)
	{
		DialogueSlot dialogueSlot = this.SlotManager.GetDialogueSlot(slotid);
		if (!(dialogueSlot != null))
		{
			return -1f;
		}
		return dialogueSlot.StepLength(step);
	}

	// Token: 0x060013BC RID: 5052 RVA: 0x00074754 File Offset: 0x00072954
	public List<KeyValuePair<string, string>> PreviewAnimationChoices(int slotid)
	{
		DialogueSlot dialogueSlot = this.SlotManager.GetDialogueSlot(slotid);
		if (!(dialogueSlot != null))
		{
			return new List<KeyValuePair<string, string>>();
		}
		return dialogueSlot.AnimationChoices();
	}

	// Token: 0x060013BD RID: 5053 RVA: 0x00074784 File Offset: 0x00072984
	public static DialogueFrameAction ActiveMove(DialogueSlotManager.PreviewFrame pf, DialogueFrame frame, int slotid, float local)
	{
		DialogueFrameAction result = null;
		float num = float.MinValue;
		foreach (DialogueFrameAction dialogueFrameAction in DialogueSlotManager.Actions(frame))
		{
			if (dialogueFrameAction.SlotID == slotid && DialogueSlotManager.HasMove(dialogueFrameAction))
			{
				float num2 = DialogueSlotManager.MoveStart(pf, frame, dialogueFrameAction);
				if (num2 <= local + 0.0001f && num2 >= num)
				{
					result = dialogueFrameAction;
					num = num2;
				}
			}
		}
		return result;
	}

	// Token: 0x060013BE RID: 5054 RVA: 0x000747E8 File Offset: 0x000729E8
	public SlotPosition ShotFor(DialogueFrame frame, int slotid, bool create)
	{
		if (frame.SlotData == null)
		{
			if (!create)
			{
				return null;
			}
			frame.SlotData = new List<SlotPosition>();
		}
		SlotPosition slotPosition = frame.SlotData.Find((SlotPosition x) => x.SlotID == slotid);
		if (slotPosition != null || !create)
		{
			return slotPosition;
		}
		Transform transform = (slotid == 0) ? this.CamSlot.ActiveCam : this.SlotManager.GetSlot(slotid);
		Transform transform2 = (slotid > 0 && transform != null && transform.childCount > 0) ? transform.GetChild(0) : null;
		Camera previewCamera = this.PreviewCamera;
		slotPosition = new SlotPosition
		{
			SlotID = slotid,
			Position = ((transform != null) ? transform.localPosition : Vector3.zero),
			Rotation = ((transform != null) ? transform.localEulerAngles : Vector3.zero),
			OffsetPosition = ((transform2 != null) ? transform2.localPosition : Vector3.zero),
			OffsetRotation = ((transform2 != null) ? transform2.localEulerAngles : Vector3.zero),
			Scale = ((transform2 != null) ? transform2.localScale.x : 1f),
			FOV = ((previewCamera != null) ? previewCamera.fieldOfView : 60f)
		};
		DialogueCharacter c = this.SlotCharacterData(slotid);
		if (slotid > 0 && DialogueSlotManager.HasStart(c))
		{
			DialogueSlotManager.TakeStart(slotPosition, c);
		}
		frame.SlotData.Add(slotPosition);
		frame.SlotData.Sort((SlotPosition a, SlotPosition b) => a.SlotID.CompareTo(b.SlotID));
		return slotPosition;
	}

	// Token: 0x060013BF RID: 5055 RVA: 0x000749C4 File Offset: 0x00072BC4
	public void SetSlotPose(DialogueFrame frame, int slotid, DialogueFrameAction move, Vector3 position, Quaternion rotation)
	{
		Transform slot = this.SlotManager.GetSlot(slotid);
		if (slot == null)
		{
			return;
		}
		if (move != null && move.TransitionData != null)
		{
			DialogueFrameTransition transitionData = move.TransitionData;
			Transform transform = (transitionData.Space == 1) ? null : ((transitionData.Space == 2) ? this.CamSlot.ActiveCam : this.SlotManager.transform);
			transitionData.Position = ((transform != null) ? transform.InverseTransformPoint(position) : position);
			transitionData.Rotation = ((transform != null) ? (Quaternion.Inverse(transform.rotation) * rotation) : rotation).eulerAngles;
			return;
		}
		SlotPosition slotPosition = this.ShotFor(frame, slotid, true);
		Transform parent = slot.parent;
		slotPosition.Position = ((parent != null) ? parent.InverseTransformPoint(position) : position);
		slotPosition.Rotation = ((parent != null) ? (Quaternion.Inverse(parent.rotation) * rotation) : rotation).eulerAngles;
	}

	// Token: 0x060013C0 RID: 5056 RVA: 0x00074AE4 File Offset: 0x00072CE4
	public float SlotScale(DialogueFrame frame, int slotid)
	{
		SlotPosition slotPosition = this.ShotFor(frame, slotid, false);
		if (slotPosition == null || slotPosition.Scale <= 0f)
		{
			return 1f;
		}
		return slotPosition.Scale;
	}

	// Token: 0x060013C1 RID: 5057 RVA: 0x00074B17 File Offset: 0x00072D17
	public void SetSlotScale(DialogueFrame frame, int slotid, float scale)
	{
		SlotPosition slotPosition = this.ShotFor(frame, slotid, true);
		slotPosition.Scale = scale;
		slotPosition.OwnOffset = true;
	}

	// Token: 0x060013C2 RID: 5058 RVA: 0x00074B30 File Offset: 0x00072D30
	public void TurnSlot(DialogueFrame frame, int slotid, DialogueFrameAction move, float degrees)
	{
		if (move != null && move.TransitionData != null)
		{
			Vector3 vector = move.TransitionData.Rotation;
			vector.y = Mathf.Repeat(vector.y + degrees, 360f);
			move.TransitionData.Rotation = vector;
			return;
		}
		SlotPosition slotPosition = this.ShotFor(frame, slotid, true);
		Vector3 vector2 = slotPosition.Rotation;
		vector2.y = Mathf.Repeat(vector2.y + degrees, 360f);
		slotPosition.Rotation = vector2;
	}

	// Token: 0x060013C3 RID: 5059 RVA: 0x00074BC0 File Offset: 0x00072DC0
	public void CaptureCamera(DialogueFrame frame, DialogueFrameAction move)
	{
		Transform activeCam = this.CamSlot.ActiveCam;
		Camera previewCamera = this.PreviewCamera;
		if (activeCam == null)
		{
			return;
		}
		if (move != null && move.TransitionData != null)
		{
			move.TransitionData.Position = activeCam.localPosition;
			move.TransitionData.Rotation = activeCam.localEulerAngles;
			if (previewCamera != null)
			{
				move.TransitionData.FOV = previewCamera.fieldOfView;
			}
			return;
		}
		SlotPosition slotPosition = this.ShotFor(frame, 0, true);
		DialogueSlotManager.SetCameraOffset(slotPosition, activeCam.localPosition, activeCam.localRotation);
		if (previewCamera != null)
		{
			slotPosition.FOV = previewCamera.fieldOfView;
		}
	}

	// Token: 0x060013C4 RID: 5060 RVA: 0x00074C70 File Offset: 0x00072E70
	public static void SetCameraOffset(SlotPosition shot, Vector3 position, Quaternion rotation)
	{
		Quaternion rotation2 = Quaternion.Euler(DialogueSlotManager.V(shot.Rotation));
		Vector3 vector = Quaternion.Inverse(rotation2) * (position - DialogueSlotManager.V(shot.Position));
		Quaternion a = Quaternion.Inverse(rotation2) * rotation;
		bool flag = vector.sqrMagnitude < 1E-06f && Quaternion.Angle(a, Quaternion.identity) < 0.01f;
		shot.OffsetPosition = (flag ? new ComVector3() : new ComVector3(vector.x, vector.y, vector.z));
		Vector3 eulerAngles = a.eulerAngles;
		shot.OffsetRotation = (flag ? new ComVector3() : new ComVector3(DialogueSlotManager.Wrap(eulerAngles.x), DialogueSlotManager.Wrap(eulerAngles.y), DialogueSlotManager.Wrap(eulerAngles.z)));
		shot.OwnOffset = !flag;
	}

	// Token: 0x060013C5 RID: 5061 RVA: 0x00074D4C File Offset: 0x00072F4C
	public bool CameraShotPose(DialogueFrame frame, out Vector3 position, out Quaternion rotation)
	{
		SlotPosition slotPosition = this.ShotFor(frame, 0, false);
		position = Vector3.zero;
		rotation = Quaternion.identity;
		if (slotPosition == null)
		{
			return false;
		}
		Quaternion quaternion = Quaternion.Euler(DialogueSlotManager.V(slotPosition.Rotation));
		position = DialogueSlotManager.V(slotPosition.Position);
		rotation = quaternion;
		if (slotPosition.OwnOffset)
		{
			position += quaternion * DialogueSlotManager.V(slotPosition.OffsetPosition);
			rotation = quaternion * Quaternion.Euler(DialogueSlotManager.V(slotPosition.OffsetRotation));
		}
		return true;
	}

	// Token: 0x060013C6 RID: 5062 RVA: 0x00074DEE File Offset: 0x00072FEE
	public void SetCameraShotPose(DialogueFrame frame, Vector3 position, Quaternion rotation)
	{
		DialogueSlotManager.SetCameraOffset(this.ShotFor(frame, 0, true), position, rotation);
	}

	// Token: 0x060013C7 RID: 5063 RVA: 0x00074E00 File Offset: 0x00073000
	public static void ClearCameraOffset(SlotPosition shot)
	{
		shot.OffsetPosition = new ComVector3();
		shot.OffsetRotation = new ComVector3();
		shot.OwnOffset = false;
	}

	// Token: 0x060013C8 RID: 5064 RVA: 0x00074E1F File Offset: 0x0007301F
	private static float Wrap(float degrees)
	{
		if (degrees <= 180f)
		{
			return degrees;
		}
		return degrees - 360f;
	}

	// Token: 0x060013C9 RID: 5065 RVA: 0x00074E34 File Offset: 0x00073034
	public Vector3 StagePivot(DialogueFrame frame)
	{
		Vector3 a = Vector3.zero;
		int num = 0;
		int num2 = 1;
		while (num2 <= 4 && num2 < this.SlotManager.SlotCount)
		{
			Transform slot = this.SlotManager.GetSlot(num2);
			if (!(slot == null) && slot.childCount != 0 && this.ShotFor(frame, num2, false) != null)
			{
				a += slot.GetChild(0).position;
				num++;
			}
			num2++;
		}
		if (num <= 0)
		{
			return this.SlotManager.transform.position;
		}
		return a / (float)num;
	}

	// Token: 0x060013CA RID: 5066 RVA: 0x00074EC0 File Offset: 0x000730C0
	public void MoveFrameStage(DialogueFrame frame, Vector3 delta, float yaw, Vector3 pivot)
	{
		Quaternion turn = Quaternion.AngleAxis(yaw, Vector3.up);
		Func<Vector3, Vector3> func = (Vector3 w) => pivot + turn * (w - pivot) + delta;
		int num = 1;
		while (num <= 4 && num < this.SlotManager.SlotCount)
		{
			Transform slot = this.SlotManager.GetSlot(num);
			if (!(slot == null))
			{
				SlotPosition slotPosition = this.ShotFor(frame, num, slot.childCount > 0);
				if (slotPosition != null)
				{
					Transform parent = slot.parent;
					Vector3 arg = (parent != null) ? parent.TransformPoint(DialogueSlotManager.V(slotPosition.Position)) : DialogueSlotManager.V(slotPosition.Position);
					Quaternion rhs = ((parent != null) ? parent.rotation : Quaternion.identity) * Quaternion.Euler(DialogueSlotManager.V(slotPosition.Rotation));
					Vector3 vector = func(arg);
					Quaternion quaternion = turn * rhs;
					slotPosition.Position = ((parent != null) ? parent.InverseTransformPoint(vector) : vector);
					slotPosition.Rotation = ((parent != null) ? (Quaternion.Inverse(parent.rotation) * quaternion) : quaternion).eulerAngles;
				}
			}
			num++;
		}
		Transform activeCam = this.CamSlot.ActiveCam;
		Transform transform = (activeCam != null) ? activeCam.parent : null;
		Vector3 vector2;
		Quaternion rhs2;
		if (this.CameraShotPose(frame, out vector2, out rhs2))
		{
			Vector3 arg2 = (transform != null) ? transform.TransformPoint(vector2) : vector2;
			Quaternion rhs3 = ((transform != null) ? transform.rotation : Quaternion.identity) * rhs2;
			Vector3 vector3 = func(arg2);
			Quaternion quaternion2 = turn * rhs3;
			this.SetCameraShotPose(frame, (transform != null) ? transform.InverseTransformPoint(vector3) : vector3, (transform != null) ? (Quaternion.Inverse(transform.rotation) * quaternion2) : quaternion2);
		}
		foreach (DialogueFrameAction dialogueFrameAction in DialogueSlotManager.Actions(frame))
		{
			DialogueFrameTransition transitionData = dialogueFrameAction.TransitionData;
			if (DialogueSlotManager.HasMove(dialogueFrameAction) && transitionData != null)
			{
				Transform transform2;
				if (dialogueFrameAction.SlotID == 0)
				{
					transform2 = transform;
				}
				else
				{
					if (transitionData.Space == 2)
					{
						goto IL_358;
					}
					transform2 = ((transitionData.Space == 1) ? null : this.SlotManager.transform);
				}
				Vector3 arg3 = (transform2 != null) ? transform2.TransformPoint(DialogueSlotManager.V(transitionData.Position)) : DialogueSlotManager.V(transitionData.Position);
				Quaternion rhs4 = ((transform2 != null) ? transform2.rotation : Quaternion.identity) * Quaternion.Euler(DialogueSlotManager.V(transitionData.Rotation));
				Vector3 vector4 = func(arg3);
				Quaternion quaternion3 = turn * rhs4;
				transitionData.Position = ((transform2 != null) ? transform2.InverseTransformPoint(vector4) : vector4);
				transitionData.Rotation = ((transform2 != null) ? (Quaternion.Inverse(transform2.rotation) * quaternion3) : quaternion3).eulerAngles;
			}
			IL_358:;
		}
		if (frame.OrbitOffset != null && Mathf.Abs(yaw) > 0.0001f)
		{
			Quaternion rotation = this.SlotManager.transform.rotation;
			Vector3 vector5 = Quaternion.Inverse(rotation) * (turn * (rotation * DialogueSlotManager.V(frame.OrbitOffset)));
			frame.OrbitOffset = new ComVector3(vector5.x, vector5.y, vector5.z);
		}
	}

	// Token: 0x060013CB RID: 5067 RVA: 0x000752A8 File Offset: 0x000734A8
	private DialogueLookAt LookAtFor(int slot)
	{
		Transform transform = (this.SlotManager != null && slot >= 1 && slot < this.SlotManager.SlotCount) ? this.SlotManager.GetSlot(slot) : null;
		if (transform == null)
		{
			return null;
		}
		DialogueLookAt component = transform.GetComponent<DialogueLookAt>();
		if (!(component != null))
		{
			return transform.gameObject.AddComponent<DialogueLookAt>();
		}
		return component;
	}

	// Token: 0x060013CC RID: 5068 RVA: 0x00075310 File Offset: 0x00073510
	private DialogueFocus FocusComponent()
	{
		DialogueFocus component = base.GetComponent<DialogueFocus>();
		if (!(component != null))
		{
			return base.gameObject.AddComponent<DialogueFocus>();
		}
		return component;
	}

	// Token: 0x060013CD RID: 5069 RVA: 0x0007533C File Offset: 0x0007353C
	private DialogueCameraFX CameraFXComponent()
	{
		DialogueCameraFX component = base.GetComponent<DialogueCameraFX>();
		if (!(component != null))
		{
			return base.gameObject.AddComponent<DialogueCameraFX>();
		}
		return component;
	}

	// Token: 0x060013CE RID: 5070 RVA: 0x00075366 File Offset: 0x00073566
	private void BeginCameraFX()
	{
		this.CameraFXComponent().Begin(this.DialogueCamera, SettingsManager.UseBloom || DialogueSlotManager.EditorMode);
	}

	// Token: 0x060013CF RID: 5071 RVA: 0x00075390 File Offset: 0x00073590
	private Transform ExtrasTarget(int target)
	{
		if (target == 0)
		{
			if (!(this.CamSlot != null))
			{
				return null;
			}
			return this.CamSlot.ActiveCam;
		}
		else
		{
			if (target < 1 || this.SlotManager == null || target >= this.SlotManager.SlotCount)
			{
				return null;
			}
			Transform slot = this.SlotManager.GetSlot(target);
			if (!(DialogueSpots.Character(slot) != null))
			{
				return null;
			}
			return DialogueSpots.Spot(slot, 1);
		}
	}

	// Token: 0x060013D0 RID: 5072 RVA: 0x00075404 File Offset: 0x00073604
	private bool LookPoint(DialogueLookAtData data, int self, out Transform root, out Vector3 local, out bool worldAxes)
	{
		Vector3 vector = new Vector3(data.OffsetX, data.OffsetY, data.OffsetZ);
		root = null;
		local = vector;
		worldAxes = false;
		if (data.Target > 0 && data.Target == self)
		{
			Transform transform = (this.SlotManager != null && self < this.SlotManager.SlotCount) ? this.SlotManager.GetSlot(self) : null;
			if (transform == null || DialogueSpots.Character(transform) == null)
			{
				return false;
			}
			Vector3 position = DialogueSpots.Spot(transform, 1).position;
			root = transform;
			worldAxes = !data.Track;
			local = (worldAxes ? (position - transform.position + vector) : (transform.InverseTransformPoint(position) + vector));
			return true;
		}
		else
		{
			if (data.Target == 0)
			{
				root = ((this.CamSlot != null) ? this.CamSlot.ActiveCam : null);
				return root != null;
			}
			if (data.Target < 1 || this.SlotManager == null || data.Target >= this.SlotManager.SlotCount)
			{
				return false;
			}
			Transform slot = this.SlotManager.GetSlot(data.Target);
			if (DialogueSpots.Character(slot) == null)
			{
				return false;
			}
			Transform transform2 = DialogueSpots.Spot(slot, data.Spot);
			root = slot;
			local = slot.InverseTransformPoint(transform2.position) + vector;
			return true;
		}
	}

	// Token: 0x060013D1 RID: 5073 RVA: 0x0007558C File Offset: 0x0007378C
	public bool SelfLookPose(int slot, DialogueLookAtData data, out Vector3 head, out Quaternion axes)
	{
		head = Vector3.zero;
		axes = Quaternion.identity;
		Transform transform = (this.SlotManager != null && slot >= 1 && slot < this.SlotManager.SlotCount) ? this.SlotManager.GetSlot(slot) : null;
		if (data == null || data.Target != slot || transform == null || DialogueSpots.Character(transform) == null)
		{
			return false;
		}
		head = DialogueSpots.Spot(transform, 1).position;
		DialogueLookAt component = transform.GetComponent<DialogueLookAt>();
		axes = ((!data.Track) ? Quaternion.identity : ((component != null) ? component.UnturnedRotation : transform.rotation));
		return true;
	}

	// Token: 0x17000280 RID: 640
	// (get) Token: 0x060013D2 RID: 5074 RVA: 0x0007564C File Offset: 0x0007384C
	private Camera DialogueCamera
	{
		get
		{
			if (!(this.CamSlot != null) || !(this.CamSlot.ActiveCam != null))
			{
				return null;
			}
			return this.CamSlot.ActiveCam.GetComponent<Camera>();
		}
	}

	// Token: 0x060013D3 RID: 5075 RVA: 0x00075684 File Offset: 0x00073884
	private int DialogueLayer()
	{
		int num = 1;
		while (this.SlotManager != null && num < this.SlotManager.SlotCount)
		{
			Transform transform = DialogueSpots.Character(this.SlotManager.GetSlot(num));
			if (transform != null)
			{
				return transform.gameObject.layer;
			}
			num++;
		}
		if (!(this.CamSlot != null) || !(this.CamSlot.ActiveCam != null))
		{
			return 0;
		}
		return this.CamSlot.ActiveCam.gameObject.layer;
	}

	// Token: 0x060013D4 RID: 5076 RVA: 0x00075714 File Offset: 0x00073914
	private Transform EffectAnchor(DialogueEffectData fx)
	{
		if (fx.Slot == 0)
		{
			if (!(this.CamSlot != null))
			{
				return null;
			}
			return this.CamSlot.ActiveCam;
		}
		else
		{
			Transform slot = (this.SlotManager != null && fx.Slot < this.SlotManager.SlotCount) ? this.SlotManager.GetSlot(fx.Slot) : null;
			if (!(DialogueSpots.Character(slot) != null))
			{
				return null;
			}
			return DialogueSpots.Spot(slot, fx.Spot);
		}
	}

	// Token: 0x060013D5 RID: 5077 RVA: 0x00075798 File Offset: 0x00073998
	private void PlaceEffect(GameObject go, DialogueEffectData fx, Transform anchor)
	{
		Transform transform = (fx.Slot > 0) ? DialogueSpots.Character(this.SlotManager.GetSlot(fx.Slot)) : null;
		Quaternion rotation = (transform != null) ? transform.rotation : anchor.rotation;
		go.transform.SetPositionAndRotation(anchor.position + rotation * new Vector3(fx.OffsetX, fx.OffsetY, fx.OffsetZ), rotation);
	}

	// Token: 0x060013D6 RID: 5078 RVA: 0x00075814 File Offset: 0x00073A14
	private GameObject SpawnEffect(DialogueEffectData fx)
	{
		SpellFXContainer spellFXContainer = SpellFXContainer.mInstance;
		if (fx == null || string.IsNullOrEmpty(fx.Name) || spellFXContainer == null || !spellFXContainer.IsReady)
		{
			return null;
		}
		Transform transform = this.EffectAnchor(fx);
		if (transform == null)
		{
			return null;
		}
		GameObject gameObject = spellFXContainer.LoadAsset(fx.Name);
		if (gameObject == null)
		{
			Debug.LogWarning(string.Concat(new string[]
			{
				"Dialogue ",
				((this.dialogueOutline != null) ? this.dialogueOutline.ID : 0).ToString(),
				": no effect named ",
				fx.Name,
				" in the Characters bundle."
			}));
			return null;
		}
		GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject);
		gameObject2.SetLayerRecursively(this.DialogueLayer());
		gameObject2.transform.localScale = gameObject.transform.localScale * Mathf.Max(0.01f, fx.Scale);
		this.PlaceEffect(gameObject2, fx, transform);
		gameObject2.transform.SetParent(fx.Follow ? transform : this.Container.transform, true);
		return gameObject2;
	}

	// Token: 0x060013D7 RID: 5079 RVA: 0x00075934 File Offset: 0x00073B34
	private void StopExtras()
	{
		int num = 1;
		while (this.SlotManager != null && num < this.SlotManager.SlotCount)
		{
			Transform slot = this.SlotManager.GetSlot(num);
			DialogueLookAt dialogueLookAt = (slot != null) ? slot.GetComponent<DialogueLookAt>() : null;
			if (dialogueLookAt != null)
			{
				dialogueLookAt.Stop();
			}
			num++;
		}
		DialogueFocus component = base.GetComponent<DialogueFocus>();
		if (component != null)
		{
			component.Stop();
		}
		DialogueCameraFX component2 = base.GetComponent<DialogueCameraFX>();
		if (component2 != null)
		{
			component2.Stop();
		}
		this.UnloadStills();
		foreach (DialogueSlotManager.PreviewEffect previewEffect in this.previewEffects.Values)
		{
			if (previewEffect.Go != null)
			{
				UnityEngine.Object.Destroy(previewEffect.Go);
			}
		}
		this.previewEffects.Clear();
		this.previewLookPoints.Clear();
		this.previewLookFixed.Clear();
	}

	// Token: 0x060013D8 RID: 5080 RVA: 0x00075A4C File Offset: 0x00073C4C
	public static float LookReleaseBlend(DialogueFrameAction action)
	{
		if (action.AnimationBlendTime <= 0f)
		{
			return 0.4f;
		}
		return action.AnimationBlendTime;
	}

	// Token: 0x060013D9 RID: 5081 RVA: 0x00075A68 File Offset: 0x00073C68
	private void ReleaseLooks()
	{
		int num = 1;
		while (this.SlotManager != null && num < this.SlotManager.SlotCount && num <= 4)
		{
			Transform slot = this.SlotManager.GetSlot(num);
			DialogueLookAt dialogueLookAt = (slot != null) ? slot.GetComponent<DialogueLookAt>() : null;
			if (dialogueLookAt != null)
			{
				dialogueLookAt.Driven = false;
				dialogueLookAt.Release(0.4f);
			}
			num++;
		}
	}

	// Token: 0x060013DA RID: 5082 RVA: 0x00075AD8 File Offset: 0x00073CD8
	private void RunActionExtras(DialogueFrame frame, DialogueFrameAction action, bool withLook = true)
	{
		DialogueActionExtras dialogueActionExtras = DialogueActionExtras.Get(action);
		if (withLook)
		{
			this.RunLook(action);
		}
		if (dialogueActionExtras == null)
		{
			return;
		}
		this.RunOtherExtras(dialogueActionExtras);
	}

	// Token: 0x060013DB RID: 5083 RVA: 0x00075B04 File Offset: 0x00073D04
	private void RunLook(DialogueFrameAction action)
	{
		DialogueActionExtras dialogueActionExtras = DialogueActionExtras.Get(action);
		if (action.SlotID > 0)
		{
			DialogueLookAtData dialogueLookAtData = (dialogueActionExtras != null) ? dialogueActionExtras.LookAt : null;
			Transform slot = this.SlotManager.GetSlot(action.SlotID);
			DialogueLookAt dialogueLookAt = (dialogueLookAtData != null && dialogueLookAtData.Target >= 0) ? this.LookAtFor(action.SlotID) : ((slot != null) ? slot.GetComponent<DialogueLookAt>() : null);
			if (dialogueLookAt != null)
			{
				dialogueLookAt.Driven = false;
				if (dialogueLookAtData == null)
				{
					dialogueLookAt.Release(DialogueSlotManager.LookReleaseBlend(action));
					return;
				}
				if (dialogueLookAtData.Target < 0)
				{
					dialogueLookAt.Release(dialogueLookAtData.Blend);
					return;
				}
				bool flag = dialogueLookAtData.Target == action.SlotID;
				Transform root;
				Vector3 local;
				bool worldAxes;
				if (this.LookPoint(dialogueLookAtData, action.SlotID, out root, out local, out worldAxes))
				{
					dialogueLookAt.Look(root, local, dialogueLookAtData.Track || flag, dialogueLookAtData.Body, dialogueLookAtData.Blend, worldAxes);
				}
			}
		}
	}

	// Token: 0x060013DC RID: 5084 RVA: 0x00075BEC File Offset: 0x00073DEC
	private void RunOtherExtras(DialogueActionExtras extras)
	{
		if (extras.Focus != null)
		{
			DialogueFocus dialogueFocus = this.FocusComponent();
			dialogueFocus.Driven = false;
			if (extras.Focus.Target < 0)
			{
				dialogueFocus.Release(extras.Focus.Blend);
			}
			else if (SettingsManager.UseDepthOfField || DialogueSlotManager.EditorMode)
			{
				dialogueFocus.Focus(this.DialogueCamera, this.ExtrasTarget(extras.Focus.Target), extras.Focus);
			}
		}
		if (extras.Bloom != null || extras.Vignette != null || extras.Still != null)
		{
			DialogueCameraFX dialogueCameraFX = this.CameraFXComponent();
			dialogueCameraFX.Driven = false;
			if (dialogueCameraFX.Camera == null)
			{
				dialogueCameraFX.Begin(this.DialogueCamera, SettingsManager.UseBloom || DialogueSlotManager.EditorMode);
			}
			if (extras.Bloom != null)
			{
				dialogueCameraFX.SetBloom(extras.Bloom);
			}
			if (extras.Vignette != null)
			{
				dialogueCameraFX.SetVignette(extras.Vignette);
			}
			if (extras.Still != null)
			{
				dialogueCameraFX.SetStill(extras.Still);
			}
		}
		if (extras.Effect != null)
		{
			GameObject gameObject = this.SpawnEffect(extras.Effect);
			if (gameObject != null)
			{
				UnityEngine.Object.Destroy(gameObject, extras.Effect.Lifetime);
			}
		}
	}

	// Token: 0x060013DD RID: 5085 RVA: 0x00075D28 File Offset: 0x00073F28
	private List<KeyValuePair<float, DialogueFrameAction>> ExtrasUpTo(int p, float local)
	{
		List<KeyValuePair<float, DialogueFrameAction>> list = new List<KeyValuePair<float, DialogueFrameAction>>();
		for (int i = 0; i <= p; i++)
		{
			DialogueSlotManager.PreviewFrame previewFrame = this.PreviewTimeline[i];
			DialogueFrame dialogueFrame = this.dialogueOutline.FrameCollection[previewFrame.Index];
			if (dialogueFrame.FrameType == DialogueFrameType.DialogOnly)
			{
				foreach (DialogueFrameAction dialogueFrameAction in DialogueSlotManager.Actions(dialogueFrame))
				{
					if (DialogueActionExtras.Get(dialogueFrameAction) != null)
					{
						float num = DialogueSlotManager.KeyTime(previewFrame, dialogueFrame, dialogueFrameAction);
						if (i != p || num <= local)
						{
							list.Add(new KeyValuePair<float, DialogueFrameAction>(previewFrame.Start + num, dialogueFrameAction));
						}
					}
				}
			}
		}
		return (from x in list
		orderby x.Key
		select x).ToList<KeyValuePair<float, DialogueFrameAction>>();
	}

	// Token: 0x060013DE RID: 5086 RVA: 0x00075DF4 File Offset: 0x00073FF4
	private void PreviewExtras(int p, float local, bool live)
	{
		float num = this.PreviewTimeline[p].Start + local;
		List<KeyValuePair<float, DialogueFrameAction>> list = this.ExtrasUpTo(p, local);
		int num2 = 1;
		while (this.SlotManager != null && num2 < this.SlotManager.SlotCount && num2 <= 4)
		{
			Vector3 zero = Vector3.zero;
			float num3 = 0f;
			float num4 = 0f;
			if (p > 0)
			{
				this.PreviewLookState(num2, p - 1, this.PreviewTimeline[p - 1].Length, Vector3.zero, 0f, 0f, ref zero, ref num3, ref num4);
			}
			this.PreviewLookState(num2, p, local, zero, num3, num4, ref zero, ref num3, ref num4);
			Transform slot = this.SlotManager.GetSlot(num2);
			bool flag = num3 > 0.0001f || num4 > 0.0001f;
			DialogueLookAt dialogueLookAt = flag ? this.LookAtFor(num2) : ((slot != null) ? slot.GetComponent<DialogueLookAt>() : null);
			if (!(dialogueLookAt == null))
			{
				dialogueLookAt.Driven = true;
				if (!flag)
				{
					if (dialogueLookAt.Active)
					{
						dialogueLookAt.Stop();
					}
				}
				else
				{
					dialogueLookAt.DrivenPoint = zero;
					dialogueLookAt.DrivenWeight = num3;
					dialogueLookAt.DrivenBodyWeight = num4;
					dialogueLookAt.Body = (num4 > 0f);
					dialogueLookAt.Active = true;
				}
			}
			num2++;
		}
		DialogueFocus dialogueFocus = this.FocusComponent();
		dialogueFocus.Driven = true;
		DialogueFocusData dialogueFocusData = null;
		float num5 = 0f;
		float num6 = 0f;
		bool flag2 = false;
		foreach (KeyValuePair<float, DialogueFrameAction> keyValuePair in list)
		{
			DialogueFocusData focus = DialogueActionExtras.Get(keyValuePair.Value).Focus;
			if (focus != null)
			{
				if (focus.Target < 0)
				{
					if (dialogueFocusData != null && !flag2)
					{
						flag2 = true;
						num5 = keyValuePair.Key;
						num6 = focus.Blend;
					}
				}
				else
				{
					dialogueFocusData = focus;
					flag2 = false;
					num5 = keyValuePair.Key;
				}
			}
		}
		Transform transform = (dialogueFocusData != null) ? this.ExtrasTarget(dialogueFocusData.Target) : null;
		if (transform == null || (flag2 && num - num5 >= num6))
		{
			if (dialogueFocus.Active)
			{
				dialogueFocus.Stop();
			}
		}
		else
		{
			dialogueFocus.Focus(this.DialogueCamera, transform, dialogueFocusData);
			dialogueFocus.Releasing = flag2;
			dialogueFocus.Blend = (flag2 ? num6 : dialogueFocusData.Blend);
			dialogueFocus.Elapsed = num - num5;
		}
		DialogueCameraFX dialogueCameraFX = this.CameraFXComponent();
		if (dialogueCameraFX.Camera == null)
		{
			dialogueCameraFX.Begin(this.DialogueCamera, true);
		}
		dialogueCameraFX.Camera = this.DialogueCamera;
		dialogueCameraFX.Driven = true;
		dialogueCameraFX.DrivenBloom = DialogueSlotManager.PreviewBloom(list, num);
		dialogueCameraFX.DrivenVignette = DialogueSlotManager.PreviewTrack(list, num, 0f, delegate(DialogueActionExtras x)
		{
			if (x.Vignette != null)
			{
				return new Vector2?(new Vector2(Mathf.Clamp01(x.Vignette.Intensity), x.Vignette.Blend));
			}
			return null;
		});
		DialogueSlotManager.PreviewStill(list, num, dialogueCameraFX);
		this.PreviewEffects(p, num, live);
	}

	// Token: 0x060013DF RID: 5087 RVA: 0x00076100 File Offset: 0x00074300
	private static Vector4 PreviewBloom(List<KeyValuePair<float, DialogueFrameAction>> events, float time)
	{
		Vector4 from = Vector4.zero;
		Vector4 to = Vector4.zero;
		float num = 0f;
		float blend = 0f;
		foreach (KeyValuePair<float, DialogueFrameAction> keyValuePair in events)
		{
			DialogueBloomData bloom = DialogueActionExtras.Get(keyValuePair.Value).Bloom;
			if (bloom != null)
			{
				from = DialogueCameraFX.BlendBloom(from, to, keyValuePair.Key - num, blend);
				to = DialogueCameraFX.BloomState(bloom);
				blend = bloom.Blend;
				num = keyValuePair.Key;
			}
		}
		return DialogueCameraFX.BlendBloom(from, to, time - num, blend);
	}

	// Token: 0x060013E0 RID: 5088 RVA: 0x000761B0 File Offset: 0x000743B0
	private static void PreviewStill(List<KeyValuePair<float, DialogueFrameAction>> events, float time, DialogueCameraFX fx)
	{
		string text = null;
		DialogueStillData drivenStillData = null;
		float from = 0f;
		float to = 0f;
		float num = 0f;
		float blend = 0f;
		foreach (KeyValuePair<float, DialogueFrameAction> keyValuePair in events)
		{
			DialogueStillData still = DialogueActionExtras.Get(keyValuePair.Value).Still;
			if (still != null)
			{
				float num2 = DialogueCameraFX.Blend(from, to, keyValuePair.Key - num, blend);
				bool flag = string.IsNullOrEmpty(still.Image);
				from = ((flag || still.Image == text) ? num2 : 0f);
				if (!flag)
				{
					text = still.Image;
					drivenStillData = still;
				}
				to = (flag ? 0f : 1f);
				blend = still.Blend;
				num = keyValuePair.Key;
			}
		}
		fx.DrivenStill = text;
		fx.DrivenStillData = drivenStillData;
		fx.DrivenStillAlpha = DialogueCameraFX.Blend(from, to, time - num, blend);
	}

	// Token: 0x060013E1 RID: 5089 RVA: 0x000762C4 File Offset: 0x000744C4
	private static float PreviewTrack(List<KeyValuePair<float, DialogueFrameAction>> events, float time, float start, Func<DialogueActionExtras, Vector2?> pick)
	{
		float from = start;
		float to = start;
		float num = 0f;
		float blend = 0f;
		foreach (KeyValuePair<float, DialogueFrameAction> keyValuePair in events)
		{
			Vector2? vector = pick(DialogueActionExtras.Get(keyValuePair.Value));
			if (vector != null)
			{
				from = DialogueCameraFX.Blend(from, to, keyValuePair.Key - num, blend);
				to = vector.Value.x;
				blend = vector.Value.y;
				num = keyValuePair.Key;
			}
		}
		return DialogueCameraFX.Blend(from, to, time - num, blend);
	}

	// Token: 0x060013E2 RID: 5090 RVA: 0x0007637C File Offset: 0x0007457C
	private void PreviewLookState(int slot, int q, float local, Vector3 startPoint, float startWeight, float startBody, ref Vector3 point, ref float weight, ref float bodyWeight)
	{
		DialogueSlotManager.PreviewFrame f = this.PreviewTimeline[q];
		DialogueFrame frame = this.dialogueOutline.FrameCollection[f.Index];
		point = startPoint;
		weight = startWeight;
		bodyWeight = startBody;
		if (frame.FrameType != DialogueFrameType.DialogOnly)
		{
			weight = (bodyWeight = 0f);
			return;
		}
		DialogueFrameAction[] actions = DialogueSlotManager.Actions(frame);
		List<int> list = (from i in Enumerable.Range(0, actions.Length)
		where actions[i].SlotID == slot
		orderby DialogueSlotManager.LookTime(f, frame, actions[i])
		select i).ToList<int>();
		float segStart = 0f;
		float segBlend = 0.4f;
		Vector3 cp = point;
		Vector3 fromPoint = point;
		Vector3 target = point;
		float cw = weight;
		float fromWeight = weight;
		float cb = bodyWeight;
		float fromBody = bodyWeight;
		float bodyTarget = 0f;
		bool looking = false;
		Action<float> action = delegate(float t)
		{
			float num3 = (segBlend > 0f) ? Mathf.Clamp01((t - segStart) / segBlend) : 1f;
			num3 = num3 * num3 * (3f - 2f * num3);
			if (looking)
			{
				cp = ((fromWeight > 0f || fromBody > 0f) ? Vector3.Lerp(fromPoint, target, num3) : target);
				cw = Mathf.Lerp(fromWeight, 1f, num3);
			}
			else
			{
				cp = fromPoint;
				cw = fromWeight * (1f - num3);
			}
			cb = Mathf.Lerp(fromBody, looking ? bodyTarget : 0f, num3);
		};
		foreach (int num in list)
		{
			float num2 = DialogueSlotManager.LookTime(f, frame, actions[num]);
			if (num2 > local)
			{
				break;
			}
			action(num2);
			DialogueActionExtras dialogueActionExtras = DialogueActionExtras.Get(actions[num]);
			DialogueLookAtData dialogueLookAtData = (dialogueActionExtras != null) ? dialogueActionExtras.LookAt : null;
			fromPoint = cp;
			fromWeight = cw;
			fromBody = cb;
			segStart = num2;
			Vector3 target2;
			if (dialogueLookAtData != null && dialogueLookAtData.Target >= 0 && this.PreviewLookPoint(slot, q, num, dialogueLookAtData, out target2))
			{
				looking = true;
				target = target2;
				segBlend = dialogueLookAtData.Blend;
				bodyTarget = (dialogueLookAtData.Body ? 1f : 0f);
			}
			else
			{
				looking = false;
				segBlend = ((dialogueLookAtData != null) ? dialogueLookAtData.Blend : DialogueSlotManager.LookReleaseBlend(actions[num]));
			}
		}
		action(local);
		point = cp;
		weight = cw;
		bodyWeight = cb;
	}

	// Token: 0x060013E3 RID: 5091 RVA: 0x0007662C File Offset: 0x0007482C
	private bool PreviewLookPoint(int slot, int q, int action, DialogueLookAtData data, out Vector3 world)
	{
		world = Vector3.zero;
		Transform transform;
		Vector3 vector;
		bool flag;
		if (!this.LookPoint(data, slot, out transform, out vector, out flag) || transform == null)
		{
			return false;
		}
		string key = string.Concat(new string[]
		{
			slot.ToString(),
			"/",
			this.PreviewTimeline[q].Index.ToString(),
			"/",
			action.ToString(),
			"/",
			JsonConvert.SerializeObject(data)
		});
		Vector3 vector2;
		if (this.previewLookPoints.TryGetValue(key, out vector2))
		{
			vector = vector2;
		}
		else
		{
			if (this.previewLookPoints.Count > 200)
			{
				this.previewLookPoints.Clear();
			}
			this.previewLookPoints[key] = vector;
		}
		world = (flag ? (transform.position + vector) : transform.TransformPoint(vector));
		if (!data.Track && data.Target != slot)
		{
			Vector3 vector3;
			if (!this.previewLookFixed.TryGetValue(key, out vector3))
			{
				if (this.previewLookFixed.Count > 200)
				{
					this.previewLookFixed.Clear();
				}
				vector3 = (this.previewLookFixed[key] = world);
			}
			world = vector3;
		}
		return true;
	}

	// Token: 0x060013E4 RID: 5092 RVA: 0x0007677C File Offset: 0x0007497C
	private void PreviewEffects(int p, float time, bool live)
	{
		foreach (DialogueSlotManager.PreviewEffect previewEffect in this.previewEffects.Values)
		{
			previewEffect.Seen = false;
		}
		for (int i = p; i >= 0; i--)
		{
			DialogueSlotManager.PreviewFrame previewFrame = this.PreviewTimeline[i];
			if (time - (previewFrame.Start + previewFrame.Length) > 30f)
			{
				break;
			}
			DialogueFrame dialogueFrame = this.dialogueOutline.FrameCollection[previewFrame.Index];
			if (dialogueFrame.FrameType == DialogueFrameType.DialogOnly)
			{
				DialogueFrameAction[] array = DialogueSlotManager.Actions(dialogueFrame);
				for (int j = 0; j < array.Length; j++)
				{
					DialogueActionExtras dialogueActionExtras = DialogueActionExtras.Get(array[j]);
					DialogueEffectData dialogueEffectData = (dialogueActionExtras != null) ? dialogueActionExtras.Effect : null;
					if (dialogueEffectData != null && !string.IsNullOrEmpty(dialogueEffectData.Name))
					{
						float num = time - (previewFrame.Start + DialogueSlotManager.KeyTime(previewFrame, dialogueFrame, array[j]));
						if (num >= 0f && num < dialogueEffectData.Lifetime)
						{
							string key = string.Concat(new string[]
							{
								i.ToString(),
								"/",
								j.ToString(),
								"/",
								dialogueEffectData.Name
							});
							DialogueSlotManager.PreviewEffect previewEffect2;
							if (!this.previewEffects.TryGetValue(key, out previewEffect2) || previewEffect2.Go == null)
							{
								GameObject gameObject = this.SpawnEffect(dialogueEffectData);
								if (gameObject == null)
								{
									goto IL_24D;
								}
								previewEffect2 = new DialogueSlotManager.PreviewEffect
								{
									Go = gameObject
								};
								this.previewEffects[key] = previewEffect2;
							}
							previewEffect2.Seen = true;
							if (live)
							{
								if (!previewEffect2.Playing)
								{
									foreach (ParticleSystem particleSystem in DialogueSlotManager.RootParticleSystems(previewEffect2.Go))
									{
										particleSystem.Play(true);
									}
									previewEffect2.Playing = true;
								}
							}
							else
							{
								Transform transform = this.EffectAnchor(dialogueEffectData);
								if (transform != null)
								{
									this.PlaceEffect(previewEffect2.Go, dialogueEffectData, transform);
								}
								previewEffect2.Playing = false;
								foreach (ParticleSystem particleSystem2 in DialogueSlotManager.RootParticleSystems(previewEffect2.Go))
								{
									particleSystem2.Simulate(num, true, true, true);
								}
							}
						}
					}
					IL_24D:;
				}
			}
		}
		foreach (string key2 in (from x in this.previewEffects
		where !x.Value.Seen
		select x.Key).ToList<string>())
		{
			if (this.previewEffects[key2].Go != null)
			{
				UnityEngine.Object.Destroy(this.previewEffects[key2].Go);
			}
			this.previewEffects.Remove(key2);
		}
	}

	// Token: 0x060013E5 RID: 5093 RVA: 0x00076AE4 File Offset: 0x00074CE4
	private static IEnumerable<ParticleSystem> RootParticleSystems(GameObject go)
	{
		return from ps in go.GetComponentsInChildren<ParticleSystem>(true)
		where ps.transform.parent == null || ps.transform.parent.GetComponentInParent<ParticleSystem>() == null
		select ps;
	}

	// Token: 0x060013E6 RID: 5094 RVA: 0x00076B11 File Offset: 0x00074D11
	public static bool IsNewFrame(int frameID)
	{
		return frameID >= 2000000000;
	}

	// Token: 0x060013E7 RID: 5095 RVA: 0x00076B20 File Offset: 0x00074D20
	private int NextNewFrameID()
	{
		int num = 2000000000;
		foreach (DialogueFrame dialogueFrame in this.dialogueOutline.FrameCollection)
		{
			num = Mathf.Max(num, dialogueFrame.ID + 1);
		}
		return num;
	}

	// Token: 0x060013E8 RID: 5096 RVA: 0x00076B64 File Offset: 0x00074D64
	public void ResetFrame(DialogueFrame frame)
	{
		DialogueFrame obj = new DialogueFrame();
		foreach (FieldInfo fieldInfo in typeof(DialogueFrame).GetFields(BindingFlags.Instance | BindingFlags.Public))
		{
			if (!fieldInfo.IsInitOnly && !fieldInfo.IsNotSerialized && !DialogueSlotManager.ResetKeeps.Contains(fieldInfo.Name))
			{
				fieldInfo.SetValue(frame, fieldInfo.GetValue(obj));
			}
		}
		frame.FrameActions = new DialogueFrameAction[0];
		frame.Choices = null;
		if (frame.SlotData == null)
		{
			return;
		}
		foreach (SlotPosition slotPosition in frame.SlotData.ToList<SlotPosition>())
		{
			if (slotPosition.OwnOffset)
			{
				if (slotPosition.SlotID == 0)
				{
					DialogueSlotManager.ClearCameraOffset(slotPosition);
				}
				else if (DialogueSlotManager.HasStart(this.SlotCharacterData(slotPosition.SlotID)))
				{
					this.UseStartingOffset(frame, slotPosition.SlotID);
				}
			}
		}
	}

	// Token: 0x060013E9 RID: 5097 RVA: 0x00076C6C File Offset: 0x00074E6C
	public DialogueFrame AddFrame(int afterIndex, bool duplicate)
	{
		DialogueFrame[] frameCollection = this.dialogueOutline.FrameCollection;
		afterIndex = Mathf.Clamp(afterIndex, 0, frameCollection.Length - 1);
		DialogueFrame dialogueFrame = frameCollection[afterIndex];
		DialogueFrame dialogueFrame2 = JsonConvert.DeserializeObject<DialogueFrame>(JsonConvert.SerializeObject(dialogueFrame, DialogueSlotManager.EditJson), DialogueSlotManager.EditJson);
		DialogueFrame dialogueFrame3;
		if (duplicate)
		{
			dialogueFrame3 = dialogueFrame2;
			foreach (DialogueFrameAction dialogueFrameAction in DialogueSlotManager.Actions(dialogueFrame3))
			{
				if (dialogueFrameAction.TransitionID > 0)
				{
					dialogueFrameAction.TransitionID = 0;
				}
			}
		}
		else
		{
			dialogueFrame3 = new DialogueFrame
			{
				FrameType = DialogueFrameType.DialogOnly,
				DialogueName = dialogueFrame.DialogueName,
				DialogueTitle = dialogueFrame.DialogueTitle,
				DialogueText = "",
				alignment = dialogueFrame.alignment,
				BubblePosition = dialogueFrame.BubblePosition,
				BubbleStyle = dialogueFrame.BubbleStyle,
				TextAlignment = dialogueFrame.TextAlignment,
				TextTyper = dialogueFrame.TextTyper,
				TyperSpeed = dialogueFrame.TyperSpeed,
				dialogueScenePosition = dialogueFrame.dialogueScenePosition,
				dialogueSceneRotation = dialogueFrame.dialogueSceneRotation,
				SlotData = dialogueFrame2.SlotData,
				ShotGroupID = dialogueFrame.ShotGroupID,
				FrameActions = new DialogueFrameAction[0]
			};
		}
		dialogueFrame3.ID = this.NextNewFrameID();
		dialogueFrame3.NextFrameID = (duplicate ? dialogueFrame3.NextFrameID : 0);
		if (dialogueFrame.HasChoices)
		{
			DialogueChoice dialogueChoice = dialogueFrame.Choices[Mathf.Clamp(this.PreviewChoice(dialogueFrame), 0, dialogueFrame.Choices.Length - 1)];
			if (dialogueChoice.NextFrameID != 0)
			{
				if (!dialogueFrame3.HasChoices)
				{
					dialogueFrame3.NextFrameID = dialogueChoice.NextFrameID;
				}
				dialogueChoice.NextFrameID = dialogueFrame3.ID;
			}
		}
		else if (dialogueFrame.NextFrameID != 0)
		{
			if (!dialogueFrame3.HasChoices)
			{
				dialogueFrame3.NextFrameID = dialogueFrame.NextFrameID;
			}
			dialogueFrame.NextFrameID = dialogueFrame3.ID;
		}
		List<DialogueFrame> list = frameCollection.ToList<DialogueFrame>();
		list.Insert(afterIndex + 1, dialogueFrame3);
		this.dialogueOutline.FrameCollection = list.ToArray();
		return dialogueFrame3;
	}

	// Token: 0x060013EA RID: 5098 RVA: 0x00076E60 File Offset: 0x00075060
	public string CopyAction(DialogueFrameAction action)
	{
		if (action == null)
		{
			return null;
		}
		return JsonConvert.SerializeObject(action, DialogueSlotManager.EditJson);
	}

	// Token: 0x060013EB RID: 5099 RVA: 0x00076E74 File Offset: 0x00075074
	public DialogueFrameAction PasteAction(string copied, DialogueFrame frame, float at)
	{
		if (string.IsNullOrEmpty(copied) || frame == null)
		{
			return null;
		}
		DialogueFrameAction dialogueFrameAction;
		try
		{
			dialogueFrameAction = JsonConvert.DeserializeObject<DialogueFrameAction>(copied, DialogueSlotManager.EditJson);
		}
		catch (JsonException)
		{
			return null;
		}
		if (dialogueFrameAction == null)
		{
			return null;
		}
		dialogueFrameAction.FrameID = frame.ID;
		if (dialogueFrameAction.TransitionID != -1 && dialogueFrameAction.TransitionData != null)
		{
			dialogueFrameAction.TransitionID = 0;
			dialogueFrameAction.TransitionData.FrameID = frame.ID;
		}
		float num = Mathf.Max(0f, at);
		if (frame.timedFrame && frame.frameTime > 0f)
		{
			num = Mathf.Min(num, frame.frameTime);
		}
		dialogueFrameAction.TriggerTime = num;
		frame.FrameActions = DialogueSlotManager.Actions(frame).Concat(new DialogueFrameAction[]
		{
			dialogueFrameAction
		}).ToArray<DialogueFrameAction>();
		return dialogueFrameAction;
	}

	// Token: 0x060013EC RID: 5100 RVA: 0x00076F48 File Offset: 0x00075148
	public DialogueFrameAction MoveAction(DialogueFrame from, int index, DialogueFrame to, float at)
	{
		DialogueFrameAction[] array = DialogueSlotManager.Actions(from);
		if (index < 0 || index >= array.Length || to == null || to == from)
		{
			return null;
		}
		string copied = this.CopyAction(array[index]);
		from.FrameActions = array.Where((DialogueFrameAction a, int n) => n != index).ToArray<DialogueFrameAction>();
		return this.PasteAction(copied, to, at);
	}

	// Token: 0x17000281 RID: 641
	// (get) Token: 0x060013ED RID: 5101 RVA: 0x00076FBC File Offset: 0x000751BC
	public bool CanDeleteFrame
	{
		get
		{
			return this.dialogueOutline != null && this.dialogueOutline.FrameCollection.Length > 1;
		}
	}

	// Token: 0x060013EE RID: 5102 RVA: 0x00076FD8 File Offset: 0x000751D8
	public void DeleteFrame(int frameID)
	{
		if (!this.CanDeleteFrame)
		{
			return;
		}
		this.dialogueOutline.FrameCollection = (from f in this.dialogueOutline.FrameCollection
		where f.ID != frameID
		select f).ToArray<DialogueFrame>();
		foreach (DialogueFrame dialogueFrame in this.dialogueOutline.FrameCollection)
		{
			if (dialogueFrame.NextFrameID == frameID)
			{
				dialogueFrame.NextFrameID = 0;
			}
			foreach (DialogueChoice dialogueChoice in dialogueFrame.Choices ?? new DialogueChoice[0])
			{
				if (dialogueChoice.NextFrameID == frameID)
				{
					dialogueChoice.NextFrameID = 0;
				}
			}
		}
		this.previewLengths.Remove(frameID);
		this.previewChoices.Remove(frameID);
	}

	// Token: 0x060013EF RID: 5103 RVA: 0x000770C4 File Offset: 0x000752C4
	public void MoveFrame(int frameID, int by)
	{
		List<DialogueFrame> list = this.dialogueOutline.FrameCollection.ToList<DialogueFrame>();
		int num = list.FindIndex((DialogueFrame f) => f.ID == frameID);
		int num2 = num + by;
		if (num < 0 || num2 < 0 || num2 >= list.Count)
		{
			return;
		}
		DialogueFrame item = list[num];
		list.RemoveAt(num);
		list.Insert(num2, item);
		this.dialogueOutline.FrameCollection = list.ToArray();
	}

	// Token: 0x060013F0 RID: 5104 RVA: 0x00077142 File Offset: 0x00075342
	public void PreviewFramesChanged()
	{
		this.RecountEdits();
		this.RebuildPreview();
		Action previewChanged = DialogueSlotManager.PreviewChanged;
		if (previewChanged == null)
		{
			return;
		}
		previewChanged();
	}

	// Token: 0x060013F1 RID: 5105 RVA: 0x00077160 File Offset: 0x00075360
	private void RemapFrameID(int from, int to)
	{
		foreach (DialogueFrame dialogueFrame in this.dialogueOutline.FrameCollection)
		{
			if (dialogueFrame.ID == from)
			{
				dialogueFrame.ID = to;
			}
			if (dialogueFrame.NextFrameID == from)
			{
				dialogueFrame.NextFrameID = to;
			}
			foreach (DialogueChoice dialogueChoice in dialogueFrame.Choices ?? new DialogueChoice[0])
			{
				if (dialogueChoice.NextFrameID == from)
				{
					dialogueChoice.NextFrameID = to;
				}
			}
			foreach (DialogueFrameAction dialogueFrameAction in DialogueSlotManager.Actions(dialogueFrame))
			{
				if (dialogueFrameAction.FrameID == from)
				{
					dialogueFrameAction.FrameID = to;
				}
				if (dialogueFrameAction.TransitionData != null && dialogueFrameAction.TransitionData.FrameID == from)
				{
					dialogueFrameAction.TransitionData.FrameID = to;
				}
			}
		}
		float value;
		if (this.previewLengths.TryGetValue(from, out value))
		{
			this.previewLengths.Remove(from);
			this.previewLengths[to] = value;
		}
		int value2;
		if (this.previewChoices.TryGetValue(from, out value2))
		{
			this.previewChoices.Remove(from);
			this.previewChoices[to] = value2;
		}
	}

	// Token: 0x060013F2 RID: 5106 RVA: 0x000772A4 File Offset: 0x000754A4
	public List<string> ImageList(string folder)
	{
		List<string> result;
		if (this.imageLists.TryGetValue(folder, out result))
		{
			return result;
		}
		if (this.imageListsLoading.Add(folder))
		{
			base.StartCoroutine(this.LoadImageList(folder));
		}
		return null;
	}

	// Token: 0x060013F3 RID: 5107 RVA: 0x000772E0 File Offset: 0x000754E0
	public string ImageListError(string folder)
	{
		string result;
		if (!this.imageListErrors.TryGetValue(folder, out result))
		{
			return null;
		}
		return result;
	}

	// Token: 0x060013F4 RID: 5108 RVA: 0x00077300 File Offset: 0x00075500
	public void RefreshImageList(string folder)
	{
		this.imageLists.Remove(folder);
		this.imageListErrors.Remove(folder);
	}

	// Token: 0x060013F5 RID: 5109 RVA: 0x0007731C File Offset: 0x0007551C
	private IEnumerator LoadImageList(string folder)
	{
		using (UnityWebRequest www = UnityWebRequest.Get(Main.WebServiceURL + "/Utilities/GetDialogueImages?folder=" + UnityWebRequest.EscapeURL(folder)))
		{
			yield return www.SendWebRequest();
			this.imageListsLoading.Remove(folder);
			List<string> list = new List<string>();
			if (www.result != UnityWebRequest.Result.Success)
			{
				this.imageListErrors[folder] = "The image list isn't available (" + www.error + "): the web API may need updating. Type the path instead.";
			}
			else
			{
				try
				{
					list = (JsonConvert.DeserializeObject<List<string>>(www.downloadHandler.text) ?? new List<string>());
					if (list.Count == 0)
					{
						this.imageListErrors[folder] = "No images in gamefiles/images/" + folder + " (or this web API can't see the site's files, as a local one can't). Type the path instead.";
					}
					else
					{
						this.imageListErrors.Remove(folder);
					}
				}
				catch (Exception ex)
				{
					this.imageListErrors[folder] = "Couldn't read the image list: " + ex.Message;
				}
			}
			this.imageLists[folder] = list;
			Action previewChanged = DialogueSlotManager.PreviewChanged;
			if (previewChanged != null)
			{
				previewChanged();
			}
		}
		UnityWebRequest www = null;
		yield break;
		yield break;
	}

	// Token: 0x060013F6 RID: 5110 RVA: 0x00077334 File Offset: 0x00075534
	public Texture2D StillTexture(string path)
	{
		path = DialogueSlotManager.ImagePath(path);
		if (string.IsNullOrEmpty(path))
		{
			return null;
		}
		Texture2D result;
		if (this.stills.TryGetValue(path, out result))
		{
			return result;
		}
		if (this.stillsLoading.Add(path))
		{
			base.StartCoroutine(this.LoadStill(path));
		}
		return null;
	}

	// Token: 0x060013F7 RID: 5111 RVA: 0x00077382 File Offset: 0x00075582
	private IEnumerator LoadStill(string path)
	{
		string url = Main.APPLICATION_PATH + "/gamefiles/images/" + path;
		using (UnityWebRequest www = UnityWebRequestTexture.GetTexture(url, true))
		{
			yield return www.SendWebRequest();
			this.stillsLoading.Remove(path);
			if (www.result != UnityWebRequest.Result.Success)
			{
				Debug.LogWarning(string.Concat(new string[]
				{
					"Dialogue still image didn't load: ",
					url,
					" (",
					www.error,
					")"
				}));
				this.stills[path] = null;
				yield break;
			}
			Texture2D content = DownloadHandlerTexture.GetContent(www);
			if (content != null)
			{
				content.wrapMode = TextureWrapMode.Clamp;
			}
			this.stills[path] = content;
		}
		UnityWebRequest www = null;
		yield break;
		yield break;
	}

	// Token: 0x060013F8 RID: 5112 RVA: 0x00077398 File Offset: 0x00075598
	public static string ImagePath(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return path;
		}
		path = path.Trim().Replace('\\', '/');
		int num = path.IndexOf("gamefiles/images/", StringComparison.OrdinalIgnoreCase);
		if (num < 0)
		{
			return path.TrimStart('/');
		}
		return path.Substring(num + "gamefiles/images/".Length);
	}

	// Token: 0x060013F9 RID: 5113 RVA: 0x000773EC File Offset: 0x000755EC
	private void UnloadStills()
	{
		foreach (Texture2D texture2D in this.stills.Values)
		{
			if (texture2D != null)
			{
				UnityEngine.Object.Destroy(texture2D);
			}
		}
		this.stills.Clear();
		this.stillsLoading.Clear();
	}

	// Token: 0x060013FA RID: 5114 RVA: 0x00077464 File Offset: 0x00075664
	public List<DialogueSlotManager.LineCrossing> CheckLineCrossings()
	{
		List<DialogueSlotManager.LineCrossing> list = new List<DialogueSlotManager.LineCrossing>();
		Camera camera = (this.CamSlot != null && this.CamSlot.ActiveCam != null) ? this.CamSlot.ActiveCam.GetComponent<Camera>() : null;
		if (!this.PreviewReady || camera == null || this.PreviewTimeline.Count < 2)
		{
			return list;
		}
		for (int i = 1; i < this.PreviewTimeline.Count; i++)
		{
			DialogueFrame dialogueFrame = this.dialogueOutline.FrameCollection[this.PreviewTimeline[i - 1].Index];
			DialogueFrame dialogueFrame2 = this.dialogueOutline.FrameCollection[this.PreviewTimeline[i].Index];
			if (dialogueFrame.FrameType == DialogueFrameType.DialogOnly && dialogueFrame2.FrameType == DialogueFrameType.DialogOnly && (!this.PreviewTimeline[i].LerpIn || !dialogueFrame2.LerpShot))
			{
				Vector3[] array = this.LineSample(camera, i - 1, this.PreviewTimeline[i - 1].Length);
				Vector3[] array2 = this.LineSample(camera, i, 0f);
				int num = this.SpeakerSlot(dialogueFrame);
				int num2 = this.SpeakerSlot(dialogueFrame2);
				for (int j = 1; j < array.Length; j++)
				{
					for (int k = j + 1; k < array.Length; k++)
					{
						if (DialogueSlotManager.OnScreen(array[j]) && DialogueSlotManager.OnScreen(array[k]) && DialogueSlotManager.OnScreen(array2[j]) && DialogueSlotManager.OnScreen(array2[k]))
						{
							float num3 = array[j].x - array[k].x;
							float f = array2[j].x - array2[k].x;
							if (Mathf.Abs(num3) >= 0.05f && Mathf.Abs(f) >= 0.05f && Mathf.Sign(num3) != Mathf.Sign(f))
							{
								int num4 = (num3 < 0f) ? j : k;
								int num5 = (num4 == j) ? k : j;
								bool flag = j == num || k == num || j == num2 || k == num2;
								bool flag2 = DialogueSlotManager.Central(array[j]) && DialogueSlotManager.Central(array[k]) && DialogueSlotManager.Central(array2[j]) && DialogueSlotManager.Central(array2[k]);
								list.Add(new DialogueSlotManager.LineCrossing
								{
									P = i,
									SlotA = num4,
									SlotB = num5,
									Major = (flag || flag2),
									Text = string.Concat(new string[]
									{
										this.SlotLabel(num4),
										" and ",
										this.SlotLabel(num5),
										" swap sides across this cut: ",
										this.SlotLabel(num4),
										" was on the left of ",
										this.SlotLabel(num5),
										", now on the right (the camera jumped across the line between them)."
									})
								});
							}
						}
					}
				}
			}
		}
		this.previewApplied = -1;
		this.previewWasLive = false;
		return list;
	}

	// Token: 0x060013FB RID: 5115 RVA: 0x000777B4 File Offset: 0x000759B4
	private static bool OnScreen(Vector3 v)
	{
		return !float.IsNaN(v.x) && v.z > 0f && v.x > -0.25f && v.x < 1.25f;
	}

	// Token: 0x060013FC RID: 5116 RVA: 0x000777EC File Offset: 0x000759EC
	private static bool Central(Vector3 v)
	{
		return v.x > 0.15f && v.x < 0.85f;
	}

	// Token: 0x060013FD RID: 5117 RVA: 0x0007780C File Offset: 0x00075A0C
	private Vector3[] LineSample(Camera camera, int p, float local)
	{
		this.RestoreSnapshot(this.StartSnapshot(p), p);
		this.PosePreviewFrame(p, local);
		Vector3[] array = new Vector3[Mathf.Min(this.SlotManager.SlotCount, 5)];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new Vector3(float.NaN, float.NaN, -1f);
			Transform transform = (i > 0) ? DialogueSpots.Character(this.SlotManager.GetSlot(i)) : null;
			if (!(transform == null) && transform.gameObject.activeInHierarchy)
			{
				array[i] = camera.WorldToViewportPoint(DialogueSlotManager.LinePoint(transform));
			}
		}
		return array;
	}

	// Token: 0x060013FE RID: 5118 RVA: 0x000778B2 File Offset: 0x00075AB2
	private static Vector3 LinePoint(Transform character)
	{
		return character.position + Vector3.up * 1.2f * Mathf.Max(0.1f, character.lossyScale.y);
	}

	// Token: 0x060013FF RID: 5119 RVA: 0x000778E8 File Offset: 0x00075AE8
	private int SpeakerSlot(DialogueFrame frame)
	{
		string text = DialogueSlotManager.Scrub(frame.DialogueName);
		if (string.IsNullOrEmpty(text))
		{
			return 0;
		}
		text = NGUIText.StripSymbols(text).Trim();
		for (int i = 1; i <= 4; i++)
		{
			string text2 = this.SlotNameOverride(i);
			if (string.IsNullOrEmpty(text2))
			{
				this.slotNames.TryGetValue(i, out text2);
			}
			if (!string.IsNullOrEmpty(text2) && string.Equals(text2.Trim(), text, StringComparison.OrdinalIgnoreCase))
			{
				return i;
			}
		}
		return 0;
	}

	// Token: 0x06001400 RID: 5120 RVA: 0x0007795C File Offset: 0x00075B5C
	private string SlotLabel(int slot)
	{
		string text = this.SlotNameOverride(slot);
		if (string.IsNullOrEmpty(text))
		{
			this.slotNames.TryGetValue(slot, out text);
		}
		return "slot " + slot.ToString() + (string.IsNullOrEmpty(text) ? "" : (" (" + text + ")"));
	}

	// Token: 0x06001401 RID: 5121 RVA: 0x000779B8 File Offset: 0x00075BB8
	public bool MirrorCameraAcrossLine(int p, int slotA, int slotB)
	{
		if (p < 0 || p >= this.PreviewTimeline.Count)
		{
			return false;
		}
		DialogueFrame frame = this.dialogueOutline.FrameCollection[this.PreviewTimeline[p].Index];
		Transform transform = (this.CamSlot != null) ? this.CamSlot.ActiveCam : null;
		Vector3 a;
		Quaternion rotation;
		if (transform == null || !this.CameraShotPose(frame, out a, out rotation))
		{
			return false;
		}
		this.RestoreSnapshot(this.StartSnapshot(p), p);
		this.PosePreviewFrame(p, 0f);
		Transform transform2 = DialogueSpots.Character(this.SlotManager.GetSlot(slotA));
		Transform transform3 = DialogueSpots.Character(this.SlotManager.GetSlot(slotB));
		this.previewApplied = -1;
		this.previewWasLive = false;
		if (transform2 == null || transform3 == null)
		{
			return false;
		}
		Transform parent = transform.parent;
		Vector3 vector = (parent != null) ? parent.InverseTransformPoint(transform2.position) : transform2.position;
		Vector3 a2 = (parent != null) ? parent.InverseTransformPoint(transform3.position) : transform3.position;
		Vector3 vector2 = (parent != null) ? parent.InverseTransformDirection(Vector3.up) : Vector3.up;
		Vector3 rhs = Vector3.ProjectOnPlane(a2 - vector, vector2);
		if (rhs.sqrMagnitude < 0.0001f)
		{
			return false;
		}
		rhs.Normalize();
		Vector3 normalized = Vector3.Cross(vector2, rhs).normalized;
		Vector3 vector3 = a - vector;
		Vector3 position = vector + vector3 - 2f * Vector3.Dot(vector3, normalized) * normalized;
		Vector3 vector4 = rotation * Vector3.forward;
		Vector3 forward = vector4 - 2f * Vector3.Dot(vector4, normalized) * normalized;
		this.SetCameraShotPose(frame, position, Quaternion.LookRotation(forward, vector2));
		return true;
	}

	// Token: 0x17000282 RID: 642
	// (get) Token: 0x06001402 RID: 5122 RVA: 0x00077BA5 File Offset: 0x00075DA5
	// (set) Token: 0x06001403 RID: 5123 RVA: 0x00077BAC File Offset: 0x00075DAC
	public static bool EditorMode { get; private set; }

	// Token: 0x1400001F RID: 31
	// (add) Token: 0x06001404 RID: 5124 RVA: 0x00077BB4 File Offset: 0x00075DB4
	// (remove) Token: 0x06001405 RID: 5125 RVA: 0x00077BE8 File Offset: 0x00075DE8
	public static event Action PreviewChanged;

	// Token: 0x17000283 RID: 643
	// (get) Token: 0x06001406 RID: 5126 RVA: 0x00077C1B File Offset: 0x00075E1B
	// (set) Token: 0x06001407 RID: 5127 RVA: 0x00077C23 File Offset: 0x00075E23
	public bool PreviewReady { get; private set; }

	// Token: 0x17000284 RID: 644
	// (get) Token: 0x06001408 RID: 5128 RVA: 0x00077C2C File Offset: 0x00075E2C
	// (set) Token: 0x06001409 RID: 5129 RVA: 0x00077C34 File Offset: 0x00075E34
	public bool PreviewRefetching { get; private set; }

	// Token: 0x17000285 RID: 645
	// (get) Token: 0x0600140A RID: 5130 RVA: 0x00077C3D File Offset: 0x00075E3D
	// (set) Token: 0x0600140B RID: 5131 RVA: 0x00077C45 File Offset: 0x00075E45
	public string PreviewStatus { get; private set; }

	// Token: 0x17000286 RID: 646
	// (get) Token: 0x0600140C RID: 5132 RVA: 0x00077C4E File Offset: 0x00075E4E
	public DialogueOutline PreviewOutline
	{
		get
		{
			if (!this.PreviewReady)
			{
				return null;
			}
			return this.dialogueOutline;
		}
	}

	// Token: 0x17000287 RID: 647
	// (get) Token: 0x0600140D RID: 5133 RVA: 0x00077C60 File Offset: 0x00075E60
	public int PreviewDialogueID
	{
		get
		{
			return this.DialogueID;
		}
	}

	// Token: 0x17000288 RID: 648
	// (get) Token: 0x0600140E RID: 5134 RVA: 0x00077C68 File Offset: 0x00075E68
	// (set) Token: 0x0600140F RID: 5135 RVA: 0x00077C70 File Offset: 0x00075E70
	public int PreviewStartFrame { get; private set; }

	// Token: 0x17000289 RID: 649
	// (get) Token: 0x06001410 RID: 5136 RVA: 0x00077C79 File Offset: 0x00075E79
	public float PreviewDuration
	{
		get
		{
			return this.PreviewFramesEnd + this.PreviewEndLength;
		}
	}

	// Token: 0x1700028A RID: 650
	// (get) Token: 0x06001411 RID: 5137 RVA: 0x00077C88 File Offset: 0x00075E88
	public float PreviewFramesEnd
	{
		get
		{
			if (this.PreviewTimeline.Count <= 0)
			{
				return 0f;
			}
			return this.PreviewTimeline[this.PreviewTimeline.Count - 1].End;
		}
	}

	// Token: 0x1700028B RID: 651
	// (get) Token: 0x06001412 RID: 5138 RVA: 0x00077CBC File Offset: 0x00075EBC
	public float PreviewEndHold
	{
		get
		{
			DialogueFrame previewLastFrame = this.PreviewLastFrame;
			if (previewLastFrame == null)
			{
				return 0f;
			}
			return Mathf.Max(0f, previewLastFrame.FadeHoldAfterEndTime);
		}
	}

	// Token: 0x1700028C RID: 652
	// (get) Token: 0x06001413 RID: 5139 RVA: 0x00077CEC File Offset: 0x00075EEC
	public float PreviewEndFade
	{
		get
		{
			DialogueFrame previewLastFrame = this.PreviewLastFrame;
			if (previewLastFrame == null)
			{
				return 0f;
			}
			return Mathf.Max(0f, previewLastFrame.FadeInAfterEndTime);
		}
	}

	// Token: 0x1700028D RID: 653
	// (get) Token: 0x06001414 RID: 5140 RVA: 0x00077D1C File Offset: 0x00075F1C
	public float PreviewEndLength
	{
		get
		{
			float num = this.PreviewEndHold + this.PreviewEndFade;
			if (num <= 0.001f)
			{
				return 0f;
			}
			return num;
		}
	}

	// Token: 0x1700028E RID: 654
	// (get) Token: 0x06001415 RID: 5141 RVA: 0x00077D48 File Offset: 0x00075F48
	private DialogueFrame PreviewLastFrame
	{
		get
		{
			if (this.PreviewTimeline.Count <= 0 || this.dialogueOutline == null)
			{
				return null;
			}
			return this.dialogueOutline.FrameCollection[this.PreviewTimeline[this.PreviewTimeline.Count - 1].Index];
		}
	}

	// Token: 0x06001416 RID: 5142 RVA: 0x00077D96 File Offset: 0x00075F96
	public bool PreviewInEnd(float time)
	{
		return this.PreviewEndLength > 0f && time > this.PreviewFramesEnd + 0.0005f;
	}

	// Token: 0x06001417 RID: 5143 RVA: 0x00077DB8 File Offset: 0x00075FB8
	public float PreviewEndCover(float time)
	{
		float num = time - this.PreviewFramesEnd;
		if (num < this.PreviewEndHold)
		{
			return 1f;
		}
		float previewEndFade = this.PreviewEndFade;
		if (previewEndFade <= 0.001f)
		{
			return 0f;
		}
		return Mathf.Clamp01(1f - (num - this.PreviewEndHold) / previewEndFade);
	}

	// Token: 0x06001418 RID: 5144 RVA: 0x00077E08 File Offset: 0x00076008
	public static void OpenInEditor(int id, int frameIndex = 0)
	{
		if (id <= 0)
		{
			return;
		}
		DialogueSlotManager instance = DialogueSlotManager.Instance;
		if (instance.inprogress)
		{
			instance.currentFrame = null;
			DialogueSlotManager.Close(false);
		}
		if (instance.previewDialogue != id)
		{
			instance.previewChoices.Clear();
			instance.previewLengths.Clear();
			instance.previewDialogue = id;
		}
		DialogueSlotManager.EditorMode = true;
		instance.PreviewStartFrame = Mathf.Max(0, frameIndex);
		instance.PreviewStatus = null;
		DialogueSlotManager.Show(id, null, true, frameIndex);
	}

	// Token: 0x06001419 RID: 5145 RVA: 0x00077E80 File Offset: 0x00076080
	public static bool TryGetShowing(out int id, out int frameIndex)
	{
		id = ((DialogueSlotManager.mInstance != null && DialogueSlotManager.mInstance.inprogress && !DialogueSlotManager.EditorMode) ? DialogueSlotManager.mInstance.DialogueID : -1);
		frameIndex = ((id > 0) ? DialogueSlotManager.mInstance.curFrame : 0);
		return id > 0;
	}

	// Token: 0x0600141A RID: 5146 RVA: 0x00077ED8 File Offset: 0x000760D8
	public static void CloseEditor(bool teardown = false)
	{
		if (!DialogueSlotManager.EditorMode)
		{
			return;
		}
		if (teardown)
		{
			DialogueSlotManager.EditorMode = false;
			return;
		}
		DialogueSlotManager.EditorMode = false;
		if (DialogueSlotManager.mInstance == null)
		{
			return;
		}
		DialogueSlotManager.mInstance.previewReloadOutline = null;
		DialogueSlotManager.mInstance.carriedEdits = null;
		if (DialogueSlotManager.mInstance.previewRefetch != null)
		{
			DialogueSlotManager.mInstance.StopCoroutine(DialogueSlotManager.mInstance.previewRefetch);
			DialogueSlotManager.mInstance.previewRefetch = null;
			DialogueSlotManager.mInstance.PreviewRefetching = false;
		}
		if (DialogueSlotManager.mInstance.inprogress)
		{
			DialogueSlotManager.mInstance.currentFrame = null;
			DialogueSlotManager.Close(false);
		}
	}

	// Token: 0x0600141B RID: 5147 RVA: 0x00077F74 File Offset: 0x00076174
	private IEnumerator PreviewLoop(int first)
	{
		this.PreviewStartFrame = first;
		DialogueOverlay.SetChoices(null, null, null);
		this.previewInitial = this.CaptureSnapshot();
		this.RebuildPreview();
		this.ResetEdits();
		this.LoadPreviewShots();
		this.PreviewReady = true;
		Action previewChanged = DialogueSlotManager.PreviewChanged;
		if (previewChanged != null)
		{
			previewChanged();
		}
		for (;;)
		{
			yield return null;
		}
		yield break;
	}

	// Token: 0x0600141C RID: 5148 RVA: 0x00077F8C File Offset: 0x0007618C
	private void ResetPreview()
	{
		this.SetSceneCamera(false);
		this.SetPreviewSpeed(1f);
		this.PreviewReady = false;
		this.PreviewTimeline.Clear();
		this.previewEnds.Clear();
		this.previewInitial = null;
		this.previewApplied = -1;
		this.previewCutscene = null;
		this.previewText = null;
		this.editOriginal = null;
		this.undoStack.Clear();
		this.redoStack.Clear();
		this.editedFrames.Clear();
		this.settingsEdited = false;
		this.needsReload = false;
	}

	// Token: 0x0600141D RID: 5149 RVA: 0x0007801C File Offset: 0x0007621C
	public int PreviewChoice(DialogueFrame frame)
	{
		int result;
		if (!this.previewChoices.TryGetValue(frame.ID, out result))
		{
			return 0;
		}
		return result;
	}

	// Token: 0x0600141E RID: 5150 RVA: 0x00078041 File Offset: 0x00076241
	public void SetPreviewChoice(DialogueFrame frame, int choice)
	{
		this.previewChoices[frame.ID] = choice;
		this.RebuildPreview();
		Action previewChanged = DialogueSlotManager.PreviewChanged;
		if (previewChanged == null)
		{
			return;
		}
		previewChanged();
	}

	// Token: 0x0600141F RID: 5151 RVA: 0x0007806C File Offset: 0x0007626C
	public void SetPreviewLength(DialogueFrame frame, float length)
	{
		if (length < 0f)
		{
			this.previewLengths.Remove(frame.ID);
		}
		else
		{
			this.previewLengths[frame.ID] = Mathf.Max(0.05f, length);
		}
		this.RebuildPreview();
		Action previewChanged = DialogueSlotManager.PreviewChanged;
		if (previewChanged == null)
		{
			return;
		}
		previewChanged();
	}

	// Token: 0x06001420 RID: 5152 RVA: 0x000780C6 File Offset: 0x000762C6
	public void SetPreviewStart(int frameIndex)
	{
		this.PreviewStartFrame = Mathf.Max(0, frameIndex);
		this.RebuildPreview();
		Action previewChanged = DialogueSlotManager.PreviewChanged;
		if (previewChanged == null)
		{
			return;
		}
		previewChanged();
	}

	// Token: 0x06001421 RID: 5153 RVA: 0x000780EC File Offset: 0x000762EC
	public int PreviewIndexAt(float time)
	{
		for (int i = this.PreviewTimeline.Count - 1; i > 0; i--)
		{
			if (time >= this.PreviewTimeline[i].Start)
			{
				return i;
			}
		}
		return 0;
	}

	// Token: 0x06001422 RID: 5154 RVA: 0x00078128 File Offset: 0x00076328
	private void RebuildPreview()
	{
		this.PreviewTimeline.Clear();
		this.previewEnds.Clear();
		this.previewApplied = -1;
		DialogueFrame[] array = (this.dialogueOutline != null) ? this.dialogueOutline.FrameCollection : null;
		if (array == null || array.Length == 0)
		{
			return;
		}
		this.PreviewStartFrame = Mathf.Clamp(this.PreviewStartFrame, 0, array.Length - 1);
		HashSet<int> hashSet = new HashSet<int>();
		DialogueSlotManager.PreviewFrame previewFrame = null;
		float num = 0f;
		int num2 = this.PreviewStartFrame;
		while (num2 < array.Length && hashSet.Add(num2))
		{
			DialogueFrame dialogueFrame = array[num2];
			DialogueFrame dialogueFrame2 = (previewFrame != null) ? array[previewFrame.Index] : null;
			DialogueSlotManager.PreviewFrame previewFrame2 = new DialogueSlotManager.PreviewFrame
			{
				Index = num2,
				Start = num
			};
			if (dialogueFrame.FrameType == DialogueFrameType.DialogOnly)
			{
				if (dialogueFrame.dialogueFadeType == DialogueFadeType.FadeIn || dialogueFrame.dialogueFadeType == DialogueFadeType.Both)
				{
					previewFrame2.FadeIn = Mathf.Max(0f, dialogueFrame.fadeDuration);
				}
				else if (dialogueFrame.dialogueFadeType == DialogueFadeType.Hold && Mathf.Abs(DialogueSlotManager.OverlayBefore(dialogueFrame2) - DialogueOverlay.OverlayColor(dialogueFrame.fadeInColor).a) > 0.001f)
				{
					previewFrame2.FadeIn = Mathf.Max(0f, dialogueFrame.fadeDuration);
				}
				if (dialogueFrame.dialogueFadeType == DialogueFadeType.FadeOut || dialogueFrame.dialogueFadeType == DialogueFadeType.Both)
				{
					previewFrame2.FadeOut = Mathf.Max(0f, dialogueFrame.fadeDuration);
				}
				previewFrame2.LerpIn = (dialogueFrame2 != null && dialogueFrame2.FrameType == DialogueFrameType.DialogOnly && dialogueFrame.LerpTime > 0f && (dialogueFrame.LerpShot || dialogueFrame.LerpPositions));
			}
			if (dialogueFrame2 != null && dialogueFrame2.FrameType == DialogueFrameType.Mixed && !dialogueFrame2.StopMixedCutscenes && dialogueFrame.FrameType == DialogueFrameType.Mixed && dialogueFrame.CutsceneName == dialogueFrame2.CutsceneName)
			{
				previewFrame2.CutsceneOffset = previewFrame.CutsceneOffset + previewFrame.Length;
			}
			previewFrame2.Body = this.PreviewBody(dialogueFrame, previewFrame2);
			this.PreviewTimeline.Add(previewFrame2);
			num += previewFrame2.Length;
			previewFrame = previewFrame2;
			num2 = this.ResolveNext(num2, this.PreviewNextTarget(array[num2]));
		}
	}

	// Token: 0x06001423 RID: 5155 RVA: 0x00078351 File Offset: 0x00076551
	private int PreviewNextTarget(DialogueFrame frame)
	{
		if (frame.HasChoices)
		{
			return frame.Choices[Mathf.Clamp(this.PreviewChoice(frame), 0, frame.Choices.Length - 1)].NextFrameID;
		}
		return frame.NextFrameID;
	}

	// Token: 0x06001424 RID: 5156 RVA: 0x00078388 File Offset: 0x00076588
	private float PreviewBody(DialogueFrame frame, DialogueSlotManager.PreviewFrame pf)
	{
		float num = -1f;
		CutsceneCinema cutsceneCinema;
		if (frame.IsCinematic && !string.IsNullOrEmpty(frame.CutsceneName) && this.cinematicMap.TryGetValue(frame.CutsceneName, out cutsceneCinema))
		{
			num = Mathf.Max(0f, cutsceneCinema.Duration - pf.CutsceneOffset);
		}
		if (frame.FrameType == DialogueFrameType.CinematicOnly)
		{
			float num2 = (num >= 0f) ? num : 2f;
			if (frame.timedFrame && frame.frameTime > 0f)
			{
				num2 = Mathf.Min(num2, frame.frameTime);
			}
			return Mathf.Max(0.05f, num2);
		}
		if (frame.timedFrame && !frame.HasChoices)
		{
			return Mathf.Max(0.05f, frame.frameTime);
		}
		pf.PreviewLength = true;
		float result;
		if (this.previewLengths.TryGetValue(frame.ID, out result))
		{
			return result;
		}
		if (frame.FrameType == DialogueFrameType.Mixed && num > 0f)
		{
			return num;
		}
		float num3 = 2f;
		if (frame.IsDialog && frame.TextTyper)
		{
			num3 = Mathf.Max(num3, DialogueSlotManager.TypingTime(frame) + 1f);
		}
		if (frame.FrameType == DialogueFrameType.DialogOnly)
		{
			if (pf.LerpIn)
			{
				num3 = Mathf.Max(num3, frame.LerpTime + 0.5f);
			}
			foreach (DialogueFrameAction action in DialogueSlotManager.Actions(frame))
			{
				if (DialogueSlotManager.HasMove(action))
				{
					num3 = Mathf.Max(num3, DialogueSlotManager.MoveStart(pf, frame, action) + DialogueSlotManager.MoveLength(pf, frame, action) + 0.5f);
				}
			}
		}
		return num3;
	}

	// Token: 0x06001425 RID: 5157 RVA: 0x00078513 File Offset: 0x00076713
	public static DialogueFrameAction[] Actions(DialogueFrame frame)
	{
		return frame.FrameActions ?? new DialogueFrameAction[0];
	}

	// Token: 0x06001426 RID: 5158 RVA: 0x00078525 File Offset: 0x00076725
	public static bool HasMove(DialogueFrameAction action)
	{
		return action.TransitionID != -1 && action.TransitionData != null;
	}

	// Token: 0x06001427 RID: 5159 RVA: 0x0007853C File Offset: 0x0007673C
	public static float ActionTime(DialogueFrame frame, DialogueFrameAction action)
	{
		float num = Mathf.Max(0f, action.TriggerTime);
		if (!frame.timedFrame || frame.frameTime <= 0f)
		{
			return num;
		}
		return Mathf.Min(num, frame.frameTime);
	}

	// Token: 0x06001428 RID: 5160 RVA: 0x00078580 File Offset: 0x00076780
	public static float MoveDelay(DialogueSlotManager.PreviewFrame pf, DialogueFrame frame, DialogueFrameAction action)
	{
		if (DialogueSlotManager.Keyed(frame))
		{
			return 0f;
		}
		float b = (pf.LerpIn && ((action.SlotID == 0) ? frame.LerpShot : frame.LerpPositions)) ? (frame.LerpTime - DialogueSlotManager.ActionTime(frame, action)) : 0f;
		return action.TransitionData.Delay + Mathf.Max(0f, b);
	}

	// Token: 0x06001429 RID: 5161 RVA: 0x000785EC File Offset: 0x000767EC
	private void PreviewShake(DialogueSlotManager.PreviewFrame pf, DialogueFrame frame, float local)
	{
		if (frame.FrameType != DialogueFrameType.DialogOnly || this.CamSlot.ActiveCam == null)
		{
			return;
		}
		Vector3 vector = DialogueCameraSlot.ShakeOffset(frame.CameraShakeIntensity, frame.CameraShakeDuration, local - pf.FadeIn);
		Transform activeCam = this.CamSlot.ActiveCam;
		activeCam.position += activeCam.right * vector.x + activeCam.up * vector.y;
	}

	// Token: 0x0600142A RID: 5162 RVA: 0x00078674 File Offset: 0x00076874
	public static float MoveStart(DialogueSlotManager.PreviewFrame pf, DialogueFrame frame, DialogueFrameAction action)
	{
		if (DialogueSlotManager.Keyed(frame))
		{
			return DialogueSlotManager.KeySegmentStart(pf, frame, action);
		}
		float b = float.MinValue;
		IEnumerable<DialogueFrameAction> source = DialogueSlotManager.Actions(frame);
		Func<DialogueFrameAction, bool> <>9__0;
		Func<DialogueFrameAction, bool> predicate;
		if ((predicate = <>9__0) == null)
		{
			predicate = (<>9__0 = ((DialogueFrameAction x) => x.SlotID == action.SlotID && DialogueSlotManager.HasMove(x)));
		}
		IEnumerable<DialogueFrameAction> source2 = source.Where(predicate);
		Func<DialogueFrameAction, float> <>9__1;
		Func<DialogueFrameAction, float> keySelector;
		if ((keySelector = <>9__1) == null)
		{
			keySelector = (<>9__1 = ((DialogueFrameAction x) => DialogueSlotManager.ActionTime(frame, x)));
		}
		foreach (DialogueFrameAction dialogueFrameAction in source2.OrderBy(keySelector))
		{
			float num = Mathf.Max(DialogueSlotManager.ActionTime(frame, dialogueFrameAction) + DialogueSlotManager.MoveDelay(pf, frame, dialogueFrameAction), b);
			if (dialogueFrameAction == action)
			{
				return num;
			}
			b = num + Mathf.Max(0f, dialogueFrameAction.TransitionData.TransitionTime);
		}
		return DialogueSlotManager.ActionTime(frame, action) + DialogueSlotManager.MoveDelay(pf, frame, action);
	}

	// Token: 0x0600142B RID: 5163 RVA: 0x000787BC File Offset: 0x000769BC
	public static float MoveLength(DialogueSlotManager.PreviewFrame pf, DialogueFrame frame, DialogueFrameAction action)
	{
		if (!DialogueSlotManager.Keyed(frame))
		{
			return Mathf.Max(0f, action.TransitionData.TransitionTime);
		}
		return Mathf.Max(0f, DialogueSlotManager.ActionTime(frame, action) - DialogueSlotManager.KeySegmentStart(pf, frame, action));
	}

	// Token: 0x0600142C RID: 5164 RVA: 0x000787F8 File Offset: 0x000769F8
	private static float KeySegmentStart(DialogueSlotManager.PreviewFrame pf, DialogueFrame frame, DialogueFrameAction action)
	{
		float a = (pf != null && pf.LerpIn && ((action.SlotID == 0) ? frame.LerpShot : frame.LerpPositions)) ? frame.LerpTime : 0f;
		float num = DialogueSlotManager.ActionTime(frame, action);
		DialogueFrameAction[] array = DialogueSlotManager.Actions(frame);
		int num2 = Array.IndexOf<DialogueFrameAction>(array, action);
		for (int i = 0; i < array.Length; i++)
		{
			DialogueFrameAction dialogueFrameAction = array[i];
			if (dialogueFrameAction != action && dialogueFrameAction.SlotID == action.SlotID && DialogueSlotManager.HasMove(dialogueFrameAction))
			{
				float num3 = DialogueSlotManager.ActionTime(frame, dialogueFrameAction);
				if (num3 < num || (num3 == num && i < num2))
				{
					a = Mathf.Max(a, num3);
				}
			}
		}
		return Mathf.Min(a, num);
	}

	// Token: 0x0600142D RID: 5165 RVA: 0x000788B0 File Offset: 0x00076AB0
	public static DialogueFrameTransition KeyTween(DialogueSlotManager.PreviewFrame pf, DialogueFrame frame, DialogueFrameAction action)
	{
		DialogueFrameTransition transitionData = action.TransitionData;
		return new DialogueFrameTransition
		{
			FrameID = transitionData.FrameID,
			TransitionTime = DialogueSlotManager.MoveLength(pf, frame, action),
			Delay = 0f,
			Easing = transitionData.Easing,
			FOV = transitionData.FOV,
			Space = transitionData.Space,
			Grounded = transitionData.Grounded,
			Position = transitionData.Position,
			Rotation = transitionData.Rotation
		};
	}

	// Token: 0x0600142E RID: 5166 RVA: 0x00078936 File Offset: 0x00076B36
	public static bool Keyed(DialogueFrame frame)
	{
		return frame.timedFrame && frame.frameTime > 0f;
	}

	// Token: 0x0600142F RID: 5167 RVA: 0x0007894F File Offset: 0x00076B4F
	public static float KeyTime(DialogueSlotManager.PreviewFrame pf, DialogueFrame frame, DialogueFrameAction action)
	{
		return DialogueSlotManager.ActionTime(frame, action);
	}

	// Token: 0x06001430 RID: 5168 RVA: 0x00078958 File Offset: 0x00076B58
	public static bool LookWithMove(DialogueFrame frame, DialogueFrameAction action)
	{
		if (action.SlotID <= 0 || !DialogueSlotManager.Keyed(frame) || !DialogueSlotManager.HasMove(action))
		{
			return false;
		}
		DialogueActionExtras dialogueActionExtras = DialogueActionExtras.Get(action);
		return dialogueActionExtras != null && dialogueActionExtras.LookAt != null && dialogueActionExtras.LookAt.WithMove;
	}

	// Token: 0x06001431 RID: 5169 RVA: 0x0007899F File Offset: 0x00076B9F
	public static float LookTime(DialogueSlotManager.PreviewFrame pf, DialogueFrame frame, DialogueFrameAction action)
	{
		if (!DialogueSlotManager.LookWithMove(frame, action))
		{
			return DialogueSlotManager.KeyTime(pf, frame, action);
		}
		return DialogueSlotManager.MoveStart(pf, frame, action);
	}

	// Token: 0x06001432 RID: 5170 RVA: 0x000789BB File Offset: 0x00076BBB
	public static int TyperSpeed(DialogueFrame frame)
	{
		if (frame.TyperSpeed <= 0)
		{
			return 40;
		}
		return frame.TyperSpeed;
	}

	// Token: 0x06001433 RID: 5171 RVA: 0x000789D0 File Offset: 0x00076BD0
	public static float TypingTime(DialogueFrame frame)
	{
		if (!frame.IsDialog || !frame.TextTyper || string.IsNullOrEmpty(frame.DialogueText))
		{
			return 0f;
		}
		return (float)NGUIText.StripSymbols(DialogueSlotManager.Scrub(frame.DialogueText)).Length / (float)DialogueSlotManager.TyperSpeed(frame);
	}

	// Token: 0x06001434 RID: 5172 RVA: 0x00078A1E File Offset: 0x00076C1E
	private static string Scrub(string text)
	{
		return DialogueSlotManager.ScrubDialogue(text);
	}

	// Token: 0x14000020 RID: 32
	// (add) Token: 0x06001435 RID: 5173 RVA: 0x00078A28 File Offset: 0x00076C28
	// (remove) Token: 0x06001436 RID: 5174 RVA: 0x00078A5C File Offset: 0x00076C5C
	public static event Action<DialogueFrame, int> PreviewChoicePicked;

	// Token: 0x06001437 RID: 5175 RVA: 0x00078A90 File Offset: 0x00076C90
	public void PreviewAt(float time, bool live, float speed = 1f)
	{
		if (!this.PreviewReady || this.PreviewTimeline.Count == 0)
		{
			return;
		}
		bool flag = this.PreviewInEnd(time);
		if (flag)
		{
			time = this.PreviewFramesEnd;
		}
		else if (this.sceneCameraOn)
		{
			this.SetSceneCamera(false);
			this.previewApplied = -1;
		}
		int num = this.PreviewIndexAt(time);
		DialogueSlotManager.PreviewFrame previewFrame = this.PreviewTimeline[num];
		DialogueFrame dialogueFrame = this.dialogueOutline.FrameCollection[previewFrame.Index];
		float num2 = Mathf.Clamp(time - previewFrame.Start, 0f, previewFrame.Length);
		bool flag2 = num != this.previewApplied;
		bool flag3 = live && this.previewWasLive && (flag2 ? (num == this.previewApplied + 1) : (num2 >= this.previewLocal));
		if (flag2)
		{
			this.EnterPreviewFrame(dialogueFrame);
		}
		this.RestoreSnapshot(this.StartSnapshot(num), num);
		this.PosePreviewFrame(num, num2);
		this.PreviewShake(previewFrame, dialogueFrame, num2);
		CutsceneCinema cutsceneCinema;
		if (dialogueFrame.IsCinematic && this.cinematicMap.TryGetValue(dialogueFrame.CutsceneName, out cutsceneCinema))
		{
			cutsceneCinema.PreviewAt(previewFrame.CutsceneOffset + num2);
		}
		this.PreviewFade(previewFrame, dialogueFrame, num2);
		if (dialogueFrame.IsDialog && dialogueFrame.TextTyper)
		{
			DialogueOverlay.SetPreviewText(this.previewText, Mathf.FloorToInt(num2 * (float)DialogueSlotManager.TyperSpeed(dialogueFrame)));
		}
		if (dialogueFrame.FrameType == DialogueFrameType.DialogOnly)
		{
			if (flag3 && flag2)
			{
				this.SlotManager.ResetSlotsToIdle();
				this.RunPreviewActions(previewFrame, dialogueFrame, -1f, num2);
			}
			else if (flag3)
			{
				this.RunPreviewActions(previewFrame, dialogueFrame, this.previewLocal, num2);
			}
			else
			{
				this.SamplePreviewAnimations(previewFrame, dialogueFrame, num2);
			}
		}
		this.SetPreviewSpeed(live ? speed : 0f);
		if (dialogueFrame.FrameType == DialogueFrameType.DialogOnly)
		{
			this.PreviewGaits();
		}
		this.PreviewExtras(num, num2, live);
		this.previewApplied = num;
		this.previewLocal = num2;
		this.previewWasLive = live;
		this.currentFrame = dialogueFrame;
		this.curFrame = previewFrame.Index;
		if (flag)
		{
			this.SetSceneCamera(true);
		}
	}

	// Token: 0x06001438 RID: 5176 RVA: 0x00078C84 File Offset: 0x00076E84
	private void SetSceneCamera(bool on)
	{
		if (on)
		{
			if (this.CamSlot.ActiveCam != null)
			{
				this.CamSlot.ActiveCam.gameObject.SetActive(false);
			}
			this.dialogueCams.ForEach(delegate(Camera c)
			{
				if (c != null)
				{
					c.enabled = true;
				}
			});
			if (DialogueOverlay.mInstance != null)
			{
				DialogueOverlay.mInstance.gameObject.SetActive(false);
			}
			for (int i = 1; i <= 4; i++)
			{
				Transform transform = this.PreviewSlot(i);
				if (transform != null && transform.childCount > 0)
				{
					transform.GetChild(0).gameObject.SetActive(false);
				}
			}
			this.sceneCameraOn = true;
			return;
		}
		if (!this.sceneCameraOn)
		{
			return;
		}
		this.sceneCameraOn = false;
		this.dialogueCams.ForEach(delegate(Camera c)
		{
			if (c != null)
			{
				c.enabled = false;
			}
		});
		if (DialogueOverlay.mInstance != null)
		{
			DialogueOverlay.mInstance.gameObject.SetActive(true);
		}
	}

	// Token: 0x06001439 RID: 5177 RVA: 0x00078DA0 File Offset: 0x00076FA0
	private void EnterPreviewFrame(DialogueFrame frame)
	{
		string text = frame.IsCinematic ? frame.CutsceneName : null;
		if (this.previewCutscene != text)
		{
			CutsceneCinema cutsceneCinema;
			List<GameObject> list;
			if (this.previewCutscene != null && this.cinematicMap.TryGetValue(this.previewCutscene, out cutsceneCinema))
			{
				cutsceneCinema.StopCutscene();
				if (this.cinematicCharMap.TryGetValue(this.previewCutscene, out list))
				{
					list.ForEach(delegate(GameObject a)
					{
						a.SetActive(false);
					});
				}
			}
			if (text != null && this.cinematicCharMap.TryGetValue(text, out list))
			{
				list.ForEach(delegate(GameObject a)
				{
					a.SetActive(true);
				});
			}
			this.previewCutscene = text;
		}
		DialogueOverlay.Show((int)frame.FrameType);
		this.CamSlot.ActiveCam.gameObject.SetActive(frame.FrameType == DialogueFrameType.DialogOnly);
		this.ApplyCameraLayers(frame);
		this.previewText = null;
		if (frame.IsDialog)
		{
			this.previewText = DialogueSlotManager.Scrub(frame.DialogueText);
			DialogueOverlay.SetText(DialogueSlotManager.Scrub(frame.DialogueName), this.previewText, (int)frame.FrameType, frame.alignment, DialogueSlotManager.Scrub(frame.DialogueTitle));
			bool hideAll = string.IsNullOrEmpty(frame.DialogueName) && string.IsNullOrEmpty(frame.DialogueText) && string.IsNullOrEmpty(frame.DialogueTitle);
			DialogueOverlay.SetLayout(frame.HideBubble, hideAll, frame.BubblePosition, frame.TextAlignment);
			DialogueOverlay.SetStyle(frame.BubbleStyle, frame.HideBubble);
			DialogueOverlay.SetTyper(false, 0);
		}
		if (frame.HasChoices)
		{
			DialogueOverlay.SetChoices((from c in frame.Choices
			select DialogueSlotManager.Scrub(c.Text)).ToArray<string>(), new bool[frame.Choices.Length], delegate(int pick)
			{
				this.SetPreviewChoice(frame, pick);
				if (DialogueSlotManager.PreviewChoicePicked != null)
				{
					DialogueSlotManager.PreviewChoicePicked(frame, pick);
				}
			});
			return;
		}
		DialogueOverlay.SetChoices(null, null, null);
	}

	// Token: 0x0600143A RID: 5178 RVA: 0x00079028 File Offset: 0x00077228
	private static float OverlayBefore(DialogueFrame frame)
	{
		if (frame == null || frame.FrameType != DialogueFrameType.DialogOnly)
		{
			return 0f;
		}
		DialogueFadeType dialogueFadeType = frame.dialogueFadeType;
		if (dialogueFadeType - DialogueFadeType.FadeOut <= 1)
		{
			return 1f;
		}
		if (dialogueFadeType != DialogueFadeType.Hold)
		{
			return 0f;
		}
		return DialogueOverlay.OverlayColor(frame.fadeInColor).a;
	}

	// Token: 0x0600143B RID: 5179 RVA: 0x00079078 File Offset: 0x00077278
	private void PreviewFade(DialogueSlotManager.PreviewFrame pf, DialogueFrame frame, float local)
	{
		UIPanel uipanel = (DialogueOverlay.mInstance != null) ? DialogueOverlay.mInstance.DialogueFadePanel : null;
		if (uipanel == null)
		{
			return;
		}
		DialogueOverlay.SetFadeTextInFront(frame.FadeTextInFront && frame.FrameType == DialogueFrameType.DialogOnly);
		float num = 0f;
		Color color = frame.fadeInColor;
		if (frame.dialogueFadeType == DialogueFadeType.Hold && frame.FrameType == DialogueFrameType.DialogOnly)
		{
			color = DialogueOverlay.OverlayColor(frame.fadeInColor);
			int num2 = this.PreviewTimeline.IndexOf(pf);
			float a = (num2 > 0) ? DialogueSlotManager.OverlayBefore(this.dialogueOutline.FrameCollection[this.PreviewTimeline[num2 - 1].Index]) : 0f;
			num = ((pf.FadeIn > 0f && local < pf.FadeIn) ? Mathf.Lerp(a, color.a, local / pf.FadeIn) : color.a);
			uipanel.GetComponentInChildren<UISprite>().SetColorNoAlpha(color);
			uipanel.alpha = Mathf.Clamp01(num);
			return;
		}
		if (pf.FadeIn > 0f && local < pf.FadeIn)
		{
			num = 1f - local / pf.FadeIn;
		}
		else if (pf.FadeOut > 0f && local > pf.FadeIn + pf.Body)
		{
			num = (local - pf.FadeIn - pf.Body) / pf.FadeOut;
			color = frame.fadeOutColor;
		}
		if (num > 0f)
		{
			uipanel.GetComponentInChildren<UISprite>().SetColorNoAlpha(color);
		}
		uipanel.alpha = Mathf.Clamp01(num);
	}

	// Token: 0x0600143C RID: 5180 RVA: 0x00079200 File Offset: 0x00077400
	private void RunPreviewActions(DialogueSlotManager.PreviewFrame pf, DialogueFrame frame, float from, float to)
	{
		foreach (DialogueFrameAction dialogueFrameAction in DialogueSlotManager.Actions(frame))
		{
			float num = DialogueSlotManager.KeyTime(pf, frame, dialogueFrameAction);
			if (num > from && num <= to && dialogueFrameAction.SlotID >= 0 && dialogueFrameAction.SlotID < this.SlotManager.SlotCount)
			{
				if (dialogueFrameAction.SlotID > 0)
				{
					this.SlotManager.PlayAnimation(this.dialogueOutline.ID, frame.ID, dialogueFrameAction.AnimationState, dialogueFrameAction.SlotID, dialogueFrameAction.AnimationBlendTime);
					this.SetPreviewFace(dialogueFrameAction);
				}
				this.SlotManager.SetWeapon(dialogueFrameAction.SlotID, dialogueFrameAction.UsesWeaponOverride);
				DialogueSlotManager.PlayActionAudio(frame, dialogueFrameAction);
			}
		}
	}

	// Token: 0x0600143D RID: 5181 RVA: 0x000792B8 File Offset: 0x000774B8
	private void SamplePreviewAnimations(DialogueSlotManager.PreviewFrame pf, DialogueFrame frame, float local)
	{
		int slotid;
		Func<DialogueFrameAction, bool> <>9__0;
		Func<DialogueFrameAction, float> <>9__1;
		int slotid2;
		for (slotid = 1; slotid < this.SlotManager.SlotCount; slotid = slotid2 + 1)
		{
			DialogueSlot dialogueSlot = this.SlotManager.GetDialogueSlot(slotid);
			if (!(dialogueSlot == null))
			{
				List<DialogueSlot.PreviewAnimation> list = new List<DialogueSlot.PreviewAnimation>();
				DialogueFrameAction dialogueFrameAction = null;
				IEnumerable<DialogueFrameAction> source = DialogueSlotManager.Actions(frame);
				Func<DialogueFrameAction, bool> predicate;
				if ((predicate = <>9__0) == null)
				{
					predicate = (<>9__0 = ((DialogueFrameAction a) => a.SlotID == slotid));
				}
				IEnumerable<DialogueFrameAction> source2 = source.Where(predicate);
				Func<DialogueFrameAction, float> keySelector;
				if ((keySelector = <>9__1) == null)
				{
					keySelector = (<>9__1 = ((DialogueFrameAction a) => DialogueSlotManager.KeyTime(pf, frame, a)));
				}
				foreach (DialogueFrameAction dialogueFrameAction2 in source2.OrderBy(keySelector))
				{
					float num = DialogueSlotManager.KeyTime(pf, frame, dialogueFrameAction2);
					if (!string.IsNullOrEmpty(dialogueFrameAction2.AnimationState))
					{
						list.Add(new DialogueSlot.PreviewAnimation
						{
							Time = num,
							State = dialogueFrameAction2.AnimationState,
							BlendTime = dialogueFrameAction2.AnimationBlendTime
						});
					}
					if (num <= local)
					{
						dialogueFrameAction = dialogueFrameAction2;
					}
				}
				dialogueSlot.PreviewSample(list, local, this.dialogueOutline.ID, frame.ID, slotid);
				if (dialogueFrameAction != null)
				{
					this.SetPreviewFace(dialogueFrameAction);
					this.SlotManager.SetWeapon(slotid, dialogueFrameAction.UsesWeaponOverride);
				}
			}
			slotid2 = slotid;
		}
	}

	// Token: 0x0600143E RID: 5182 RVA: 0x00079474 File Offset: 0x00077674
	private void PreviewGaits()
	{
		int num = 1;
		while (num < this.SlotManager.SlotCount && num < this.previewGaits.Length)
		{
			DialogueSlot dialogueSlot = this.SlotManager.GetDialogueSlot(num);
			if (dialogueSlot != null)
			{
				dialogueSlot.PreviewGait(this.previewGaits[num]);
			}
			num++;
		}
	}

	// Token: 0x0600143F RID: 5183 RVA: 0x000794CC File Offset: 0x000776CC
	private void SetPreviewFace(DialogueFrameAction action)
	{
		if (action.Mouth != null && action.Eyes != null && action.Mouth.Length >= 2 && action.Eyes.Length >= 2)
		{
			this.SlotManager.SetFace(action.Mouth, action.Eyes, action.SlotID, true);
		}
	}

	// Token: 0x06001440 RID: 5184 RVA: 0x00079520 File Offset: 0x00077720
	private void SetPreviewSpeed(float speed)
	{
		if (this.SlotManager == null)
		{
			return;
		}
		for (int i = 1; i < this.SlotManager.SlotCount; i++)
		{
			DialogueSlot dialogueSlot = this.SlotManager.GetDialogueSlot(i);
			if (dialogueSlot != null)
			{
				dialogueSlot.SetPreviewSpeed(speed);
			}
		}
	}

	// Token: 0x06001441 RID: 5185 RVA: 0x00079570 File Offset: 0x00077770
	private static DialogueSlotManager.PreviewPose LocalPose(Transform t)
	{
		if (t == null)
		{
			return default(DialogueSlotManager.PreviewPose);
		}
		return new DialogueSlotManager.PreviewPose
		{
			Exists = true,
			Active = t.gameObject.activeSelf,
			Position = t.localPosition,
			Rotation = t.localRotation,
			Scale = t.localScale
		};
	}

	// Token: 0x06001442 RID: 5186 RVA: 0x000795DC File Offset: 0x000777DC
	private static void SetLocalPose(Transform t, DialogueSlotManager.PreviewPose pose, bool setActive)
	{
		if (t == null || !pose.Exists)
		{
			return;
		}
		t.localPosition = pose.Position;
		t.localRotation = pose.Rotation;
		t.localScale = pose.Scale;
		if (setActive && t.gameObject.activeSelf != pose.Active)
		{
			t.gameObject.SetActive(pose.Active);
		}
	}

	// Token: 0x06001443 RID: 5187 RVA: 0x00079648 File Offset: 0x00077848
	private DialogueSlotManager.PreviewSnapshot CaptureSnapshot()
	{
		Camera component = this.CamSlot.ActiveCam.GetComponent<Camera>();
		DialogueSlotManager.PreviewSnapshot previewSnapshot = new DialogueSlotManager.PreviewSnapshot
		{
			Stage = DialogueSlotManager.LocalPose(this.SlotManager.transform),
			Camera = DialogueSlotManager.LocalPose(this.CamSlot.ActiveCam),
			Fov = ((component != null) ? component.fieldOfView : 60f),
			Slots = new DialogueSlotManager.PreviewPose[this.SlotManager.SlotCount],
			Characters = new DialogueSlotManager.PreviewPose[this.SlotManager.SlotCount]
		};
		for (int i = 1; i < previewSnapshot.Slots.Length; i++)
		{
			Transform slot = this.SlotManager.GetSlot(i);
			previewSnapshot.Slots[i] = DialogueSlotManager.LocalPose(slot);
			previewSnapshot.Characters[i] = ((slot != null && slot.childCount > 0) ? DialogueSlotManager.LocalPose(slot.GetChild(0)) : default(DialogueSlotManager.PreviewPose));
		}
		return previewSnapshot;
	}

	// Token: 0x06001444 RID: 5188 RVA: 0x0007974C File Offset: 0x0007794C
	private void RestoreSnapshot(DialogueSlotManager.PreviewSnapshot s, int p)
	{
		if (s == null)
		{
			return;
		}
		DialogueFrame dialogueFrame = (p >= 0 && p < this.PreviewTimeline.Count) ? this.dialogueOutline.FrameCollection[this.PreviewTimeline[p].Index] : null;
		bool flag = dialogueFrame != null && dialogueFrame.FrameType == DialogueFrameType.DialogOnly && dialogueFrame.SlotData != null;
		DialogueSlotManager.SetLocalPose(this.SlotManager.transform, s.Stage, false);
		DialogueSlotManager.SetLocalPose(this.CamSlot.ActiveCam, s.Camera, false);
		Camera component = this.CamSlot.ActiveCam.GetComponent<Camera>();
		if (component != null)
		{
			component.fieldOfView = s.Fov;
		}
		int slotid = 1;
		while (slotid < s.Slots.Length && slotid < this.SlotManager.SlotCount)
		{
			Transform slot = this.SlotManager.GetSlot(slotid);
			DialogueSlotManager.SetLocalPose(slot, s.Slots[slotid], false);
			if (!(slot == null) && slot.childCount != 0)
			{
				DialogueSlotManager.PreviewPose pose = s.Characters[slotid];
				SlotPosition slotPosition = flag ? dialogueFrame.SlotData.Find((SlotPosition x) => x.SlotID == slotid) : null;
				if (slotPosition != null)
				{
					pose.Active = !slotPosition.Hidden;
				}
				DialogueSlotManager.SetLocalPose(slot.GetChild(0), pose, true);
			}
			int slotid2 = slotid;
			slotid = slotid2 + 1;
		}
	}

	// Token: 0x06001445 RID: 5189 RVA: 0x000798DC File Offset: 0x00077ADC
	private DialogueSlotManager.PreviewSnapshot StartSnapshot(int p)
	{
		if (p <= 0)
		{
			return this.previewInitial;
		}
		int num = p - 1;
		while (num >= 0 && !this.previewEnds.ContainsKey(num))
		{
			num--;
		}
		for (int i = num + 1; i < p; i++)
		{
			this.RestoreSnapshot((i == 0) ? this.previewInitial : this.previewEnds[i - 1], i);
			this.PosePreviewFrame(i, this.PreviewTimeline[i].Length);
			this.previewEnds[i] = this.CaptureSnapshot();
		}
		return this.previewEnds[p - 1];
	}

	// Token: 0x06001446 RID: 5190 RVA: 0x00079978 File Offset: 0x00077B78
	private void PosePreviewFrame(int p, float time)
	{
		DialogueSlotManager.PreviewFrame previewFrame = this.PreviewTimeline[p];
		DialogueFrame dialogueFrame = this.dialogueOutline.FrameCollection[previewFrame.Index];
		if (dialogueFrame.FrameType != DialogueFrameType.DialogOnly)
		{
			return;
		}
		Transform transform = this.SlotManager.transform;
		Transform activeCam = this.CamSlot.ActiveCam;
		Camera component = activeCam.GetComponent<Camera>();
		int slotCount = this.SlotManager.SlotCount;
		if (this.dialogueOutline.SceneType == DialogueSceneType.Scene)
		{
			this.SlotManager.SetPosition(this.dialogueOutline.SceneType, dialogueFrame.dialogueScenePosition, dialogueFrame.dialogueSceneRotation);
		}
		Pose pose = new Pose(activeCam.position, activeCam.rotation);
		float a = (component != null) ? component.fieldOfView : 60f;
		Pose?[] array = new Pose?[slotCount];
		for (int i = 1; i < slotCount; i++)
		{
			Transform slot = this.SlotManager.GetSlot(i);
			if (slot != null)
			{
				array[i] = new Pose?(new Pose(slot.position, slot.rotation));
			}
		}
		this.SlotManager.InitSlots(dialogueFrame.SlotData, activeCam.gameObject);
		Pose pose2 = new Pose(activeCam.position, activeCam.rotation);
		float num = (component != null) ? component.fieldOfView : 60f;
		Pose[] array2 = new Pose[slotCount];
		for (int j = 1; j < slotCount; j++)
		{
			Transform slot2 = this.SlotManager.GetSlot(j);
			if (slot2 != null)
			{
				array2[j] = new Pose(slot2.position, slot2.rotation);
			}
		}
		bool flag = previewFrame.LerpIn && dialogueFrame.LerpShot;
		bool flag2 = previewFrame.LerpIn && dialogueFrame.LerpPositions;
		bool flag3 = flag || flag2;
		List<DialogueSlotManager.PreviewMove> list = new List<DialogueSlotManager.PreviewMove>();
		foreach (DialogueFrameAction dialogueFrameAction in DialogueSlotManager.Actions(dialogueFrame))
		{
			if (DialogueSlotManager.HasMove(dialogueFrameAction))
			{
				bool flag4 = DialogueSlotManager.Keyed(dialogueFrame);
				float num2 = DialogueSlotManager.MoveStart(previewFrame, dialogueFrame, dialogueFrameAction);
				DialogueSlotManager.PreviewMove previewMove = new DialogueSlotManager.PreviewMove
				{
					Slot = dialogueFrameAction.SlotID,
					At = (flag4 ? num2 : DialogueSlotManager.ActionTime(dialogueFrame, dialogueFrameAction)),
					Delay = DialogueSlotManager.MoveDelay(previewFrame, dialogueFrame, dialogueFrameAction),
					Start = num2,
					Trans = (flag4 ? DialogueSlotManager.KeyTween(previewFrame, dialogueFrame, dialogueFrameAction) : dialogueFrameAction.TransitionData),
					AutoGait = DialogueSlotManager.AutoGait(dialogueFrameAction),
					AutoFace = DialogueSlotManager.AutoFace(dialogueFrameAction)
				};
				if (previewMove.Slot == 0)
				{
					DialogueSlotManager.PreviewMove previewMove2 = previewMove;
					SlotPosition shot;
					if (dialogueFrame.SlotData == null)
					{
						shot = null;
					}
					else
					{
						shot = dialogueFrame.SlotData.Find((SlotPosition x) => x.SlotID == 0);
					}
					previewMove2.Shot = shot;
					if (previewMove.Shot == null)
					{
						goto IL_2EE;
					}
				}
				else if (this.SlotManager.GetSlot(previewMove.Slot) == null)
				{
					goto IL_2EE;
				}
				list.Add(previewMove);
			}
			IL_2EE:;
		}
		list = (from m in list
		orderby m.Start
		select m).ToList<DialogueSlotManager.PreviewMove>();
		bool flag5 = dialogueFrame.OrbitSpeed != 0f || dialogueFrame.OrbitTarget > 0;
		Func<Vector3> func = flag5 ? this.OrbitTarget(dialogueFrame) : null;
		bool flag6 = this.SlotManager.GetSlot(dialogueFrame.OrbitTarget) != null;
		float num3 = flag ? dialogueFrame.LerpTime : 0f;
		bool flag7 = flag5 && flag6 && !flag;
		if (this.previewGaits.Length != slotCount)
		{
			this.previewGaits = new Vector3?[slotCount];
		}
		for (int l = 0; l < slotCount; l++)
		{
			this.previewGaits[l] = null;
		}
		float num4 = 0f;
		float num5 = 0f;
		for (;;)
		{
			if (flag3)
			{
				bool flag8 = num4 >= dialogueFrame.LerpTime;
				float t = DialogueEasing.Evaluate(dialogueFrame.LerpEasing, (dialogueFrame.LerpTime > 0f) ? (num4 / dialogueFrame.LerpTime) : 1f);
				if (flag)
				{
					activeCam.SetPositionAndRotation(flag8 ? pose2.position : Vector3.LerpUnclamped(pose.position, pose2.position, t), flag8 ? pose2.rotation : Quaternion.SlerpUnclamped(pose.rotation, pose2.rotation, t));
					if (component != null)
					{
						component.fieldOfView = (flag8 ? num : Mathf.LerpUnclamped(a, num, t));
					}
				}
				if (flag2)
				{
					for (int n = 1; n < slotCount; n++)
					{
						Transform slot3 = this.SlotManager.GetSlot(n);
						if (!(slot3 == null) && array[n] != null)
						{
							Pose value = array[n].Value;
							slot3.SetPositionAndRotation(flag8 ? array2[n].position : Vector3.LerpUnclamped(value.position, array2[n].position, t), flag8 ? array2[n].rotation : Quaternion.SlerpUnclamped(value.rotation, array2[n].rotation, t));
						}
					}
				}
				flag3 = !flag8;
			}
			foreach (DialogueSlotManager.PreviewMove previewMove3 in list)
			{
				if (previewMove3.Slot != 0 && !previewMove3.Done && num4 >= previewMove3.Start)
				{
					Transform slot4 = this.SlotManager.GetSlot(previewMove3.Slot);
					DialogueFrameTransition trans = previewMove3.Trans;
					if (!previewMove3.Started)
					{
						previewMove3.Started = true;
						previewMove3.StartPos = slot4.position;
						previewMove3.StartRot = slot4.rotation;
						if (trans.Space == 1)
						{
							previewMove3.EndPos = trans.Position;
							previewMove3.EndRot = Quaternion.Euler(trans.Rotation);
						}
						else if (trans.Space == 2)
						{
							previewMove3.EndPos = activeCam.TransformPoint(trans.Position);
							previewMove3.EndRot = activeCam.rotation * Quaternion.Euler(trans.Rotation);
						}
						else
						{
							previewMove3.EndPos = transform.TransformPoint(trans.Position);
							previewMove3.EndRot = transform.rotation * Quaternion.Euler(trans.Rotation);
						}
					}
					float num6 = num4 - previewMove3.Start;
					float num7 = (trans.TransitionTime > 0f) ? DialogueEasing.Evaluate(trans.Easing, num6 / trans.TransitionTime) : 1f;
					if (num6 >= trans.TransitionTime)
					{
						num7 = 1f;
						previewMove3.Done = true;
					}
					Vector3 vector = Vector3.LerpUnclamped(previewMove3.StartPos, previewMove3.EndPos, num7);
					if (trans.Grounded)
					{
						vector = DialogueSlotPositioner.Ground(vector);
					}
					slot4.SetPositionAndRotation(vector, DialogueSlotPositioner.MoveRotation(previewMove3.StartPos, previewMove3.EndPos, previewMove3.StartRot, previewMove3.EndRot, num7, num6, trans.TransitionTime, previewMove3.AutoFace));
					this.previewGaits[previewMove3.Slot] = null;
					if (previewMove3.AutoGait && !previewMove3.Done && trans.TransitionTime > 0f)
					{
						float num8 = Mathf.Max(0f, num6 - 0.02f);
						float num9 = Mathf.Min(trans.TransitionTime, num6 + 0.02f);
						float num10 = DialogueEasing.Evaluate(trans.Easing, num8 / trans.TransitionTime);
						float num11 = DialogueEasing.Evaluate(trans.Easing, num9 / trans.TransitionTime);
						if (num9 > num8)
						{
							this.previewGaits[previewMove3.Slot] = new Vector3?((previewMove3.EndPos - previewMove3.StartPos) * ((num11 - num10) / (num9 - num8)));
						}
					}
				}
			}
			bool flag9 = false;
			foreach (DialogueSlotManager.PreviewMove previewMove4 in list)
			{
				if (previewMove4.Slot == 0 && !previewMove4.Done && num4 >= previewMove4.At)
				{
					flag9 = true;
					if (num4 >= previewMove4.Start)
					{
						DialogueFrameTransition trans2 = previewMove4.Trans;
						if (!previewMove4.Started)
						{
							previewMove4.Started = true;
							previewMove4.StartPos = activeCam.localPosition;
							previewMove4.StartRot = activeCam.localRotation;
							previewMove4.StartFov = ((component != null) ? component.fieldOfView : previewMove4.Shot.FOV);
						}
						float num12 = (trans2.FOV > 0f) ? trans2.FOV : previewMove4.Shot.FOV;
						float num13 = num4 - previewMove4.Start;
						if (num13 < trans2.TransitionTime)
						{
							float t2 = DialogueEasing.Evaluate(trans2.Easing, num13 / trans2.TransitionTime);
							activeCam.localPosition = Vector3.LerpUnclamped(previewMove4.StartPos, trans2.Position, t2);
							activeCam.localRotation = Quaternion.SlerpUnclamped(previewMove4.StartRot, Quaternion.Euler(trans2.Rotation), t2);
							if (component != null)
							{
								component.fieldOfView = Mathf.LerpUnclamped(previewMove4.StartFov, num12, t2);
							}
						}
						else
						{
							activeCam.localPosition = trans2.Position;
							activeCam.localEulerAngles = trans2.Rotation;
							if (component != null)
							{
								component.fieldOfView = num12;
							}
							previewMove4.Done = true;
						}
					}
				}
			}
			if (flag7)
			{
				if (flag9)
				{
					flag7 = false;
				}
				else if (num4 >= num3)
				{
					flag7 = false;
					Vector3 forward = func() - activeCam.position;
					if (forward.sqrMagnitude > 0.0001f)
					{
						activeCam.rotation = Quaternion.LookRotation(forward);
					}
				}
			}
			if (flag5 && !flag9 && num4 >= num3 && num5 > 0f)
			{
				Vector3 vector2 = func();
				if (dialogueFrame.OrbitSpeed != 0f)
				{
					activeCam.RotateAround(vector2, Vector3.up, dialogueFrame.OrbitSpeed * num5);
				}
				if (flag6)
				{
					Vector3 forward2 = vector2 - activeCam.position;
					if (forward2.sqrMagnitude > 0.0001f)
					{
						activeCam.rotation = Quaternion.Slerp(activeCam.rotation, Quaternion.LookRotation(forward2), 1f - Mathf.Exp(-4f * num5));
					}
				}
			}
			if (num4 >= time)
			{
				break;
			}
			num5 = Mathf.Min(0.016666668f, time - num4);
			num4 += num5;
		}
	}

	// Token: 0x06001447 RID: 5191 RVA: 0x0007A4CC File Offset: 0x000786CC
	public void PreviewRefetch(bool fromServer = false)
	{
		if (!this.PreviewReady || this.PreviewRefetching)
		{
			return;
		}
		if (!fromServer || !this.HasEdits)
		{
			this.PreviewRefetching = true;
			this.previewRefetch = base.StartCoroutine(this.PreviewRefetchRoutine());
			return;
		}
		this.PreviewStatus = "Saved in the admin: Refresh to load it (drops your unsaved edits).";
		Action previewChanged = DialogueSlotManager.PreviewChanged;
		if (previewChanged == null)
		{
			return;
		}
		previewChanged();
	}

	// Token: 0x06001448 RID: 5192 RVA: 0x0007A529 File Offset: 0x00078729
	private IEnumerator PreviewRefetchRoutine()
	{
		DialogueOutline loaded = this.dialogueOutline;
		int id = this.DialogueID;
		this.PreviewReady = false;
		yield return this.GetDialogData(id);
		DialogueOutline dialogueOutline = this.dialogueOutline;
		this.previewRefetch = null;
		this.PreviewRefetching = false;
		if (this.loadFailed || dialogueOutline == null || dialogueOutline.FrameCollection == null || dialogueOutline.FrameCollection.Length == 0)
		{
			this.loadFailed = false;
			this.dialogueOutline = loaded;
			this.PreviewReady = true;
			this.PreviewStatus = ((this.refetchStatus != null) ? (this.refetchStatus + " ") : "") + "Couldn't get the dialogue's data: still showing the last copy.";
			this.refetchStatus = null;
			this.saveSentKeys = null;
			Action previewChanged = DialogueSlotManager.PreviewChanged;
			if (previewChanged != null)
			{
				previewChanged();
			}
			yield break;
		}
		if (DialogueSlotManager.PreviewLoadKey(dialogueOutline) != this.previewLoadKey)
		{
			this.dialogueOutline = loaded;
			int previewStartFrame = this.PreviewStartFrame;
			this.currentFrame = null;
			DialogueSlotManager.Close(false);
			DialogueSlotManager.OpenInEditor(id, previewStartFrame);
			this.PreviewStatus = ((this.refetchStatus != null) ? (this.refetchStatus + " ") : "") + "Characters, stage, music or cutscenes changed: reloaded it all.";
			this.refetchStatus = null;
			this.saveSentKeys = null;
			yield break;
		}
		foreach (DialogueFrame dialogueFrame in dialogueOutline.FrameCollection)
		{
			if (dialogueFrame.IsCinematic && string.IsNullOrEmpty(dialogueFrame.CutsceneName))
			{
				dialogueFrame.FrameType = DialogueFrameType.DialogOnly;
			}
		}
		dialogueOutline.Characters = loaded.Characters;
		this.CamSlot.InitLighting((DialogueCameraSlot.LightingType)dialogueOutline.LightingType);
		this.RebuildPreview();
		this.ResetEdits();
		this.PreviewReady = true;
		this.PreviewStatus = ((this.refetchStatus != null) ? (this.refetchStatus + this.CheckSavedFrames()) : ("Data refreshed at " + DateTime.Now.ToString("HH:mm:ss") + "."));
		this.refetchStatus = null;
		Action previewChanged2 = DialogueSlotManager.PreviewChanged;
		if (previewChanged2 != null)
		{
			previewChanged2();
		}
		yield break;
	}

	// Token: 0x06001449 RID: 5193 RVA: 0x0007A538 File Offset: 0x00078738
	private static string PreviewLoadKey(DialogueOutline d)
	{
		IEnumerable<object> enumerable = from c in d.Characters ?? new List<DialogueCharacter>()
		select new object[]
		{
			c.NPCID,
			c.SlotID,
			c.CutsceneName,
			c.OffsetY,
			c.WorldPosition.x,
			c.WorldPosition.y,
			c.WorldPosition.z,
			c.Rotation.x,
			c.Rotation.y,
			c.Rotation.z
		};
		IEnumerable<string> enumerable2 = from n in (from f in d.FrameCollection ?? new DialogueFrame[0]
		where f.IsCinematic && !string.IsNullOrEmpty(f.CutsceneName)
		select f.CutsceneName).Distinct<string>()
		orderby n
		select n;
		return JsonConvert.SerializeObject(new object[]
		{
			d.SceneType,
			d.BackgroundImage,
			d.BackgroundPrefab,
			d.BackgroundBundle,
			d.scenePostionOffset,
			d.sceneRotation,
			enumerable,
			enumerable2
		});
	}

	// Token: 0x1700028F RID: 655
	// (get) Token: 0x0600144A RID: 5194 RVA: 0x0007A649 File Offset: 0x00078849
	// (set) Token: 0x0600144B RID: 5195 RVA: 0x0007A651 File Offset: 0x00078851
	public bool Saving { get; private set; }

	// Token: 0x17000290 RID: 656
	// (get) Token: 0x0600144C RID: 5196 RVA: 0x0007A65A File Offset: 0x0007885A
	// (set) Token: 0x0600144D RID: 5197 RVA: 0x0007A662 File Offset: 0x00078862
	public List<string> SaveConflicts { get; private set; }

	// Token: 0x0600144E RID: 5198 RVA: 0x0007A66C File Offset: 0x0007886C
	public void SaveEdits(bool overwrite = false)
	{
		if (this.Saving || !this.PreviewReady || this.PreviewRefetching || !this.HasEdits || this.dialogueOutline == null)
		{
			return;
		}
		if (!(Game.Instance == null) && !(Game.Instance.aec == null))
		{
			this.Saving = true;
			this.SaveConflicts = null;
			base.StartCoroutine(this.SaveRoutine(overwrite, this.saveGeneration));
			return;
		}
		this.PreviewStatus = "Not saved: not connected to a game server.";
		Action previewChanged = DialogueSlotManager.PreviewChanged;
		if (previewChanged == null)
		{
			return;
		}
		previewChanged();
	}

	// Token: 0x0600144F RID: 5199 RVA: 0x0007A6FE File Offset: 0x000788FE
	private IEnumerator SaveRoutine(bool overwrite, int generation)
	{
		int id = this.DialogueID;
		this.PreviewStatus = "Checking the saved copy...";
		Action previewChanged = DialogueSlotManager.PreviewChanged;
		if (previewChanged != null)
		{
			previewChanged();
		}
		DialogueOutline fresh = null;
		string fetchError = null;
		using (UnityWebRequest www = UnityWebRequest.Get(Main.WebServiceURL + "/Utilities/GetDialogueByID?dialogueID=" + id.ToString() + "&allActions=true"))
		{
			yield return www.SendWebRequest();
			if (www.result != UnityWebRequest.Result.Success)
			{
				fetchError = www.error;
			}
			else
			{
				try
				{
					fresh = JsonConvert.DeserializeObject<DialogueOutline>(www.downloadHandler.text);
				}
				catch (Exception ex)
				{
					fetchError = ex.Message;
				}
			}
		}
		UnityWebRequest www = null;
		if (generation != this.saveGeneration)
		{
			yield break;
		}
		if (fresh == null || fresh.FrameCollection == null || this.dialogueOutline == null || this.DialogueID != id)
		{
			this.SaveStopped("Not saved: couldn't check the saved copy first (" + (fetchError ?? "no data") + ").");
			yield break;
		}
		this.RecountEdits();
		DialogueSlotManager.EditState editState = JsonConvert.DeserializeObject<DialogueSlotManager.EditState>(this.editOriginal, DialogueSlotManager.EditJson);
		List<DialogueFrame> frames = (from f in this.dialogueOutline.FrameCollection
		where this.editedFrames.Contains(f.ID)
		select f).ToList<DialogueFrame>();
		List<DialogueFrame> created = (from f in frames
		where DialogueSlotManager.IsNewFrame(f.ID)
		select f).ToList<DialogueFrame>();
		List<int> deleted = (from d in this.deletedFrames
		where fresh.FrameCollection.Any((DialogueFrame f) => f.ID == d)
		select d).ToList<int>();
		bool order = this.orderEdited;
		List<string> list = new List<string>();
		IEnumerable<DialogueFrame> first = frames;
		IEnumerable<DialogueFrame> frames2 = editState.Frames;
		Func<DialogueFrame, bool> <>9__5;
		Func<DialogueFrame, bool> predicate;
		if ((predicate = <>9__5) == null)
		{
			predicate = (<>9__5 = ((DialogueFrame f) => deleted.Contains(f.ID)));
		}
		using (IEnumerator<DialogueFrame> enumerator = first.Concat(frames2.Where(predicate)).GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				DialogueFrame frame = enumerator.Current;
				if (!DialogueSlotManager.IsNewFrame(frame.ID))
				{
					DialogueFrame dialogueFrame = editState.Frames.FirstOrDefault((DialogueFrame f) => f.ID == frame.ID);
					DialogueFrame dialogueFrame2 = fresh.FrameCollection.FirstOrDefault((DialogueFrame f) => f.ID == frame.ID);
					if (dialogueFrame2 == null)
					{
						this.SaveStopped("Not saved: frame " + frame.ID.ToString() + " isn't in the dialogue any more (deleted in the admin?). Refresh to load it as it is.");
						yield break;
					}
					if (dialogueFrame != null && DialogueSlotManager.ConflictKey(dialogueFrame) != DialogueSlotManager.ConflictKey(dialogueFrame2))
					{
						list.Add("frame " + frame.ID.ToString() + (deleted.Contains(frame.ID) ? " (which you deleted)" : ""));
					}
				}
			}
		}
		DialogueSlotManager.DialogueSettings dialogueSettings = DialogueSlotManager.SettingsFrom(fresh, fresh.Characters);
		if (this.settingsEdited && JsonConvert.SerializeObject(DialogueSlotManager.SaveSettings(editState.Settings)) != JsonConvert.SerializeObject(DialogueSlotManager.SaveSettings(dialogueSettings)))
		{
			list.Add("the dialogue settings");
		}
		if (this.charactersEdited && JsonConvert.SerializeObject(DialogueSlotManager.SaveCharacters(editState.Settings.Starts)) != JsonConvert.SerializeObject(DialogueSlotManager.SaveCharacters(dialogueSettings.Starts)))
		{
			list.Add("the characters");
		}
		if (list.Count > 0 && !overwrite)
		{
			this.SaveConflicts = list;
			this.SaveStopped("Not saved: " + string.Join(", ", list) + " changed since you loaded it. Save again to overwrite, or Refresh to load the saved copy.");
			yield break;
		}
		List<DialogueSlotManager.CharacterStart> characters = this.SettingsOf(this.dialogueOutline).Starts;
		if (this.charactersEdited)
		{
			if (characters.Any((DialogueSlotManager.CharacterStart c) => c.Scale <= 0f))
			{
				this.SaveStopped("Not saved: this web API doesn't send the characters' starting offsets, so saving the characters would lose them. Use a web API with the editor's update.");
				yield break;
			}
		}
		using (List<DialogueFrame>.Enumerator enumerator2 = frames.GetEnumerator())
		{
			while (enumerator2.MoveNext())
			{
				DialogueFrame frame = enumerator2.Current;
				DialogueFrame stored = fresh.FrameCollection.FirstOrDefault((DialogueFrame f) => f.ID == frame.ID);
				string str;
				DialogueSaveFrame dialogueSaveFrame = DialogueSlotManager.SaveFrame(frame, stored, this.ShotSlotsOf(frame.ShotGroupID, fresh), out str);
				string text = DialogueSlotManager.IsNewFrame(frame.ID) ? "(new)" : frame.ID.ToString();
				if (dialogueSaveFrame == null)
				{
					this.SaveStopped("Not saved: frame " + text + ": " + str);
					yield break;
				}
				int num = Encoding.UTF8.GetByteCount(JsonConvert.SerializeObject(new RequestSaveDialogue
				{
					DialogueID = id,
					Frame = dialogueSaveFrame
				}, DialogueSlotManager.SaveMessageJson)) + 2;
				if (num > 15000)
				{
					this.SaveStopped(string.Concat(new string[]
					{
						"Not saved: frame ",
						text,
						" is too big to send in one message (",
						(num / 1024).ToString(),
						" KB, the limit is ",
						14.ToString(),
						" KB). Shorten its text or choices."
					}));
					yield break;
				}
			}
		}
		int total = created.Count + (this.settingsEdited ? 1 : 0) + (this.charactersEdited ? 1 : 0) + frames.Count + deleted.Count + (order ? 1 : 0);
		int done = 0;
		int newShots = 0;
		this.saveSentKeys = new Dictionary<int, string>();
		foreach (DialogueFrame frame3 in created)
		{
			RequestSaveDialogue requestSaveDialogue = new RequestSaveDialogue();
			requestSaveDialogue.DialogueID = id;
			requestSaveDialogue.CreateFrame = true;
			int num2 = done;
			done = num2 + 1;
			yield return this.SendPart(requestSaveDialogue, generation, num2, total);
			if (!this.saveOk)
			{
				yield break;
			}
			this.RemapFrameID(frame3.ID, this.saveResponse.NewID);
			this.undoStack.Clear();
			this.redoStack.Clear();
			this.RecountEdits();
			this.RebuildPreview();
			frame3 = null;
		}
		List<DialogueFrame>.Enumerator enumerator3 = default(List<DialogueFrame>.Enumerator);
		if (this.settingsEdited)
		{
			DialogueSlotManager.<>c__DisplayClass327_4 CS$<>8__locals4 = new DialogueSlotManager.<>c__DisplayClass327_4();
			DialogueSlotManager.DialogueSettings dialogueSettings2 = this.SettingsOf(this.dialogueOutline);
			CS$<>8__locals4.sent = JsonConvert.SerializeObject(dialogueSettings2, DialogueSlotManager.EditJson);
			RequestSaveDialogue requestSaveDialogue2 = new RequestSaveDialogue();
			requestSaveDialogue2.DialogueID = id;
			requestSaveDialogue2.Settings = DialogueSlotManager.SaveSettings(dialogueSettings2);
			int num2 = done;
			done = num2 + 1;
			yield return this.SendPart(requestSaveDialogue2, generation, num2, total);
			if (!this.saveOk)
			{
				yield break;
			}
			this.MarkSaved(delegate(DialogueSlotManager.EditState o)
			{
				List<DialogueSlotManager.CharacterStart> starts = o.Settings.Starts;
				o.Settings = JsonConvert.DeserializeObject<DialogueSlotManager.DialogueSettings>(CS$<>8__locals4.sent, DialogueSlotManager.EditJson);
				o.Settings.Starts = starts;
			});
			CS$<>8__locals4 = null;
		}
		if (this.charactersEdited)
		{
			DialogueSlotManager.<>c__DisplayClass327_5 CS$<>8__locals5 = new DialogueSlotManager.<>c__DisplayClass327_5();
			CS$<>8__locals5.sent = JsonConvert.SerializeObject(characters, DialogueSlotManager.EditJson);
			RequestSaveDialogue requestSaveDialogue3 = new RequestSaveDialogue();
			requestSaveDialogue3.DialogueID = id;
			requestSaveDialogue3.Characters = DialogueSlotManager.SaveCharacters(characters);
			int num2 = done;
			done = num2 + 1;
			yield return this.SendPart(requestSaveDialogue3, generation, num2, total);
			if (!this.saveOk)
			{
				yield break;
			}
			this.MarkSaved(delegate(DialogueSlotManager.EditState o)
			{
				o.Settings.Starts = JsonConvert.DeserializeObject<List<DialogueSlotManager.CharacterStart>>(CS$<>8__locals5.sent, DialogueSlotManager.EditJson);
			});
			CS$<>8__locals5 = null;
		}
		using (List<DialogueFrame>.Enumerator enumerator3 = frames.GetEnumerator())
		{
			while (enumerator3.MoveNext())
			{
				DialogueSlotManager.<>c__DisplayClass327_6 CS$<>8__locals6 = new DialogueSlotManager.<>c__DisplayClass327_6();
				CS$<>8__locals6.frame = enumerator3.Current;
				DialogueSlotManager.<>c__DisplayClass327_7 CS$<>8__locals7 = new DialogueSlotManager.<>c__DisplayClass327_7();
				DialogueFrame stored2 = fresh.FrameCollection.FirstOrDefault((DialogueFrame f) => f.ID == CS$<>8__locals6.frame.ID);
				string text2;
				DialogueSaveFrame frame2 = DialogueSlotManager.SaveFrame(CS$<>8__locals6.frame, stored2, this.ShotSlotsOf(CS$<>8__locals6.frame.ShotGroupID, fresh), out text2);
				CS$<>8__locals7.sent = JsonConvert.SerializeObject(CS$<>8__locals6.frame, DialogueSlotManager.EditJson);
				this.saveSentKeys[CS$<>8__locals6.frame.ID] = DialogueSlotManager.SavedKey(CS$<>8__locals6.frame);
				RequestSaveDialogue requestSaveDialogue4 = new RequestSaveDialogue();
				requestSaveDialogue4.DialogueID = id;
				requestSaveDialogue4.Frame = frame2;
				int num2 = done;
				done = num2 + 1;
				yield return this.SendPart(requestSaveDialogue4, generation, num2, total);
				if (!this.saveOk)
				{
					yield break;
				}
				if (this.saveResponse.NewShot)
				{
					num2 = newShots;
					newShots = num2 + 1;
				}
				CS$<>8__locals7.frameID = CS$<>8__locals6.frame.ID;
				this.MarkSaved(delegate(DialogueSlotManager.EditState o)
				{
					DialogueFrame dialogueFrame3 = JsonConvert.DeserializeObject<DialogueFrame>(CS$<>8__locals7.sent, DialogueSlotManager.EditJson);
					DialogueFrame[] frames3 = o.Frames;
					Predicate<DialogueFrame> match;
					if ((match = CS$<>8__locals7.<>9__13) == null)
					{
						match = (CS$<>8__locals7.<>9__13 = ((DialogueFrame f) => f.ID == CS$<>8__locals7.frameID));
					}
					int num3 = Array.FindIndex<DialogueFrame>(frames3, match);
					if (num3 >= 0)
					{
						o.Frames[num3] = dialogueFrame3;
						return;
					}
					o.Frames = o.Frames.Concat(new DialogueFrame[]
					{
						dialogueFrame3
					}).ToArray<DialogueFrame>();
				});
				CS$<>8__locals7 = null;
				CS$<>8__locals6 = null;
			}
		}
		enumerator3 = default(List<DialogueFrame>.Enumerator);
		foreach (int frameID in deleted)
		{
			DialogueSlotManager.<>c__DisplayClass327_8 CS$<>8__locals8 = new DialogueSlotManager.<>c__DisplayClass327_8();
			RequestSaveDialogue requestSaveDialogue5 = new RequestSaveDialogue();
			requestSaveDialogue5.DialogueID = id;
			requestSaveDialogue5.DeleteFrameID = frameID;
			int num2 = done;
			done = num2 + 1;
			yield return this.SendPart(requestSaveDialogue5, generation, num2, total);
			if (!this.saveOk)
			{
				yield break;
			}
			CS$<>8__locals8.gone = frameID;
			this.MarkSaved(delegate(DialogueSlotManager.EditState o)
			{
				IEnumerable<DialogueFrame> frames3 = o.Frames;
				Func<DialogueFrame, bool> predicate2;
				if ((predicate2 = CS$<>8__locals8.<>9__15) == null)
				{
					predicate2 = (CS$<>8__locals8.<>9__15 = ((DialogueFrame f) => f.ID != CS$<>8__locals8.gone));
				}
				o.Frames = frames3.Where(predicate2).ToArray<DialogueFrame>();
			});
			CS$<>8__locals8 = null;
		}
		List<int>.Enumerator enumerator4 = default(List<int>.Enumerator);
		if (order)
		{
			DialogueSlotManager.<>c__DisplayClass327_9 CS$<>8__locals9 = new DialogueSlotManager.<>c__DisplayClass327_9();
			CS$<>8__locals9.ids = (from f in this.dialogueOutline.FrameCollection
			select f.ID into f
			where !DialogueSlotManager.IsNewFrame(f)
			select f).ToList<int>();
			RequestSaveDialogue requestSaveDialogue6 = new RequestSaveDialogue();
			requestSaveDialogue6.DialogueID = id;
			requestSaveDialogue6.FrameOrder = CS$<>8__locals9.ids;
			int num2 = done;
			done = num2 + 1;
			yield return this.SendPart(requestSaveDialogue6, generation, num2, total);
			if (!this.saveOk)
			{
				yield break;
			}
			this.MarkSaved(delegate(DialogueSlotManager.EditState o)
			{
				IEnumerable<DialogueFrame> frames3 = o.Frames;
				Func<DialogueFrame, int> keySelector;
				if ((keySelector = CS$<>8__locals9.<>9__19) == null)
				{
					keySelector = (CS$<>8__locals9.<>9__19 = delegate(DialogueFrame f)
					{
						int num3 = CS$<>8__locals9.ids.IndexOf(f.ID);
						if (num3 >= 0)
						{
							return num3;
						}
						return int.MaxValue;
					});
				}
				o.Frames = frames3.OrderBy(keySelector).ToArray<DialogueFrame>();
			});
			CS$<>8__locals9 = null;
		}
		this.Saving = false;
		List<string> list2 = new List<string>();
		if (created.Count > 0)
		{
			list2.Add(created.Count.ToString() + " new");
		}
		if (deleted.Count > 0)
		{
			list2.Add(deleted.Count.ToString() + " deleted");
		}
		if (newShots > 0)
		{
			list2.Add(newShots.ToString() + ((newShots == 1) ? " frame got its own shot" : " frames got their own shots"));
		}
		string str2 = string.Concat(new string[]
		{
			"Saved ",
			total.ToString(),
			(total == 1) ? " part" : " parts",
			" at ",
			DateTime.Now.ToString("HH:mm:ss"),
			(list2.Count > 0) ? (" (" + string.Join(", ", list2) + ")") : "",
			"."
		});
		if (this.HasEdits)
		{
			this.saveSentKeys = null;
			this.PreviewStatus = str2 + " What you changed while it saved isn't saved yet.";
			Action previewChanged2 = DialogueSlotManager.PreviewChanged;
			if (previewChanged2 != null)
			{
				previewChanged2();
			}
			yield break;
		}
		this.refetchStatus = str2;
		this.PreviewStatus = str2 + " Loading what was stored...";
		Action previewChanged3 = DialogueSlotManager.PreviewChanged;
		if (previewChanged3 != null)
		{
			previewChanged3();
		}
		this.PreviewRefetch(false);
		yield break;
		yield break;
	}

	// Token: 0x06001450 RID: 5200 RVA: 0x0007A71B File Offset: 0x0007891B
	private IEnumerator SendPart(RequestSaveDialogue request, int generation, int done, int total)
	{
		this.saveOk = false;
		int tag = this.saveTag + 1;
		this.saveTag = tag;
		request.Tag = tag;
		this.saveSending = request;
		this.saveResponse = null;
		this.PreviewStatus = string.Concat(new string[]
		{
			"Saving ",
			(done + 1).ToString(),
			" of ",
			total.ToString(),
			"..."
		});
		Action previewChanged = DialogueSlotManager.PreviewChanged;
		if (previewChanged != null)
		{
			previewChanged();
		}
		Game.Instance.aec.sendRequest(request);
		float until = Time.realtimeSinceStartup + 20f;
		while (this.saveResponse == null && generation == this.saveGeneration && Time.realtimeSinceStartup < until)
		{
			yield return null;
		}
		this.saveSending = null;
		if (generation != this.saveGeneration)
		{
			yield break;
		}
		string text = (done > 0) ? string.Concat(new string[]
		{
			" (",
			done.ToString(),
			" of ",
			total.ToString(),
			" parts were saved before it)"
		}) : "";
		if (this.saveResponse == null)
		{
			this.SaveStopped(string.Concat(new string[]
			{
				"Not saved: the game server didn't answer in ",
				20f.ToString(),
				"s. It may be a build without the dialogue editor's save (connect to one that has it, like Localhost)",
				text,
				"."
			}));
			yield break;
		}
		if (!this.saveResponse.Success)
		{
			this.SaveStopped("Not saved: " + this.saveResponse.Message + text);
			yield break;
		}
		this.saveOk = true;
		yield break;
	}

	// Token: 0x06001451 RID: 5201 RVA: 0x0007A748 File Offset: 0x00078948
	public void OnSaveResponse(ResponseSaveDialogue response)
	{
		if (this.createTag == 0 || response.Tag != this.createTag)
		{
			if (this.saveSending != null && response.Tag == this.saveSending.Tag)
			{
				this.saveResponse = response;
			}
			return;
		}
		Action<ResponseSaveDialogue> action = this.createDone;
		this.createTag = 0;
		this.createDone = null;
		if (action == null)
		{
			return;
		}
		action(response);
	}

	// Token: 0x06001452 RID: 5202 RVA: 0x0007A7AD File Offset: 0x000789AD
	private void SaveStopped(string status)
	{
		this.Saving = false;
		this.PreviewStatus = status;
		this.RecountEdits();
		Action previewChanged = DialogueSlotManager.PreviewChanged;
		if (previewChanged == null)
		{
			return;
		}
		previewChanged();
	}

	// Token: 0x06001453 RID: 5203 RVA: 0x0007A7D4 File Offset: 0x000789D4
	private void MarkSaved(Action<DialogueSlotManager.EditState> apply)
	{
		DialogueSlotManager.EditState editState = JsonConvert.DeserializeObject<DialogueSlotManager.EditState>(this.editOriginal, DialogueSlotManager.EditJson);
		apply(editState);
		this.editOriginal = JsonConvert.SerializeObject(editState, DialogueSlotManager.EditJson);
		this.RecountEdits();
	}

	// Token: 0x06001454 RID: 5204 RVA: 0x0007A810 File Offset: 0x00078A10
	public void CreateDialogue(string name, Action<ResponseSaveDialogue> done)
	{
		if (Game.Instance == null || Game.Instance.aec == null)
		{
			done(new ResponseSaveDialogue
			{
				Success = false,
				Message = "Not connected to a game server."
			});
			return;
		}
		int num = this.saveTag + 1;
		this.saveTag = num;
		this.createTag = num;
		this.createDone = done;
		Game.Instance.aec.sendRequest(new RequestSaveDialogue
		{
			Tag = this.createTag,
			NewDialogueName = name
		});
		base.StartCoroutine(this.CreateTimeout(this.createTag));
	}

	// Token: 0x06001455 RID: 5205 RVA: 0x0007A8B2 File Offset: 0x00078AB2
	private IEnumerator CreateTimeout(int tag)
	{
		yield return new WaitForSecondsRealtime(20f);
		if (this.createTag != tag)
		{
			yield break;
		}
		Action<ResponseSaveDialogue> action = this.createDone;
		this.createTag = 0;
		this.createDone = null;
		if (action != null)
		{
			action(new ResponseSaveDialogue
			{
				Success = false,
				Message = "The game server didn't answer in " + 20f.ToString() + "s. It may be a build without the dialogue editor's save (connect to one that has it, like Localhost)."
			});
		}
		yield break;
	}

	// Token: 0x06001456 RID: 5206 RVA: 0x0007A8C8 File Offset: 0x00078AC8
	private string CheckSavedFrames()
	{
		if (this.saveSentKeys == null)
		{
			return null;
		}
		List<int> list = (from kv in this.saveSentKeys.Where(delegate(KeyValuePair<int, string> kv)
		{
			DialogueFrame dialogueFrame = this.dialogueOutline.FrameCollection.FirstOrDefault((DialogueFrame f) => f.ID == kv.Key);
			return dialogueFrame == null || DialogueSlotManager.SavedKey(dialogueFrame) != kv.Value;
		})
		select kv.Key).ToList<int>();
		this.saveSentKeys = null;
		if (list.Count != 0)
		{
			return " But the web API doesn't show frame " + string.Join<int>(", ", list) + " saved: it may read another database than the game server writes.";
		}
		return null;
	}

	// Token: 0x06001457 RID: 5207 RVA: 0x0007A94C File Offset: 0x00078B4C
	private static string SavedKey(DialogueFrame frame)
	{
		return JsonConvert.SerializeObject(new object[]
		{
			frame.DialogueText ?? "",
			frame.DialogueName ?? "",
			frame.NextFrameID,
			frame.timedFrame,
			frame.frameTime,
			(frame.FrameActions ?? new DialogueFrameAction[0]).Length,
			(frame.Choices ?? new DialogueChoice[0]).Length
		});
	}

	// Token: 0x06001458 RID: 5208 RVA: 0x0007A9E8 File Offset: 0x00078BE8
	private static string ConflictKey(DialogueFrame frame)
	{
		string text;
		return JsonConvert.SerializeObject(DialogueSlotManager.SaveFrame(frame, frame, null, out text));
	}

	// Token: 0x06001459 RID: 5209 RVA: 0x0007AA04 File Offset: 0x00078C04
	private static DialogueSlotManager.DialogueSettings SettingsFrom(DialogueOutline d, List<DialogueCharacter> characters)
	{
		return new DialogueSlotManager.DialogueSettings
		{
			Starts = DialogueSlotManager.CharactersOf(characters),
			Name = d.Name,
			About = d.About,
			BackgroundImage = d.BackgroundImage,
			CompleteAction = d.CompleteAction,
			SoundTrackID = d.SoundTrackID,
			EndSoundTrackID = d.EndSoundTrackID,
			SceneType = d.SceneType,
			LightingType = d.LightingType
		};
	}

	// Token: 0x0600145A RID: 5210 RVA: 0x0007AA84 File Offset: 0x00078C84
	private static DialogueSaveSettings SaveSettings(DialogueSlotManager.DialogueSettings s)
	{
		return new DialogueSaveSettings
		{
			Name = (s.Name ?? ""),
			About = s.About,
			Background = (s.BackgroundImage ?? ""),
			CompleteAction = (s.CompleteAction ?? ""),
			SoundTrackID = s.SoundTrackID,
			EndSoundTrackID = s.EndSoundTrackID,
			SceneType = (int)s.SceneType,
			LightingType = (int)s.LightingType
		};
	}

	// Token: 0x0600145B RID: 5211 RVA: 0x0007AB11 File Offset: 0x00078D11
	private static List<DialogueSaveCharacter> SaveCharacters(List<DialogueSlotManager.CharacterStart> starts)
	{
		return (from c in starts ?? new List<DialogueSlotManager.CharacterStart>()
		select new DialogueSaveCharacter
		{
			SlotID = c.SlotID,
			NPCID = c.NPCID,
			OffsetX = DialogueSlotManager.X(c.Offset),
			OffsetY = DialogueSlotManager.Y(c.Offset),
			OffsetZ = DialogueSlotManager.Z(c.Offset),
			RotationX = DialogueSlotManager.X(c.Rotation),
			RotationY = DialogueSlotManager.Y(c.Rotation),
			RotationZ = DialogueSlotManager.Z(c.Rotation),
			Scale = c.Scale,
			NameOverride = (string.IsNullOrEmpty(c.NameOverride) ? null : c.NameOverride)
		}).ToList<DialogueSaveCharacter>();
	}

	// Token: 0x0600145C RID: 5212 RVA: 0x0007AB48 File Offset: 0x00078D48
	private List<SlotPosition> ShotSlotsOf(int groupID, DialogueOutline fresh)
	{
		if (groupID <= 0)
		{
			return null;
		}
		DialogueFrame dialogueFrame = fresh.FrameCollection.FirstOrDefault((DialogueFrame f) => f.ShotGroupID == groupID && f.SlotData != null && f.SlotData.Count > 0);
		if (dialogueFrame != null)
		{
			return dialogueFrame.SlotData;
		}
		DialogueShot dialogueShot = (DialogueSlotManager.previewShots != null) ? DialogueSlotManager.previewShots.Find((DialogueShot s) => s.GroupID == groupID) : null;
		if (dialogueShot == null)
		{
			return null;
		}
		return dialogueShot.Slots;
	}

	// Token: 0x0600145D RID: 5213 RVA: 0x0007ABBC File Offset: 0x00078DBC
	private static DialogueSaveFrame SaveFrame(DialogueFrame frame, DialogueFrame stored, List<SlotPosition> shot, out string error)
	{
		error = null;
		DialogueFrameAction[] source = frame.FrameActions ?? new DialogueFrameAction[0];
		DialogueFrameType frameType = frame.FrameType;
		if (frameType == DialogueFrameType.DialogOnly && string.IsNullOrEmpty(frame.CutsceneName) && stored != null && stored.IsCinematic && string.IsNullOrEmpty(stored.CutsceneName))
		{
			frameType = stored.FrameType;
		}
		DialogueSaveFrame dialogueSaveFrame = new DialogueSaveFrame();
		dialogueSaveFrame.ID = frame.ID;
		dialogueSaveFrame.DialogueText = (frame.DialogueText ?? "");
		dialogueSaveFrame.DialogueName = (frame.DialogueName ?? "");
		dialogueSaveFrame.DialogueTitle = frame.DialogueTitle;
		dialogueSaveFrame.CutsceneName = (string.IsNullOrEmpty(frame.CutsceneName) ? null : frame.CutsceneName);
		dialogueSaveFrame.FrameType = (int)frameType;
		dialogueSaveFrame.StopMixedCutscenes = frame.StopMixedCutscenes;
		dialogueSaveFrame.alignment = frame.alignment;
		dialogueSaveFrame.CameraShakeIntensity = frame.CameraShakeIntensity;
		dialogueSaveFrame.CameraShakeDuration = frame.CameraShakeDuration;
		dialogueSaveFrame.dialogueScenePosition = frame.dialogueScenePosition;
		dialogueSaveFrame.dialogueSceneRotation = frame.dialogueSceneRotation;
		dialogueSaveFrame.FadeHoldAfterEndTime = frame.FadeHoldAfterEndTime;
		dialogueSaveFrame.FadeInAfterEndTime = frame.FadeInAfterEndTime;
		dialogueSaveFrame.HideBubble = frame.HideBubble;
		dialogueSaveFrame.BubblePosition = frame.BubblePosition;
		dialogueSaveFrame.BubbleStyle = frame.BubbleStyle;
		dialogueSaveFrame.TextAlignment = frame.TextAlignment;
		dialogueSaveFrame.TextTyper = frame.TextTyper;
		dialogueSaveFrame.TyperSpeed = frame.TyperSpeed;
		dialogueSaveFrame.TimedFrame = frame.timedFrame;
		dialogueSaveFrame.FrameTime = frame.frameTime;
		dialogueSaveFrame.FadeType = (int)frame.dialogueFadeType;
		dialogueSaveFrame.FadeDuration = frame.fadeDuration;
		dialogueSaveFrame.FadeInColor = DialogueSlotManager.Hex(frame.fadeInColor);
		dialogueSaveFrame.FadeOutColor = DialogueSlotManager.Hex(frame.fadeOutColor);
		dialogueSaveFrame.FadeTextInFront = frame.FadeTextInFront;
		dialogueSaveFrame.NextFrameID = frame.NextFrameID;
		dialogueSaveFrame.OrbitSpeed = frame.OrbitSpeed;
		dialogueSaveFrame.OrbitTarget = frame.OrbitTarget;
		dialogueSaveFrame.OrbitOffsetX = DialogueSlotManager.X(frame.OrbitOffset);
		dialogueSaveFrame.OrbitOffsetY = DialogueSlotManager.Y(frame.OrbitOffset);
		dialogueSaveFrame.OrbitOffsetZ = DialogueSlotManager.Z(frame.OrbitOffset);
		dialogueSaveFrame.LerpShot = frame.LerpShot;
		dialogueSaveFrame.LerpPositions = frame.LerpPositions;
		dialogueSaveFrame.LerpTime = frame.LerpTime;
		dialogueSaveFrame.LerpEasing = frame.LerpEasing;
		dialogueSaveFrame.CameraLayers = frame.CameraLayers;
		dialogueSaveFrame.ShotGroupID = frame.ShotGroupID;
		dialogueSaveFrame.Offsets = new List<DialogueSaveOffset>();
		dialogueSaveFrame.Actions = source.Select(new Func<DialogueFrameAction, DialogueSaveAction>(DialogueSlotManager.SaveAction)).ToList<DialogueSaveAction>();
		dialogueSaveFrame.Choices = (from c in frame.Choices ?? new DialogueChoice[0]
		select new DialogueSaveChoice
		{
			ChoiceText = (c.Text ?? ""),
			NextFrameID = c.NextFrameID,
			ChoiceAction = c.Action,
			SkipCompleteAction = c.SkipCompleteAction,
			Requirements = c.Requirements,
			ShowWhenLocked = c.ShowWhenLocked,
			LockedText = c.LockedText
		}).ToList<DialogueSaveChoice>();
		DialogueSaveFrame dialogueSaveFrame2 = dialogueSaveFrame;
		List<SlotPosition> list = frame.SlotData ?? new List<SlotPosition>();
		bool flag = shot == null;
		using (List<SlotPosition>.Enumerator enumerator = list.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				SlotPosition s = enumerator.Current;
				if (flag)
				{
					break;
				}
				SlotPosition slotPosition = shot.Find((SlotPosition x) => x.SlotID == s.SlotID);
				flag = (slotPosition == null || (s.SlotID == 0 && (DialogueSlotManager.Moved(s, slotPosition) || Mathf.Abs(s.FOV - slotPosition.FOV) > 0.01f)));
			}
		}
		using (List<SlotPosition>.Enumerator enumerator = list.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				SlotPosition s = enumerator.Current;
				if (s.SlotID == 0)
				{
					if (s.OwnOffset)
					{
						dialogueSaveFrame2.Offsets.Add(new DialogueSaveOffset
						{
							SlotID = 0,
							OffsetPositionX = DialogueSlotManager.X(s.OffsetPosition),
							OffsetPositionY = DialogueSlotManager.Y(s.OffsetPosition),
							OffsetPositionZ = DialogueSlotManager.Z(s.OffsetPosition),
							OffsetRotationX = DialogueSlotManager.X(s.OffsetRotation),
							OffsetRotationY = DialogueSlotManager.Y(s.OffsetRotation),
							OffsetRotationZ = DialogueSlotManager.Z(s.OffsetRotation),
							Scale = 1f
						});
					}
				}
				else
				{
					Vector3 vector = DialogueSlotManager.V(s.OffsetPosition);
					Vector3 vector2 = DialogueSlotManager.V(s.OffsetRotation);
					bool flag2 = s.OwnOffset;
					SlotPosition slotPosition2 = flag ? null : shot.Find((SlotPosition x) => x.SlotID == s.SlotID);
					if (slotPosition2 != null && DialogueSlotManager.Moved(s, slotPosition2))
					{
						Quaternion rotation = Quaternion.Euler(DialogueSlotManager.V(slotPosition2.Rotation));
						Quaternion quaternion = Quaternion.Euler(DialogueSlotManager.V(s.Rotation));
						vector = Quaternion.Inverse(rotation) * (DialogueSlotManager.V(s.Position) + quaternion * vector - DialogueSlotManager.V(slotPosition2.Position));
						vector2 = (Quaternion.Inverse(rotation) * quaternion * Quaternion.Euler(vector2)).eulerAngles;
						flag2 = true;
					}
					if (flag2 || s.Hidden)
					{
						dialogueSaveFrame2.Offsets.Add(new DialogueSaveOffset
						{
							SlotID = s.SlotID,
							OffsetPositionX = vector.x,
							OffsetPositionY = vector.y,
							OffsetPositionZ = vector.z,
							OffsetRotationX = vector2.x,
							OffsetRotationY = vector2.y,
							OffsetRotationZ = vector2.z,
							Scale = s.Scale,
							Hidden = s.Hidden
						});
					}
				}
			}
		}
		if (flag)
		{
			dialogueSaveFrame2.ShotSlots = (from s in list
			select new DialogueSaveShotSlot
			{
				SlotID = s.SlotID,
				PositionX = DialogueSlotManager.X(s.Position),
				PositionY = DialogueSlotManager.Y(s.Position),
				PositionZ = DialogueSlotManager.Z(s.Position),
				RotationX = DialogueSlotManager.X(s.Rotation),
				RotationY = DialogueSlotManager.Y(s.Rotation),
				RotationZ = DialogueSlotManager.Z(s.Rotation),
				FOV = s.FOV
			}).ToList<DialogueSaveShotSlot>();
		}
		return dialogueSaveFrame2;
	}

	// Token: 0x0600145E RID: 5214 RVA: 0x0007B25C File Offset: 0x0007945C
	private static DialogueSaveAction SaveAction(DialogueFrameAction a)
	{
		DialogueFrameTransition dialogueFrameTransition = DialogueSlotManager.HasMove(a) ? a.TransitionData : null;
		DialogueSaveAction dialogueSaveAction = new DialogueSaveAction();
		dialogueSaveAction.SlotID = a.SlotID;
		dialogueSaveAction.Eyes = DialogueSlotManager.Floats(a.Eyes);
		dialogueSaveAction.Mouth = DialogueSlotManager.Floats(a.Mouth);
		dialogueSaveAction.AnimationState = (a.AnimationState ?? "");
		dialogueSaveAction.UsesWeaponOverride = a.UsesWeaponOverride;
		dialogueSaveAction.AudioClip = (a.AudioClip ?? "");
		dialogueSaveAction.AudioVolume = a.AudioVolume;
		dialogueSaveAction.AudioDelay = a.AudioDelay;
		dialogueSaveAction.AudioPan = a.AudioPan;
		dialogueSaveAction.AnimationBlendTime = a.AnimationBlendTime;
		dialogueSaveAction.TriggerTime = a.TriggerTime;
		dialogueSaveAction.ActionData = (string.IsNullOrEmpty(a.ActionData) ? null : a.ActionData);
		dialogueSaveAction.TransitionID = ((dialogueFrameTransition != null && a.TransitionID > 0) ? a.TransitionID : 0);
		DialogueSaveMove move;
		if (dialogueFrameTransition != null)
		{
			DialogueSaveMove dialogueSaveMove = new DialogueSaveMove();
			dialogueSaveMove.PositionX = DialogueSlotManager.X(dialogueFrameTransition.Position);
			dialogueSaveMove.PositionY = DialogueSlotManager.Y(dialogueFrameTransition.Position);
			dialogueSaveMove.PositionZ = DialogueSlotManager.Z(dialogueFrameTransition.Position);
			dialogueSaveMove.RotationX = DialogueSlotManager.X(dialogueFrameTransition.Rotation);
			dialogueSaveMove.RotationY = DialogueSlotManager.Y(dialogueFrameTransition.Rotation);
			dialogueSaveMove.RotationZ = DialogueSlotManager.Z(dialogueFrameTransition.Rotation);
			dialogueSaveMove.TransitionTime = dialogueFrameTransition.TransitionTime;
			dialogueSaveMove.Delay = dialogueFrameTransition.Delay;
			dialogueSaveMove.EasingType = dialogueFrameTransition.Easing;
			dialogueSaveMove.FOV = dialogueFrameTransition.FOV;
			dialogueSaveMove.Space = dialogueFrameTransition.Space;
			move = dialogueSaveMove;
			dialogueSaveMove.Grounded = dialogueFrameTransition.Grounded;
		}
		else
		{
			move = null;
		}
		dialogueSaveAction.Move = move;
		return dialogueSaveAction;
	}

	// Token: 0x0600145F RID: 5215 RVA: 0x0007B41C File Offset: 0x0007961C
	private static bool Moved(SlotPosition s, SlotPosition shot)
	{
		return (DialogueSlotManager.V(s.Position) - DialogueSlotManager.V(shot.Position)).sqrMagnitude > 1E-06f || Quaternion.Angle(Quaternion.Euler(DialogueSlotManager.V(s.Rotation)), Quaternion.Euler(DialogueSlotManager.V(shot.Rotation))) > 0.01f;
	}

	// Token: 0x06001460 RID: 5216 RVA: 0x0007B484 File Offset: 0x00079684
	private static string Floats(float[] values)
	{
		if (values != null && values.Length != 0)
		{
			if (!values.Any((float v) => v < 0f))
			{
				return string.Join(",", from v in values
				select v.ToString("0.###", CultureInfo.InvariantCulture));
			}
		}
		return "";
	}

	// Token: 0x06001461 RID: 5217 RVA: 0x0007B4F4 File Offset: 0x000796F4
	private static string Hex(Color c)
	{
		if (c == default(Color))
		{
			return null;
		}
		return "#" + ((c.a >= 0.999f) ? ColorUtility.ToHtmlStringRGB(c) : ColorUtility.ToHtmlStringRGBA(c));
	}

	// Token: 0x06001462 RID: 5218 RVA: 0x0007B539 File Offset: 0x00079739
	private static Vector3 V(ComVector3 v)
	{
		if (v == null)
		{
			return Vector3.zero;
		}
		return new Vector3(v.x, v.y, v.z);
	}

	// Token: 0x06001463 RID: 5219 RVA: 0x0007B55B File Offset: 0x0007975B
	private static float X(ComVector3 v)
	{
		if (v == null)
		{
			return 0f;
		}
		return v.x;
	}

	// Token: 0x06001464 RID: 5220 RVA: 0x0007B56C File Offset: 0x0007976C
	private static float Y(ComVector3 v)
	{
		if (v == null)
		{
			return 0f;
		}
		return v.y;
	}

	// Token: 0x06001465 RID: 5221 RVA: 0x0007B57D File Offset: 0x0007977D
	private static float Z(ComVector3 v)
	{
		if (v == null)
		{
			return 0f;
		}
		return v.z;
	}

	// Token: 0x17000291 RID: 657
	// (get) Token: 0x06001466 RID: 5222 RVA: 0x0007B58E File Offset: 0x0007978E
	// (set) Token: 0x06001467 RID: 5223 RVA: 0x0007B596 File Offset: 0x00079796
	public bool Inprogress
	{
		get
		{
			return this.inprogress;
		}
		private set
		{
			this.inprogress = value;
		}
	}

	// Token: 0x14000021 RID: 33
	// (add) Token: 0x06001468 RID: 5224 RVA: 0x0007B5A0 File Offset: 0x000797A0
	// (remove) Token: 0x06001469 RID: 5225 RVA: 0x0007B5D4 File Offset: 0x000797D4
	public static event Action Initialized;

	// Token: 0x14000022 RID: 34
	// (add) Token: 0x0600146A RID: 5226 RVA: 0x0007B608 File Offset: 0x00079808
	// (remove) Token: 0x0600146B RID: 5227 RVA: 0x0007B63C File Offset: 0x0007983C
	public static event Action Closed;

	// Token: 0x17000292 RID: 658
	// (get) Token: 0x0600146C RID: 5228 RVA: 0x0007B66F File Offset: 0x0007986F
	// (set) Token: 0x0600146D RID: 5229 RVA: 0x0007B67B File Offset: 0x0007987B
	private static string LoadErrorMsg
	{
		get
		{
			return DialogueSlotManager.Instance.loadErrorMsg;
		}
		set
		{
			DialogueSlotManager.Instance.loadErrorMsg = value;
		}
	}

	// Token: 0x17000293 RID: 659
	// (get) Token: 0x0600146E RID: 5230 RVA: 0x0007B688 File Offset: 0x00079888
	public static DialogueSlotManager Instance
	{
		get
		{
			if (DialogueSlotManager.mInstance == null)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load("DialogueSlots") as GameObject);
				gameObject.name = "DialogueSlots";
				DialogueSlotManager.mInstance = gameObject.GetComponent<DialogueSlotManager>();
			}
			return DialogueSlotManager.mInstance;
		}
	}

	// Token: 0x0600146F RID: 5231 RVA: 0x0007B6C5 File Offset: 0x000798C5
	private void Awake()
	{
		this._uicamera = UIManager.Instance.uiCamera;
		this._cameraMask = this._uicamera.cullingMask;
	}

	// Token: 0x06001470 RID: 5232 RVA: 0x0007B6E8 File Offset: 0x000798E8
	public void IncomingMessage(ResponseCommandDialog dComm)
	{
		if (this.DialogueID == -1)
		{
			return;
		}
		int num = -1;
		if (!int.TryParse(dComm.args[0], out num))
		{
			return;
		}
		if (num != this.DialogueID)
		{
			return;
		}
		if (this.isLoading)
		{
			return;
		}
		string a = dComm.args[1].ToLower();
		if (DialogueSlotManager.EditorMode)
		{
			if (a == "refresh" || a == "loadandrender")
			{
				this.PreviewRefetch(true);
			}
			return;
		}
		bool flag = false;
		if (!(a == "refresh"))
		{
			if (a == "loadandrender")
			{
				int skipToFrame = -1;
				if (dComm.args.Count >= 3 && int.TryParse(dComm.args[2], out skipToFrame))
				{
					DialogueSlotManager.Instance.SkipToFrame = skipToFrame;
					flag = true;
				}
			}
		}
		else
		{
			flag = true;
		}
		if (flag)
		{
			int dialogueID = this.DialogueID;
			Action callback = this.Callback;
			bool flag2 = this.skipCompleteAction;
			int skipToFrame2 = this.SkipToFrame;
			List<string> collection = new List<string>(this.choiceActions);
			DialogueSlotManager.Close(false);
			DialogueSlotManager.Show(dialogueID, callback, flag2, skipToFrame2);
			this.choiceActions.AddRange(collection);
		}
	}

	// Token: 0x06001471 RID: 5233 RVA: 0x0007B805 File Offset: 0x00079A05
	private void OnDestroy()
	{
		DialogueSlotManager.mInstance = null;
	}

	// Token: 0x06001472 RID: 5234 RVA: 0x0007B810 File Offset: 0x00079A10
	public static void Show(int id, Action Callback = null, bool skipCompleteAction = false, int skipTo = 0)
	{
		if (id <= 0)
		{
			return;
		}
		if (DialogueSlotManager.Instance.inprogress)
		{
			return;
		}
		DialogueSlotManager.Instance.DialogueID = id;
		DialogueSlotManager.Instance.isLoading = true;
		DialogueSlotManager.Instance.inprogress = true;
		DialogueSlotManager.Instance.SkipToFrame = skipTo;
		DialogueSlotManager.Instance.Callback = Callback;
		DialogueSlotManager.Instance.skipCompleteAction = skipCompleteAction;
		DialogueSlotManager.Instance.choiceActions.Clear();
		DialogueSlotManager.Instance.timeout = true;
		DialogueSlotManager.Instance.loadFailed = false;
		DialogueSlotManager.Instance.Load(id);
	}

	// Token: 0x06001473 RID: 5235 RVA: 0x0007B8A4 File Offset: 0x00079AA4
	public static void Show(string cutscenename, Action Callback = null)
	{
		if (DialogueSlotManager.Instance.inprogress)
		{
			return;
		}
		DialogueSlotManager.Instance.DialogueID = -1;
		DialogueSlotManager.Instance.SkipToFrame = 0;
		DialogueSlotManager.Instance.skipCompleteAction = false;
		DialogueSlotManager.Instance.timeout = true;
		DialogueSlotManager.Instance.loadFailed = false;
		DialogueSlotManager.Instance.inprogress = true;
		DialogueSlotManager.Instance.Callback = Callback;
		DialogueSlotManager.Instance.Load(cutscenename);
	}

	// Token: 0x06001474 RID: 5236 RVA: 0x0007B918 File Offset: 0x00079B18
	public static void Close(bool reload = false)
	{
		if (DialogueSlotManager.Instance != null)
		{
			if (reload)
			{
				DialogueSlotManager.ReloadID = DialogueSlotManager.Instance.DialogueID;
				DialogueSlotManager.ReloadFrame = DialogueSlotManager.Instance.curFrame;
				DialogueSlotManager.Instance.inprogress = false;
			}
			DialogueSlotManager.Instance.Clear();
		}
	}

	// Token: 0x06001475 RID: 5237 RVA: 0x0007B968 File Offset: 0x00079B68
	private void CommonInit()
	{
		Game.Instance.IsUIVisible = true;
		if (DialogueSlotManager.Initialized != null)
		{
			DialogueSlotManager.Initialized();
		}
	}

	// Token: 0x06001476 RID: 5238 RVA: 0x0007B986 File Offset: 0x00079B86
	private void Load(int id)
	{
		this.loadRoutine = base.StartCoroutine(this.LoadCoroutine(id));
	}

	// Token: 0x06001477 RID: 5239 RVA: 0x0007B99B File Offset: 0x00079B9B
	public static bool HasLoadError()
	{
		return DialogueSlotManager.LoadErrorMsg != null;
	}

	// Token: 0x06001478 RID: 5240 RVA: 0x0007B9A7 File Offset: 0x00079BA7
	public static void ShowLoadErrorMsg()
	{
		MessageBox.Show("Load Error!", DialogueSlotManager.LoadErrorMsg, null);
	}

	// Token: 0x06001479 RID: 5241 RVA: 0x0007B9B9 File Offset: 0x00079BB9
	public static bool HasPreloadedDialog()
	{
		return !DialogueSlotManager.HasLoadError() && (DialogueSlotManager.Instance.isPreLoaded && DialogueSlotManager.Instance.DialogueID > 0);
	}

	// Token: 0x0600147A RID: 5242 RVA: 0x0007B9E0 File Offset: 0x00079BE0
	public static bool LateShow(Action onComplete)
	{
		DialogueSlotManager.Instance.inprogress = true;
		DialogueSlotManager.Instance.Callback = onComplete;
		DialogueSlotManager.Instance.CommonInit();
		DialogueSlotManager.Instance.StartCoroutine("RunDialogue");
		return true;
	}

	// Token: 0x0600147B RID: 5243 RVA: 0x0007BA13 File Offset: 0x00079C13
	public IEnumerator PreLoad(int id, Action onLoad = null)
	{
		if (id <= 0)
		{
			yield break;
		}
		if (this.inprogress)
		{
			yield break;
		}
		this.DialogueID = id;
		this.isLoading = true;
		this.inprogress = true;
		this.SkipToFrame = 0;
		this.Callback = null;
		this.skipCompleteAction = false;
		this.timeout = false;
		this.loadFailed = false;
		this.isPreLoaded = true;
		yield return this.GetDialogData(id);
		if (this.loadFailed)
		{
			this.Clear();
			yield break;
		}
		yield return this.loadBackground(this.dialogueOutline.BackgroundImage);
		yield return base.StartCoroutine("RunLoader");
		if (DialogueSlotManager.HasLoadError())
		{
			string text = DialogueSlotManager.LoadErrorMsg;
			this.Clear();
			DialogueSlotManager.LoadErrorMsg = text;
			this.ReleaseCallback();
			yield break;
		}
		if (this.loadFailed)
		{
			this.Clear();
		}
		yield break;
	}

	// Token: 0x0600147C RID: 5244 RVA: 0x0007BA29 File Offset: 0x00079C29
	private IEnumerator LoadCoroutine(int id)
	{
		this.CommonInit();
		LoaderScreenie.Show("Loading Cutscene");
		if (DialogueSlotManager.EditorMode && this.previewReloadOutline != null)
		{
			this.dialogueOutline = this.previewReloadOutline;
			this.previewReloadOutline = null;
		}
		else
		{
			yield return this.GetDialogData(id);
		}
		if (this.loadFailed)
		{
			this.FailLoad();
			yield break;
		}
		if (DialogueSlotManager.EditorMode)
		{
			this.previewLoadKey = DialogueSlotManager.PreviewLoadKey(this.dialogueOutline);
			this.KeepLoadedCharacters();
		}
		yield return this.loadBackground(this.dialogueOutline.BackgroundImage);
		yield return base.StartCoroutine("RunLoader");
		if (this.HandleRunLoaderFailure())
		{
			yield break;
		}
		yield return base.StartCoroutine("RunDialogue");
		yield break;
	}

	// Token: 0x0600147D RID: 5245 RVA: 0x0007BA3F File Offset: 0x00079C3F
	private void Load(string cutscenename)
	{
		this.loadRoutine = base.StartCoroutine(this.LoadCoroutine(cutscenename));
	}

	// Token: 0x0600147E RID: 5246 RVA: 0x0007BA54 File Offset: 0x00079C54
	private IEnumerator LoadCoroutine(string cutscenename)
	{
		this.CommonInit();
		LoaderScreenie.Show("Loading Cinematic");
		this.CreateDialogueData(cutscenename);
		yield return base.StartCoroutine("RunLoader");
		if (this.HandleRunLoaderFailure())
		{
			yield break;
		}
		yield return base.StartCoroutine("RunDialogue");
		yield break;
	}

	// Token: 0x0600147F RID: 5247 RVA: 0x0007BA6C File Offset: 0x00079C6C
	private bool HandleRunLoaderFailure()
	{
		if (DialogueSlotManager.HasLoadError())
		{
			string message = DialogueSlotManager.LoadErrorMsg;
			this.Clear();
			MessageBox.Show("Load Error!", message, null);
			this.ReleaseCallback();
			return true;
		}
		if (this.loadFailed)
		{
			this.FailLoad();
			return true;
		}
		return false;
	}

	// Token: 0x06001480 RID: 5248 RVA: 0x0007BAB1 File Offset: 0x00079CB1
	private void FailLoad()
	{
		this.Clear();
		this.ReleaseCallback();
	}

	// Token: 0x06001481 RID: 5249 RVA: 0x0007BABF File Offset: 0x00079CBF
	private void ReleaseCallback()
	{
		Action callback = this.Callback;
		this.Callback = null;
		if (callback == null)
		{
			return;
		}
		callback();
	}

	// Token: 0x06001482 RID: 5250 RVA: 0x0007BAD8 File Offset: 0x00079CD8
	private IEnumerator GetDialogData(int id)
	{
		DialogueSlotManager.<GetDialogData>d__418 <GetDialogData>d__ = new DialogueSlotManager.<GetDialogData>d__418(0);
		<GetDialogData>d__.<>4__this = this;
		<GetDialogData>d__.id = id;
		return <GetDialogData>d__;
	}

	// Token: 0x06001483 RID: 5251 RVA: 0x0007BAF0 File Offset: 0x00079CF0
	private void CreateDialogueData(string cname)
	{
		this.dialogueOutline = new DialogueOutline
		{
			BackgroundImage = string.Empty,
			ID = -1,
			LightingType = DialogueLightingType.Scene
		};
		this.dialogueOutline.Characters = new List<DialogueCharacter>();
		this.dialogueOutline.FrameCollection = new DialogueFrame[]
		{
			new DialogueFrame
			{
				ID = -1,
				CutsceneName = cname,
				DialogueName = string.Empty,
				DialogueText = string.Empty,
				FrameActions = new DialogueFrameAction[0],
				FrameType = DialogueFrameType.CinematicOnly
			}
		};
	}

	// Token: 0x06001484 RID: 5252 RVA: 0x0007BB81 File Offset: 0x00079D81
	private IEnumerator StartTimeout()
	{
		yield return new WaitForSeconds(15f);
		ErrorReporting.Instance.ReportError("Dialogue/Cutscene Timed Out", "Dialogue/Cutscene timed Out", "Dialogue ID: " + this.DialogueID.ToString(), null, "", null, false, null, MessageBoxWithDetails.Type.Status);
		MessageBox.Show("Error", "This operation timed out.", null);
		this.FailLoad();
		yield break;
	}

	// Token: 0x06001485 RID: 5253 RVA: 0x0007BB90 File Offset: 0x00079D90
	private IEnumerator RunLoader()
	{
		DialogueSlotManager.LoadErrorMsg = null;
		if (this.dialogueOutline.FrameCollection == null || this.dialogueOutline.FrameCollection.Length == 0)
		{
			DialogueSlotManager.LoadErrorMsg = "Dialog has no frames!";
			yield break;
		}
		foreach (DialogueFrame dialogueFrame in this.dialogueOutline.FrameCollection)
		{
			if (dialogueFrame.IsCinematic && string.IsNullOrEmpty(dialogueFrame.CutsceneName))
			{
				Debug.LogWarning(string.Concat(new string[]
				{
					"Dialogue ",
					this.dialogueOutline.ID.ToString(),
					" frame ",
					dialogueFrame.ID.ToString(),
					" is flagged as ",
					dialogueFrame.FrameType.ToString(),
					" but has no cinematic name; showing it as a dialogue frame."
				}));
				dialogueFrame.FrameType = DialogueFrameType.DialogOnly;
			}
		}
		foreach (string text in from p in this.dialogueOutline.FrameCollection
		where p.IsCinematic
		select p.CutsceneName)
		{
			CutsceneCinema cutsceneCinema = CutsceneCinema.FindByName(text);
			if (cutsceneCinema == null)
			{
				DialogueSlotManager.LoadErrorMsg = "Cinematic '" + text + "' not found in the map.";
				yield break;
			}
			this.dialogueOutline.Characters.AddRange(cutsceneCinema.AllCharacters.GroupBy((DialogueCharacter p) => p.OffsetY).Select((IGrouping<float, DialogueCharacter> grp) => grp.First<DialogueCharacter>()));
			CutsceneCinema cutsceneCinema2 = cutsceneCinema;
			cutsceneCinema2.CinematicComplete = (Action)Delegate.Combine(cutsceneCinema2.CinematicComplete, new Action(this.OnCinematicComplete));
			this.cinematicMap[text] = cutsceneCinema;
			this.cinematicCharMap[text] = new List<GameObject>();
		}
		if (this.timeout)
		{
			base.StartCoroutine("StartTimeout");
		}
		yield return this.LoadCharacters(this.dialogueOutline.Characters);
		if (this.loadFailed)
		{
			yield break;
		}
		foreach (CutsceneCinema cutsceneCinema3 in this.cinematicMap.Values)
		{
			cutsceneCinema3.PrepareCutscene();
		}
		DialogueFrame[] frameCollection2 = this.dialogueOutline.FrameCollection;
		int num = (this.SkipToFrame > 0 && this.SkipToFrame < frameCollection2.Length) ? this.SkipToFrame : 0;
		if (frameCollection2[num].IsCinematic && this.cinematicMap.ContainsKey(frameCollection2[num].CutsceneName))
		{
			yield return this.cinematicMap[frameCollection2[num].CutsceneName].WarmUp(this.cinematicCharMap[frameCollection2[num].CutsceneName]);
		}
		yield break;
	}

	// Token: 0x06001486 RID: 5254 RVA: 0x0007BB9F File Offset: 0x00079D9F
	private IEnumerator RunDialogue()
	{
		int skipLocal = this.SkipToFrame;
		this.SkipToFrame = 0;
		if (skipLocal < 0 || skipLocal >= this.dialogueOutline.FrameCollection.Length)
		{
			skipLocal = 0;
		}
		base.StopCoroutine("StartTimeout");
		this.DisableCams();
		yield return this.LoadSoundTrack();
		DialogueFrame frame = this.dialogueOutline.FrameCollection[skipLocal];
		DialogueOverlay.Init(this);
		UIPanel fadePanel = DialogueOverlay.mInstance.DialogueFadePanel;
		if (frame.dialogueFadeType == DialogueFadeType.None)
		{
			fadePanel.alpha = 0f;
		}
		else if (frame.dialogueFadeType == DialogueFadeType.FadeIn || frame.dialogueFadeType == DialogueFadeType.Both)
		{
			fadePanel.alpha = 1f;
		}
		this.isLoading = false;
		Entities entities = Entities.Instance;
		this.SlotManager.SetPosition(this.dialogueOutline.SceneType, 0, 0f);
		this.shownSceneType = this.dialogueOutline.SceneType;
		this.shownBackground = this.dialogueOutline.BackgroundImage;
		this.CamSlot.InitLighting((DialogueCameraSlot.LightingType)this.dialogueOutline.LightingType);
		this.BeginCameraFX();
		LoaderScreenie.Close();
		Loader.close();
		if (DialogueSlotManager.EditorMode)
		{
			yield return this.PreviewLoop(skipLocal);
			yield break;
		}
		string runningCinematic = null;
		this.lastFrameDialogOnly = false;
		this.curFrame = skipLocal;
		while (this.curFrame < this.dialogueOutline.FrameCollection.Length)
		{
			frame = this.dialogueOutline.FrameCollection[this.curFrame];
			this.currentFrame = frame;
			this.CamSlot.StopMove();
			this.SlotManager.StopMoves();
			this.StopActionTimers();
			this.ReleaseLooks();
			this.StopMarkerJump();
			this.CamSlot.StopOrbit();
			this.StopLerp();
			bool flag = frame.FrameType == DialogueFrameType.DialogOnly && this.lastFrameDialogOnly && frame.LerpTime > 0f && (frame.LerpShot || frame.LerpPositions);
			if (flag)
			{
				this.CaptureLerpStart();
			}
			this.lerpShotEnd = (this.lerpSlotsEnd = 0f);
			this.nextframe = false;
			this.skipRequested = false;
			this.skipToIndex = -1;
			this.pickedChoice = null;
			if (this.dialogueOutline.SceneType == DialogueSceneType.Scene)
			{
				this.SlotManager.SetPosition(this.dialogueOutline.SceneType, frame.dialogueScenePosition, frame.dialogueSceneRotation);
			}
			if (frame.dialogueFadeType == DialogueFadeType.None || frame.IsCinematic)
			{
				fadePanel.alpha = 0f;
			}
			else if (frame.dialogueFadeType == DialogueFadeType.FadeIn || frame.dialogueFadeType == DialogueFadeType.Both)
			{
				fadePanel.alpha = 1f;
			}
			DialogueOverlay.SetFadeTextInFront(frame.FadeTextInFront && !frame.IsCinematic);
			DialogueOverlay.Show((int)frame.FrameType);
			this.CamSlot.ActiveCam.gameObject.SetActive(frame.FrameType == DialogueFrameType.DialogOnly);
			this.ApplyCameraLayers(frame);
			if (frame.IsDialog)
			{
				DialogueOverlay.SetText(DialogueSlotManager.ScrubDialogue(frame.DialogueName), DialogueSlotManager.ScrubDialogue(frame.DialogueText), (int)frame.FrameType, frame.alignment, DialogueSlotManager.ScrubDialogue(frame.DialogueTitle));
				bool hideAll = string.IsNullOrEmpty(frame.DialogueName) && string.IsNullOrEmpty(frame.DialogueText) && string.IsNullOrEmpty(frame.DialogueTitle);
				DialogueOverlay.SetLayout(frame.HideBubble, hideAll, frame.BubblePosition, frame.TextAlignment);
				DialogueOverlay.SetStyle(frame.BubbleStyle, frame.HideBubble);
				DialogueOverlay.SetTyper(frame.TextTyper, frame.TyperSpeed);
			}
			this.ShowChoices(frame, entities);
			if (frame.FrameType == DialogueFrameType.DialogOnly)
			{
				this.SlotManager.InitSlots(frame.SlotData, this.CamSlot.ActiveCam.gameObject);
				this.SlotManager.ResetSlotsToIdle();
				if (flag)
				{
					this.StartLerp(frame);
				}
				this.RunStartActions(frame, flag);
				if (frame.OrbitSpeed != 0f || frame.OrbitTarget > 0)
				{
					this.StartOrbit(frame);
				}
				Loader.close();
				if (frame.dialogueFadeType == DialogueFadeType.FadeIn || frame.dialogueFadeType == DialogueFadeType.Both)
				{
					yield return base.StartCoroutine(this.DialogueFade(frame.fadeDuration, DialogueFadeType.FadeIn, frame.fadeInColor));
				}
				else if (frame.dialogueFadeType == DialogueFadeType.Hold)
				{
					yield return base.StartCoroutine(this.DialogueHold(frame));
				}
				if (frame.CameraShakeIntensity > 0f && frame.CameraShakeDuration > 0f)
				{
					this.CamSlot.StartShake(frame.CameraShakeIntensity, frame.CameraShakeDuration);
				}
				else
				{
					this.CamSlot.StopShake();
				}
			}
			else if (runningCinematic != frame.CutsceneName)
			{
				this.cinematicCharMap[frame.CutsceneName].ForEach(delegate(GameObject p)
				{
					p.SetActive(true);
				});
				Loader.close();
				this.cinematicMap[frame.CutsceneName].PlayCutscene(frame.FrameType == DialogueFrameType.Mixed);
				runningCinematic = frame.CutsceneName;
			}
			float elapsedFrameTime = frame.frameTime;
			while (!this.nextframe)
			{
				if (frame.timedFrame && !this.choicesShown)
				{
					if (elapsedFrameTime > 0f)
					{
						elapsedFrameTime -= Time.deltaTime;
					}
					else
					{
						this.nextframe = true;
					}
				}
				yield return null;
			}
			DialogueOverlay.SetChoices(null, null, null);
			this.choicesShown = false;
			int nextIndex;
			if (this.skipRequested && this.skipToIndex >= 0)
			{
				nextIndex = this.skipToIndex;
			}
			else if (this.pickedChoice != null)
			{
				nextIndex = this.ResolveNext(this.curFrame, this.pickedChoice.NextFrameID);
			}
			else
			{
				nextIndex = this.ResolveNext(this.curFrame, frame.NextFrameID);
			}
			if (frame.IsCinematic)
			{
				DialogueFrame dialogueFrame = (nextIndex < this.dialogueOutline.FrameCollection.Length) ? this.dialogueOutline.FrameCollection[nextIndex] : null;
				if (frame.FrameType != DialogueFrameType.Mixed || frame.StopMixedCutscenes || dialogueFrame == null || dialogueFrame.FrameType != DialogueFrameType.Mixed || !(dialogueFrame.CutsceneName == frame.CutsceneName))
				{
					this.cinematicMap[frame.CutsceneName].StopCutscene();
					this.cinematicCharMap[frame.CutsceneName].ForEach(delegate(GameObject p)
					{
						p.SetActive(false);
					});
					runningCinematic = null;
				}
			}
			if (frame.FrameType == DialogueFrameType.DialogOnly && (frame.dialogueFadeType == DialogueFadeType.FadeOut || frame.dialogueFadeType == DialogueFadeType.Both))
			{
				yield return base.StartCoroutine(this.DialogueFade(frame.fadeDuration, DialogueFadeType.FadeOut, frame.fadeOutColor));
			}
			this.lastFrameDialogOnly = (frame.FrameType == DialogueFrameType.DialogOnly);
			this.curFrame = nextIndex;
		}
		this.endSoundTrackID = this.dialogueOutline.EndSoundTrackID;
		this.Clear();
		this.OnCompleteCallback();
		yield break;
	}

	// Token: 0x06001487 RID: 5255 RVA: 0x0007BBAE File Offset: 0x00079DAE
	private IEnumerator DialogueHold(DialogueFrame frame)
	{
		UIPanel fadePanel = DialogueOverlay.mInstance.DialogueFadePanel;
		Color color = DialogueOverlay.OverlayColor(frame.fadeInColor);
		fadePanel.GetComponentInChildren<UISprite>().SetColorNoAlpha(color);
		float from = fadePanel.alpha;
		float time = frame.fadeDuration;
		if (time > 0f && Mathf.Abs(from - color.a) > 0.001f)
		{
			float t = 0f;
			while (t < time)
			{
				if (this.nextframe)
				{
					if (!this.skipRequested)
					{
						this.nextframe = false;
						break;
					}
					break;
				}
				else
				{
					fadePanel.alpha = Mathf.Lerp(from, color.a, t / time);
					yield return null;
					t += Time.deltaTime;
				}
			}
		}
		fadePanel.alpha = color.a;
		yield break;
	}

	// Token: 0x06001488 RID: 5256 RVA: 0x0007BBC4 File Offset: 0x00079DC4
	private IEnumerator DialogueFade(float time, DialogueFadeType dialogueFadeType, Color color)
	{
		float curtime = time;
		UIPanel fadePanel = DialogueOverlay.mInstance.DialogueFadePanel;
		fadePanel.GetComponentInChildren<UISprite>().SetColorNoAlpha(color);
		while (curtime > 0f)
		{
			if (dialogueFadeType == DialogueFadeType.FadeIn && this.nextframe)
			{
				if (!this.skipRequested)
				{
					this.nextframe = false;
					break;
				}
				break;
			}
			else
			{
				curtime -= Time.deltaTime;
				float num = curtime / time;
				if (dialogueFadeType == DialogueFadeType.FadeIn)
				{
					fadePanel.alpha = num;
				}
				else if (dialogueFadeType == DialogueFadeType.FadeOut)
				{
					fadePanel.alpha = 1f - num;
				}
				yield return null;
			}
		}
		if (dialogueFadeType == DialogueFadeType.FadeIn)
		{
			fadePanel.alpha = 0f;
		}
		else if (dialogueFadeType == DialogueFadeType.FadeOut)
		{
			fadePanel.alpha = 1f;
		}
		yield break;
	}

	// Token: 0x06001489 RID: 5257 RVA: 0x0007BBE8 File Offset: 0x00079DE8
	private void CaptureLerpStart()
	{
		Transform activeCam = this.CamSlot.ActiveCam;
		Camera camera = (activeCam != null) ? activeCam.GetComponent<Camera>() : null;
		if (activeCam != null)
		{
			this.lerpCamPos = activeCam.position;
			this.lerpCamRot = activeCam.rotation;
			this.lerpCamFov = ((camera != null) ? camera.fieldOfView : 60f);
		}
		this.lerpSlotStart.Clear();
		for (int i = 1; i < this.SlotManager.SlotCount; i++)
		{
			Transform slot = this.SlotManager.GetSlot(i);
			if (slot != null)
			{
				this.lerpSlotStart[i] = new Pose(slot.position, slot.rotation);
			}
		}
	}

	// Token: 0x0600148A RID: 5258 RVA: 0x0007BCA8 File Offset: 0x00079EA8
	private void StartLerp(DialogueFrame frame)
	{
		this.StopLerp();
		this.lerpRoutine = base.StartCoroutine(this.LerpIntoFrame(frame));
		if (frame.LerpShot)
		{
			this.lerpShotEnd = Time.time + frame.LerpTime;
		}
		if (frame.LerpPositions)
		{
			this.lerpSlotsEnd = Time.time + frame.LerpTime;
		}
	}

	// Token: 0x0600148B RID: 5259 RVA: 0x0007BD02 File Offset: 0x00079F02
	private IEnumerator LerpIntoFrame(DialogueFrame frame)
	{
		Transform cam = frame.LerpShot ? this.CamSlot.ActiveCam : null;
		Camera camera = (cam != null) ? cam.GetComponent<Camera>() : null;
		Vector3 camEndPos = (cam != null) ? cam.position : Vector3.zero;
		Quaternion camEndRot = (cam != null) ? cam.rotation : Quaternion.identity;
		float camEndFov = (camera != null) ? camera.fieldOfView : 60f;
		List<KeyValuePair<Transform, Pose[]>> slots = new List<KeyValuePair<Transform, Pose[]>>();
		if (frame.LerpPositions)
		{
			foreach (KeyValuePair<int, Pose> keyValuePair in this.lerpSlotStart)
			{
				Transform slot = this.SlotManager.GetSlot(keyValuePair.Key);
				if (slot != null)
				{
					slots.Add(new KeyValuePair<Transform, Pose[]>(slot, new Pose[]
					{
						keyValuePair.Value,
						new Pose(slot.position, slot.rotation)
					}));
				}
			}
		}
		for (float elapsed = 0f; elapsed < frame.LerpTime; elapsed += Time.deltaTime)
		{
			float t = DialogueEasing.Evaluate(frame.LerpEasing, elapsed / frame.LerpTime);
			if (cam != null)
			{
				cam.SetPositionAndRotation(Vector3.LerpUnclamped(this.lerpCamPos, camEndPos, t), Quaternion.SlerpUnclamped(this.lerpCamRot, camEndRot, t));
				if (camera != null)
				{
					camera.fieldOfView = Mathf.LerpUnclamped(this.lerpCamFov, camEndFov, t);
				}
			}
			foreach (KeyValuePair<Transform, Pose[]> keyValuePair2 in slots)
			{
				keyValuePair2.Key.SetPositionAndRotation(Vector3.LerpUnclamped(keyValuePair2.Value[0].position, keyValuePair2.Value[1].position, t), Quaternion.SlerpUnclamped(keyValuePair2.Value[0].rotation, keyValuePair2.Value[1].rotation, t));
			}
			yield return null;
		}
		if (cam != null)
		{
			cam.SetPositionAndRotation(camEndPos, camEndRot);
			if (camera != null)
			{
				camera.fieldOfView = camEndFov;
			}
		}
		foreach (KeyValuePair<Transform, Pose[]> keyValuePair3 in slots)
		{
			keyValuePair3.Key.SetPositionAndRotation(keyValuePair3.Value[1].position, keyValuePair3.Value[1].rotation);
		}
		this.lerpRoutine = null;
		yield break;
	}

	// Token: 0x0600148C RID: 5260 RVA: 0x0007BD18 File Offset: 0x00079F18
	private void StopLerp()
	{
		if (this.lerpRoutine != null)
		{
			base.StopCoroutine(this.lerpRoutine);
		}
		this.lerpRoutine = null;
	}

	// Token: 0x0600148D RID: 5261 RVA: 0x0007BD38 File Offset: 0x00079F38
	private void ApplyCameraLayers(DialogueFrame frame)
	{
		bool flag = frame.CameraLayers == 8;
		int num = flag ? 4 : frame.CameraLayers;
		bool flag2;
		if (flag && this.dialogueOutline != null && this.dialogueOutline.Characters != null)
		{
			flag2 = this.dialogueOutline.Characters.Any((DialogueCharacter c) => c.NPCID <= 0 && string.IsNullOrEmpty(c.CutsceneName));
		}
		else
		{
			flag2 = false;
		}
		bool flag3 = flag2;
		Camera camera = (this.CamSlot.ActiveCam != null) ? this.CamSlot.ActiveCam.GetComponent<Camera>() : null;
		if (camera != null)
		{
			int num2;
			if (!this.defaultCameraMasks.TryGetValue(camera, out num2))
			{
				num2 = (this.defaultCameraMasks[camera] = camera.cullingMask);
			}
			int num3 = (num >= 0) ? Layers.GetCutsceneMask(num) : num2;
			if (flag3)
			{
				num3 &= ~(1 << Layers.PLAYER_ME);
			}
			camera.cullingMask = num3;
		}
		CutsceneCinema cutsceneCinema;
		if (frame.IsCinematic && !string.IsNullOrEmpty(frame.CutsceneName) && this.cinematicMap.TryGetValue(frame.CutsceneName, out cutsceneCinema))
		{
			cutsceneCinema.SetCameraLayers(num);
		}
		this.HideMapCopies(flag);
	}

	// Token: 0x0600148E RID: 5262 RVA: 0x0007BE60 File Offset: 0x0007A060
	private void HideMapCopies(bool hide)
	{
		foreach (Renderer renderer in this.hiddenMapCopies)
		{
			if (renderer != null)
			{
				renderer.enabled = true;
			}
		}
		this.hiddenMapCopies.Clear();
		if (!hide || this.dialogueOutline == null || this.dialogueOutline.Characters == null || Entities.Instance == null)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>(from c in this.dialogueOutline.Characters
		where c.NPCID > 0 && string.IsNullOrEmpty(c.CutsceneName)
		select c.NPCID);
		if (hashSet.Count == 0)
		{
			return;
		}
		foreach (NPC npc in Entities.Instance.GetActiveNPCs())
		{
			if (npc != null && hashSet.Contains(npc.NPCID) && !(npc.wrapper == null))
			{
				foreach (Renderer renderer2 in npc.wrapper.GetComponentsInChildren<Renderer>())
				{
					if (renderer2.enabled)
					{
						renderer2.enabled = false;
						this.hiddenMapCopies.Add(renderer2);
					}
				}
			}
		}
	}

	// Token: 0x0600148F RID: 5263 RVA: 0x0007BFF4 File Offset: 0x0007A1F4
	private void StartOrbit(DialogueFrame frame)
	{
		float num = this.lerpShotEnd - Time.time;
		this.CamSlot.StartOrbit(this.OrbitTarget(frame), frame.OrbitSpeed, Mathf.Max(0f, num), this.SlotManager.GetSlot(frame.OrbitTarget) != null, num <= 0f);
	}

	// Token: 0x06001490 RID: 5264 RVA: 0x0007C054 File Offset: 0x0007A254
	private Func<Vector3> OrbitTarget(DialogueFrame frame)
	{
		Transform stage = this.SlotManager.transform;
		Transform slot = this.SlotManager.GetSlot(frame.OrbitTarget);
		Transform character = (slot != null && slot.childCount > 0) ? slot.GetChild(0) : null;
		Vector3 offset = (frame.OrbitOffset != null) ? frame.OrbitOffset : Vector3.zero;
		Vector3? aimLocal = null;
		return delegate()
		{
			Vector3 a = stage.position;
			if (character != null)
			{
				if (aimLocal == null)
				{
					aimLocal = new Vector3?(character.InverseTransformPoint(DialogueSlotManager.ChestPoint(character)));
				}
				a = character.TransformPoint(aimLocal.Value);
			}
			else if (slot != null)
			{
				a = slot.position + Vector3.up * 1.2f * slot.lossyScale.y;
			}
			return a + stage.rotation * offset;
		};
	}

	// Token: 0x06001491 RID: 5265 RVA: 0x0007C0F8 File Offset: 0x0007A2F8
	private static Vector3 ChestPoint(Transform character)
	{
		bool flag = false;
		Bounds bounds = default(Bounds);
		foreach (Renderer renderer in character.GetComponentsInChildren<Renderer>())
		{
			if (renderer.enabled && !(renderer is ParticleSystemRenderer) && !(renderer is TrailRenderer) && !(renderer is LineRenderer))
			{
				if (flag)
				{
					bounds.Encapsulate(renderer.bounds);
				}
				else
				{
					bounds = renderer.bounds;
					flag = true;
				}
			}
		}
		if (!flag)
		{
			return character.position + Vector3.up * 1.2f * character.lossyScale.y;
		}
		return new Vector3(bounds.center.x, bounds.min.y + bounds.size.y * 0.75f, bounds.center.z);
	}

	// Token: 0x06001492 RID: 5266 RVA: 0x0007C1D4 File Offset: 0x0007A3D4
	private static DialogueFrameTransition AfterLerp(DialogueFrameTransition trans, float lerpEnd)
	{
		float num = lerpEnd - Time.time;
		if (num <= 0f)
		{
			return trans;
		}
		DialogueFrameTransition dialogueFrameTransition = DialogueSlotManager.SetsOffNow(trans);
		dialogueFrameTransition.Delay = trans.Delay + num;
		return dialogueFrameTransition;
	}

	// Token: 0x06001493 RID: 5267 RVA: 0x0007C208 File Offset: 0x0007A408
	private static DialogueFrameTransition SetsOffNow(DialogueFrameTransition trans)
	{
		return new DialogueFrameTransition
		{
			FrameID = trans.FrameID,
			TransitionTime = trans.TransitionTime,
			Delay = 0f,
			Easing = trans.Easing,
			FOV = trans.FOV,
			Space = trans.Space,
			Grounded = trans.Grounded,
			Position = trans.Position,
			Rotation = trans.Rotation
		};
	}

	// Token: 0x06001494 RID: 5268 RVA: 0x0007C288 File Offset: 0x0007A488
	private void StopActionTimers()
	{
		foreach (Coroutine coroutine in this.actionTimers)
		{
			if (coroutine != null)
			{
				base.StopCoroutine(coroutine);
			}
		}
		this.actionTimers.Clear();
	}

	// Token: 0x06001495 RID: 5269 RVA: 0x0007C2EC File Offset: 0x0007A4EC
	private void RunStartActions(DialogueFrame frame, bool lerpIn)
	{
		DialogueSlotManager.PreviewFrame pf = new DialogueSlotManager.PreviewFrame
		{
			LerpIn = lerpIn
		};
		bool keyed = DialogueSlotManager.Keyed(frame);
		DialogueFrameAction[] array = DialogueSlotManager.Actions(frame);
		for (int i = 0; i < array.Length; i++)
		{
			DialogueFrameAction a2 = array[i];
			DialogueFrameAction a = a2;
			if (keyed && DialogueSlotManager.HasMove(a))
			{
				DialogueFrameTransition tween = DialogueSlotManager.KeyTween(pf, frame, a);
				this.RunAt(DialogueSlotManager.MoveStart(pf, frame, a), delegate
				{
					this.RunMove(frame, a, tween);
				});
			}
			bool lookWithMove = DialogueSlotManager.LookWithMove(frame, a);
			if (lookWithMove)
			{
				this.RunAt(DialogueSlotManager.LookTime(pf, frame, a), delegate
				{
					this.RunLook(a);
				});
			}
			this.RunAt(DialogueSlotManager.KeyTime(pf, frame, a), delegate
			{
				this.RunAction(frame, a, !keyed, !lookWithMove);
			});
		}
	}

	// Token: 0x06001496 RID: 5270 RVA: 0x0007C474 File Offset: 0x0007A674
	private void RunAt(float delay, Action run)
	{
		if (delay > 0f)
		{
			this.actionTimers.Add(base.StartCoroutine(this.RunAfter(delay, run)));
			return;
		}
		run();
	}

	// Token: 0x06001497 RID: 5271 RVA: 0x0007C49E File Offset: 0x0007A69E
	private IEnumerator RunAfter(float delay, Action run)
	{
		yield return new WaitForSeconds(delay);
		run();
		yield break;
	}

	// Token: 0x06001498 RID: 5272 RVA: 0x0007C4B4 File Offset: 0x0007A6B4
	private void RunMove(DialogueFrame frame, DialogueFrameAction action, DialogueFrameTransition trans)
	{
		if (action.TransitionID == -1 || action.TransitionData == null)
		{
			return;
		}
		if (action.SlotID == 0)
		{
			int num;
			if (frame.SlotData == null)
			{
				num = -1;
			}
			else
			{
				num = frame.SlotData.FindIndex((SlotPosition x) => x.SlotID == 0);
			}
			int num2 = num;
			if (num2 > -1)
			{
				this.CamSlot.MoveCam(trans, frame.SlotData[num2]);
				return;
			}
		}
		else
		{
			this.SlotManager.MoveSlot(action.SlotID, trans, this.CamSlot.ActiveCam, DialogueSlotManager.AutoGait(action), DialogueSlotManager.AutoFace(action));
		}
	}

	// Token: 0x06001499 RID: 5273 RVA: 0x0007C558 File Offset: 0x0007A758
	private static bool AutoFace(DialogueFrameAction action)
	{
		if (action == null || action.SlotID <= 0 || !DialogueSlotManager.HasMove(action))
		{
			return false;
		}
		DialogueActionExtras dialogueActionExtras = DialogueActionExtras.Get(action);
		return dialogueActionExtras != null && dialogueActionExtras.AutoFace;
	}

	// Token: 0x0600149A RID: 5274 RVA: 0x0007C590 File Offset: 0x0007A790
	private static bool AutoGait(DialogueFrameAction action)
	{
		if (action == null || action.SlotID <= 0 || !DialogueSlotManager.HasMove(action))
		{
			return false;
		}
		DialogueActionExtras dialogueActionExtras = DialogueActionExtras.Get(action);
		return dialogueActionExtras != null && dialogueActionExtras.AutoGait && DialogueSlot.IsGaitOrIdle(action.AnimationState);
	}

	// Token: 0x0600149B RID: 5275 RVA: 0x0007C5D4 File Offset: 0x0007A7D4
	private void RunAction(DialogueFrame frame, DialogueFrameAction action, bool withMove = true, bool withLook = true)
	{
		if (action.SlotID == 0)
		{
			int num;
			if (frame.SlotData == null)
			{
				num = -1;
			}
			else
			{
				num = frame.SlotData.FindIndex((SlotPosition x) => x.SlotID == 0);
			}
			int num2 = num;
			if (withMove && action.TransitionID != -1 && action.TransitionData != null && num2 > -1)
			{
				this.CamSlot.MoveCam(DialogueSlotManager.AfterLerp(action.TransitionData, this.lerpShotEnd), frame.SlotData[num2]);
			}
		}
		else
		{
			this.SlotManager.PlayAnimation(this.dialogueOutline.ID, frame.ID, action.AnimationState, action.SlotID, action.AnimationBlendTime);
			this.SlotManager.SetFace(action.Mouth, action.Eyes, action.SlotID, true);
			if (withMove && action.TransitionID != -1 && action.TransitionData != null)
			{
				this.SlotManager.MoveSlot(action.SlotID, DialogueSlotManager.AfterLerp(action.TransitionData, this.lerpSlotsEnd), this.CamSlot.ActiveCam, DialogueSlotManager.AutoGait(action), DialogueSlotManager.AutoFace(action));
			}
		}
		this.SlotManager.SetWeapon(action.SlotID, action.UsesWeaponOverride);
		DialogueSlotManager.PlayActionAudio(frame, action);
		this.RunActionExtras(frame, action, withLook);
	}

	// Token: 0x0600149C RID: 5276 RVA: 0x0007C734 File Offset: 0x0007A934
	private static void PlayActionAudio(DialogueFrame frame, DialogueFrameAction action)
	{
		float audioPan = action.AudioPan;
		if (audioPan == 0f && frame.SlotData != null)
		{
			SlotPosition slotPosition = frame.SlotData.Find((SlotPosition x) => x.SlotID == action.SlotID);
			if (slotPosition != null)
			{
				audioPan = slotPosition.AudioPan;
			}
		}
		string audioClip = action.AudioClip;
		SFXType sfxType = SFXType.Dialogue;
		float audioDelay = action.AudioDelay;
		AudioManager.PlaySfx(new AudioClipSettings(audioClip, sfxType, action.AudioVolume, null, null, audioDelay, 1f, audioPan, true, false, false, false, -1f, false));
	}

	// Token: 0x17000294 RID: 660
	// (get) Token: 0x0600149D RID: 5277 RVA: 0x0007C7CC File Offset: 0x0007A9CC
	private static int BackgroundCacheSize
	{
		get
		{
			if (!Application.isMobilePlatform)
			{
				return 3;
			}
			return 1;
		}
	}

	// Token: 0x0600149E RID: 5278 RVA: 0x0007C7D8 File Offset: 0x0007A9D8
	private static Texture2D GetCachedBackground(string key)
	{
		int num = DialogueSlotManager.backgroundCache.FindIndex((KeyValuePair<string, Texture2D> p) => p.Key == key && p.Value != null);
		if (num < 0)
		{
			return null;
		}
		KeyValuePair<string, Texture2D> item = DialogueSlotManager.backgroundCache[num];
		DialogueSlotManager.backgroundCache.RemoveAt(num);
		DialogueSlotManager.backgroundCache.Add(item);
		return item.Value;
	}

	// Token: 0x0600149F RID: 5279 RVA: 0x0007C838 File Offset: 0x0007AA38
	private void CacheBackground(string key, Texture2D texture)
	{
		DialogueSlotManager.backgroundCache.RemoveAll((KeyValuePair<string, Texture2D> p) => p.Key == key || p.Value == null);
		DialogueSlotManager.backgroundCache.Add(new KeyValuePair<string, Texture2D>(key, texture));
		int num = 0;
		while (DialogueSlotManager.backgroundCache.Count > DialogueSlotManager.BackgroundCacheSize && num < DialogueSlotManager.backgroundCache.Count)
		{
			if (DialogueSlotManager.backgroundCache[num].Value == this.BGSlot.CurrentBackground || DialogueSlotManager.backgroundCache[num].Value == texture)
			{
				num++;
			}
			else
			{
				UnityEngine.Object.Destroy(DialogueSlotManager.backgroundCache[num].Value);
				DialogueSlotManager.backgroundCache.RemoveAt(num);
			}
		}
	}

	// Token: 0x060014A0 RID: 5280 RVA: 0x0007C90D File Offset: 0x0007AB0D
	private IEnumerator loadBackground(string url)
	{
		this.BGSlot.SetSphereActive(false);
		if (this.dialogueOutline.SceneType == DialogueSceneType.BackgroundImage && !string.IsNullOrEmpty(this.dialogueOutline.BackgroundImage))
		{
			string imageUrl = Main.APPLICATION_PATH + "/gamefiles/images/" + url;
			Texture2D cachedBackground = DialogueSlotManager.GetCachedBackground(imageUrl);
			if (cachedBackground != null)
			{
				this.BGSlot.SetBackground(cachedBackground);
				this.BGSlot.SetSphereActive(true);
				yield break;
			}
			using (UnityWebRequest www = UnityWebRequestTexture.GetTexture(imageUrl, true))
			{
				string errorTitle = "Loading Error";
				string friendlyMsg = "Failed to load dialogue background.";
				string customContext = "URL: " + url;
				yield return www.SendWebRequest();
				customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
				if (www.isHttpError)
				{
					ErrorReporting.Instance.ReportHttpError(errorTitle, friendlyMsg, www.error, www.responseCode, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				}
				else if (www.isNetworkError)
				{
					ErrorReporting.Instance.ReportNetworkError(errorTitle, friendlyMsg, www.error, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				}
				else if (www.error != null)
				{
					ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, www.error, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				}
				else
				{
					Texture2D content = DownloadHandlerTexture.GetContent(www);
					this.BGSlot.SetBackground(content);
					this.BGSlot.SetSphereActive(true);
					this.CacheBackground(imageUrl, content);
				}
				errorTitle = null;
				friendlyMsg = null;
				customContext = null;
			}
			UnityWebRequest www = null;
			imageUrl = null;
		}
		else if (this.dialogueOutline.SceneType == DialogueSceneType.LoadedStage && this.dialogueOutline.BackgroundBundle != null)
		{
			this.bgstageLoader = AssetBundleManager.LoadAssetBundle(this.dialogueOutline.BackgroundBundle, null);
			while (!this.bgstageLoader.isDone)
			{
				LoaderScreenie.Show("Loading Background " + ((int)(this.bgstageLoader.GetProgress() * 100f)).ToString() + "%");
				yield return null;
			}
			if (!string.IsNullOrEmpty(this.bgstageLoader.Error))
			{
				Debug.LogError(this.bgstageLoader.Error);
				yield break;
			}
			AssetBundleRequest abr = this.bgstageLoader.Asset.LoadAssetAsync<GameObject>(this.dialogueOutline.BackgroundPrefab);
			yield return abr;
			if (abr.asset == null)
			{
				yield break;
			}
			this.stage = UnityEngine.Object.Instantiate<GameObject>(abr.asset as GameObject, this.SlotManager.transform);
			DialogueSlotManager.Closed += this.UnloadStage;
			abr = null;
		}
		yield break;
		yield break;
	}

	// Token: 0x060014A1 RID: 5281 RVA: 0x0007C923 File Offset: 0x0007AB23
	private void UnloadStage()
	{
		if (this.stage != null)
		{
			UnityEngine.Object.Destroy(this.stage);
		}
	}

	// Token: 0x060014A2 RID: 5282 RVA: 0x0007C940 File Offset: 0x0007AB40
	public static void PrewarmForMap()
	{
		if (!DialogueSlotManager.cinemaTypesWarming)
		{
			DialogueSlotManager.cinemaTypesWarming = true;
			ThreadPool.QueueUserWorkItem(delegate(object _)
			{
				try
				{
					DirectorRuntimeHelper.WarmUp();
				}
				catch (Exception exception)
				{
					Debug.LogException(exception);
				}
			});
		}
		if (DialogueSlotManager.Instance != null)
		{
			DialogueSlotManager.Instance.StartCoroutine(DialogueSlotManager.Instance.PrewarmPlayerCopy());
		}
	}

	// Token: 0x060014A3 RID: 5283 RVA: 0x0007C9A1 File Offset: 0x0007ABA1
	private IEnumerator PrewarmPlayerCopy()
	{
		yield return new WaitForSeconds(2f);
		DialoguePlayerCopy.Prewarm();
		yield return this.PrefetchCutsceneNpcAssets();
		yield break;
	}

	// Token: 0x060014A4 RID: 5284 RVA: 0x0007C9B0 File Offset: 0x0007ABB0
	private IEnumerator PrefetchCutsceneNpcAssets()
	{
		DialogueSlotManager.CheckNpcAssetCacheMap();
		int map = DialogueSlotManager.npcAssetCacheMap;
		List<int> list = (from id in CutsceneCinema.MapActorNpcIDs()
		where !DialogueSlotManager.npcAssetCache.ContainsKey(id)
		select id).ToList<int>();
		if (list.Count == 0)
		{
			yield break;
		}
		using (UnityWebRequest www = UnityWebRequest.Get(Main.WebServiceURL + "/Utilities/GetAllNPCAssetData?idtosplit=" + string.Join(",", (from p in list
		select p.ToString()).ToArray<string>())))
		{
			yield return www.SendWebRequest();
			if (www.result != UnityWebRequest.Result.Success)
			{
				yield break;
			}
			try
			{
				DialogueSlotManager.CheckNpcAssetCacheMap();
				if (DialogueSlotManager.npcAssetCacheMap != map)
				{
					yield break;
				}
				DialogueSlotManager.CacheNpcAssets(JsonConvert.DeserializeObject<Dictionary<int, EntityAsset>>(www.downloadHandler.text));
			}
			catch (Exception ex)
			{
				Debug.LogWarning("Cutscene NPC prefetch failed: " + ex.Message);
			}
		}
		UnityWebRequest www = null;
		yield break;
		yield break;
	}

	// Token: 0x060014A5 RID: 5285 RVA: 0x0007C9B8 File Offset: 0x0007ABB8
	private static void CheckNpcAssetCacheMap()
	{
		int num = (Game.Instance != null && Game.Instance.AreaData != null) ? Game.Instance.AreaData.id : -1;
		if (num != DialogueSlotManager.npcAssetCacheMap)
		{
			DialogueSlotManager.npcAssetCache.Clear();
			DialogueSlotManager.npcAssetCacheMap = num;
		}
	}

	// Token: 0x060014A6 RID: 5286 RVA: 0x0007CA0C File Offset: 0x0007AC0C
	private static void CacheNpcAssets(Dictionary<int, EntityAsset> assets)
	{
		if (assets == null)
		{
			return;
		}
		foreach (KeyValuePair<int, EntityAsset> keyValuePair in assets)
		{
			if (keyValuePair.Value != null)
			{
				DialogueSlotManager.npcAssetCache[keyValuePair.Key] = keyValuePair.Value;
			}
		}
	}

	// Token: 0x060014A7 RID: 5287 RVA: 0x0007CA78 File Offset: 0x0007AC78
	private string SlotNameOverride(int slot)
	{
		if (this.dialogueOutline == null || this.dialogueOutline.Characters == null)
		{
			return null;
		}
		DialogueCharacter dialogueCharacter = this.dialogueOutline.Characters.FirstOrDefault((DialogueCharacter x) => x.SlotID == slot && string.IsNullOrEmpty(x.CutsceneName));
		if (dialogueCharacter == null || string.IsNullOrEmpty(dialogueCharacter.NameOverride))
		{
			return null;
		}
		return dialogueCharacter.NameOverride;
	}

	// Token: 0x060014A8 RID: 5288 RVA: 0x0007CAE0 File Offset: 0x0007ACE0
	public static string ScrubDialogue(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}
		if (DialogueSlotManager.mInstance != null && text.Contains("@slot"))
		{
			for (int i = 1; i <= 4; i++)
			{
				string text2 = DialogueSlotManager.mInstance.SlotNameOverride(i);
				if (!string.IsNullOrEmpty(text2) || (DialogueSlotManager.mInstance.slotNames.TryGetValue(i, out text2) && !string.IsNullOrEmpty(text2)))
				{
					text = text.Replace("@slot" + i.ToString(), text2);
				}
			}
		}
		Player player = (Entities.Instance != null) ? Entities.Instance.me : null;
		if (player == null)
		{
			return text;
		}
		return player.ScrubText(text);
	}

	// Token: 0x060014A9 RID: 5289 RVA: 0x0007CB88 File Offset: 0x0007AD88
	private IEnumerator LoadCharacters(List<DialogueCharacter> characters)
	{
		if (characters.Count > 0)
		{
			Dictionary<int, EntityAsset> entityAssetMap = new Dictionary<int, EntityAsset>();
			DialogueSlotManager.CheckNpcAssetCacheMap();
			DialogueSlotManager.CacheNpcAssets((this.dialogueOutline != null) ? this.dialogueOutline.NPCAssets : null);
			List<int> list = new List<int>();
			foreach (int num in (from p in characters
			where p.NPCID > 0
			select p.NPCID).Distinct<int>())
			{
				EntityAsset value;
				if (DialogueSlotManager.npcAssetCache.TryGetValue(num, out value))
				{
					entityAssetMap[num] = value;
				}
				else
				{
					list.Add(num);
				}
			}
			if (list.Count > 0)
			{
				string text = string.Join(",", (from p in list
				select p.ToString()).ToArray<string>());
				using (UnityWebRequest www = UnityWebRequest.Get(Main.WebServiceURL + "/Utilities/GetAllNPCAssetData?idtosplit=" + text))
				{
					string errorTitle = "Loading Error";
					string friendlyMsg = "Failed to load NPC data";
					string customContext = "idtosplit: " + text;
					yield return www.SendWebRequest();
					customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
					if (www.isHttpError)
					{
						ErrorReporting.Instance.ReportHttpError(errorTitle, friendlyMsg, www.error, www.responseCode, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
						this.loadFailed = true;
						yield break;
					}
					if (www.isNetworkError)
					{
						ErrorReporting.Instance.ReportNetworkError(errorTitle, friendlyMsg, www.error, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
						this.loadFailed = true;
						yield break;
					}
					if (www.error != null)
					{
						ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, www.error, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
						this.loadFailed = true;
						yield break;
					}
					try
					{
						Dictionary<int, EntityAsset> dictionary = JsonConvert.DeserializeObject<Dictionary<int, EntityAsset>>(www.downloadHandler.text);
						DialogueSlotManager.CacheNpcAssets(dictionary);
						if (dictionary != null)
						{
							foreach (KeyValuePair<int, EntityAsset> keyValuePair in dictionary)
							{
								entityAssetMap[keyValuePair.Key] = keyValuePair.Value;
							}
						}
					}
					catch (Exception ex)
					{
						customContext = "Download Handler: " + www.downloadHandler.text + " " + customContext;
						ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, ex.Message, null, customContext, ex, true, null, MessageBoxWithDetails.Type.Status);
						this.loadFailed = true;
						yield break;
					}
					errorTitle = null;
					friendlyMsg = null;
					customContext = null;
				}
				UnityWebRequest www = null;
			}
			if (characters.Any((DialogueCharacter p) => p.NPCID == 0))
			{
				entityAssetMap[0] = Entities.Instance.me.baseAsset;
			}
			this.slotNames.Clear();
			foreach (DialogueCharacter dialogueCharacter in characters)
			{
				if (dialogueCharacter.SlotID >= 1 && dialogueCharacter.SlotID <= 4 && string.IsNullOrEmpty(dialogueCharacter.CutsceneName))
				{
					EntityAsset entityAsset;
					this.slotNames[dialogueCharacter.SlotID] = ((dialogueCharacter.NPCID <= 0) ? Entities.Instance.me.name : ((entityAssetMap.TryGetValue(dialogueCharacter.NPCID, out entityAsset) && entityAsset != null) ? entityAsset.Name : null));
				}
			}
			Dictionary<int, AssetController> assetMap = new Dictionary<int, AssetController>();
			using (Dictionary<int, EntityAsset>.Enumerator enumerator2 = entityAssetMap.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					KeyValuePair<int, EntityAsset> keyValuePair2 = enumerator2.Current;
					if (keyValuePair2.Key == 0)
					{
						PlayerAssetController playerAssetController = DialoguePlayerCopy.Acquire(this.Container.transform);
						if (playerAssetController != null)
						{
							assetMap[0] = playerAssetController;
							continue;
						}
					}
					EntityAsset entityAsset2 = entityAssetMap[keyValuePair2.Key];
					GameObject gameObject = new GameObject();
					gameObject.layer = Layers.CUTSCENE;
					AssetController assetController = (entityAsset2.gender == "N") ? gameObject.AddComponent<NPCAssetController>() : gameObject.AddComponent<PlayerAssetController>();
					assetController.showorb = false;
					assetController.Init(entityAsset2, null);
					assetMap[keyValuePair2.Key] = assetController;
					assetController.Load();
					gameObject.transform.parent = this.Container.transform;
				}
				goto IL_5DB;
			}
			IL_5BF:
			yield return null;
			IL_5DB:
			if (assetMap.Values.Any((AssetController p) => !p.IsAssetLoadComplete))
			{
				goto IL_5BF;
			}
			List<int> list2 = new List<int>();
			foreach (DialogueCharacter dialogueCharacter2 in characters)
			{
				if (!assetMap.ContainsKey(dialogueCharacter2.NPCID))
				{
					Debug.LogWarning(string.Concat(new string[]
					{
						"Dialogue ",
						this.dialogueOutline.ID.ToString(),
						": no asset data for NPC ",
						dialogueCharacter2.NPCID.ToString(),
						" (slot ",
						dialogueCharacter2.SlotID.ToString(),
						"), skipping it."
					}));
				}
				else
				{
					GameObject gameObject2;
					if (!list2.Contains(dialogueCharacter2.NPCID))
					{
						gameObject2 = assetMap[dialogueCharacter2.NPCID].gameObject;
						list2.Add(dialogueCharacter2.NPCID);
					}
					else
					{
						gameObject2 = UnityEngine.Object.Instantiate<GameObject>(assetMap[dialogueCharacter2.NPCID].gameObject);
						gameObject2.transform.parent = this.Container.transform;
						PlayerAssetController component = gameObject2.GetComponent<PlayerAssetController>();
						if (component != null)
						{
							component.TakeOwnMaterialAfterClone(assetMap[dialogueCharacter2.NPCID] as PlayerAssetController);
						}
					}
					gameObject2.name = "DialogChar" + dialogueCharacter2.NPCID.ToString();
					gameObject2.SetActive(false);
					this.SlotManager.AddCharacterToSlot(dialogueCharacter2.SlotID, gameObject2);
					SkinnedMeshRenderer[] componentsInChildren = gameObject2.GetComponentsInChildren<SkinnedMeshRenderer>(true);
					for (int i = 0; i < componentsInChildren.Length; i++)
					{
						componentsInChildren[i].updateWhenOffscreen = true;
					}
					if (!string.IsNullOrEmpty(dialogueCharacter2.CutsceneName))
					{
						this.cinematicMap[dialogueCharacter2.CutsceneName].AddCharacterToGroup(dialogueCharacter2, gameObject2);
						this.cinematicCharMap[dialogueCharacter2.CutsceneName].Add(gameObject2);
					}
				}
			}
			entityAssetMap = null;
			assetMap = null;
		}
		yield break;
		yield break;
	}

	// Token: 0x060014AA RID: 5290 RVA: 0x0007CB9E File Offset: 0x0007AD9E
	public void ContinueAction()
	{
		if (DialogueSlotManager.EditorMode)
		{
			return;
		}
		this.nextframe = true;
	}

	// Token: 0x060014AB RID: 5291 RVA: 0x0007CBB0 File Offset: 0x0007ADB0
	public void SkipAction()
	{
		if (DialogueSlotManager.EditorMode)
		{
			return;
		}
		DialogueFrame[] frameCollection = this.dialogueOutline.FrameCollection;
		DialogueFrame dialogueFrame = frameCollection[this.curFrame];
		if (!dialogueFrame.IsCinematic)
		{
			if (this.choicesShown)
			{
				this.skipCompleteAction = true;
				this.skipToIndex = frameCollection.Length;
				this.skipRequested = true;
				this.nextframe = true;
				return;
			}
			int num = this.ResolveNext(this.curFrame, dialogueFrame.NextFrameID);
			int num2 = 0;
			while (num < frameCollection.Length && !frameCollection[num].IsCinematic && !frameCollection[num].HasChoices)
			{
				if (num2 > frameCollection.Length)
				{
					num = frameCollection.Length;
					break;
				}
				num = this.ResolveNext(num, frameCollection[num].NextFrameID);
				num2++;
			}
			this.skipToIndex = num;
		}
		this.skipRequested = true;
		this.nextframe = true;
	}

	// Token: 0x060014AC RID: 5292 RVA: 0x0007CC70 File Offset: 0x0007AE70
	private void ShowChoices(DialogueFrame frame, Entities entities)
	{
		this.shownChoices.Clear();
		this.choicesShown = false;
		List<string> list = new List<string>();
		List<bool> list2 = new List<bool>();
		if (frame.HasChoices)
		{
			for (int i = 0; i < frame.Choices.Length; i++)
			{
				DialogueChoice dialogueChoice = frame.Choices[i];
				bool flag = dialogueChoice.IsAvailable(string.Concat(new string[]
				{
					"dialogue ",
					this.dialogueOutline.ID.ToString(),
					" frame ",
					frame.ID.ToString(),
					" choice ",
					(i + 1).ToString()
				}));
				if (flag || dialogueChoice.ShowWhenLocked)
				{
					string text = DialogueSlotManager.ScrubDialogue(dialogueChoice.Text);
					if (!flag && !string.IsNullOrEmpty(dialogueChoice.LockedText))
					{
						text = text + "  (" + DialogueSlotManager.ScrubDialogue(dialogueChoice.LockedText) + ")";
					}
					list.Add(text);
					list2.Add(!flag);
					this.shownChoices.Add(flag ? i : -1);
					this.choicesShown = (this.choicesShown || flag);
				}
			}
		}
		if (this.choicesShown)
		{
			DialogueOverlay.SetChoices(list.ToArray(), list2.ToArray(), delegate(int button)
			{
				this.PickChoice((button >= 0 && button < this.shownChoices.Count) ? this.shownChoices[button] : -1);
			});
			return;
		}
		DialogueOverlay.SetChoices(null, null, null);
	}

	// Token: 0x060014AD RID: 5293 RVA: 0x0007CDD0 File Offset: 0x0007AFD0
	private void PickChoice(int index)
	{
		DialogueFrame dialogueFrame = this.currentFrame;
		if (dialogueFrame == null || !dialogueFrame.HasChoices || index < 0 || index >= dialogueFrame.Choices.Length || this.nextframe)
		{
			return;
		}
		this.pickedChoice = dialogueFrame.Choices[index];
		if (!string.IsNullOrEmpty(this.pickedChoice.Action))
		{
			this.choiceActions.Add(this.pickedChoice.Action);
		}
		if (this.pickedChoice.SkipCompleteAction)
		{
			this.skipCompleteAction = true;
		}
		this.nextframe = true;
	}

	// Token: 0x060014AE RID: 5294 RVA: 0x0007CE58 File Offset: 0x0007B058
	private int ResolveNext(int index, int targetFrameID)
	{
		DialogueFrame[] frameCollection = this.dialogueOutline.FrameCollection;
		if (targetFrameID == 0)
		{
			return index + 1;
		}
		if (targetFrameID < 0)
		{
			return frameCollection.Length;
		}
		for (int i = 0; i < frameCollection.Length; i++)
		{
			if (frameCollection[i].ID == targetFrameID)
			{
				return i;
			}
		}
		Debug.LogWarning(string.Concat(new string[]
		{
			"Dialogue ",
			this.dialogueOutline.ID.ToString(),
			" frame ",
			frameCollection[index].ID.ToString(),
			" goes to frame ",
			targetFrameID.ToString(),
			", which isn't in this dialogue; going to the next frame."
		}));
		return index + 1;
	}

	// Token: 0x060014AF RID: 5295 RVA: 0x0007CEFB File Offset: 0x0007B0FB
	private void OnCinematicComplete()
	{
		this.ContinueAction();
	}

	// Token: 0x060014B0 RID: 5296 RVA: 0x0007CF04 File Offset: 0x0007B104
	public bool JumpToNextMarker()
	{
		if (DialogueSlotManager.EditorMode || this.markerJump != null || this.currentFrame == null || this.currentFrame.FrameType != DialogueFrameType.CinematicOnly)
		{
			return false;
		}
		CutsceneCinema cutsceneCinema;
		if (string.IsNullOrEmpty(this.currentFrame.CutsceneName) || !this.cinematicMap.TryGetValue(this.currentFrame.CutsceneName, out cutsceneCinema))
		{
			return false;
		}
		CS_DialogueMarker cs_DialogueMarker = cutsceneCinema.NextMarker();
		if (cs_DialogueMarker == null)
		{
			return false;
		}
		this.markerJump = base.StartCoroutine(this.JumpToMarker(cutsceneCinema, cs_DialogueMarker));
		return true;
	}

	// Token: 0x060014B1 RID: 5297 RVA: 0x0007CF8D File Offset: 0x0007B18D
	private IEnumerator JumpToMarker(CutsceneCinema cinema, CS_DialogueMarker marker)
	{
		UIPanel fadePanel = (DialogueOverlay.mInstance != null) ? DialogueOverlay.mInstance.DialogueFadePanel : null;
		float half = (fadePanel != null) ? (Mathf.Max(0f, marker.Fade) * 0.5f) : 0f;
		if (half > 0f)
		{
			fadePanel.GetComponentInChildren<UISprite>().SetColorNoAlpha(Color.black);
			for (float t = 0f; t < half; t += Time.deltaTime)
			{
				fadePanel.alpha = t / half;
				yield return null;
			}
			fadePanel.alpha = 1f;
		}
		cinema.SeekTo(marker.Firetime);
		if (half > 0f)
		{
			for (float t = 0f; t < half; t += Time.deltaTime)
			{
				fadePanel.alpha = 1f - t / half;
				yield return null;
			}
			fadePanel.alpha = 0f;
		}
		this.markerJump = null;
		yield break;
	}

	// Token: 0x060014B2 RID: 5298 RVA: 0x0007CFAA File Offset: 0x0007B1AA
	private void StopMarkerJump()
	{
		if (this.markerJump == null)
		{
			return;
		}
		base.StopCoroutine(this.markerJump);
		this.markerJump = null;
		if (DialogueOverlay.mInstance != null)
		{
			DialogueOverlay.mInstance.DialogueFadePanel.alpha = 0f;
		}
	}

	// Token: 0x060014B3 RID: 5299 RVA: 0x0007CFE9 File Offset: 0x0007B1E9
	private IEnumerator LoadSoundTrack()
	{
		this.mapSoundTrack = AudioManager.CurrentBGMClipName();
		this.shownSoundTrack = ((this.dialogueOutline.SoundTrackBundle != null) ? this.dialogueOutline.SoundTrack : null);
		if (this.dialogueOutline.SoundTrackBundle != null && !string.IsNullOrEmpty(this.dialogueOutline.SoundTrack))
		{
			string previousSoundTrackName = AudioManager.CurrentBGMClipName();
			yield return SoundTracks.Instance.Play(this.dialogueOutline.SoundTrack, previousSoundTrackName);
		}
		yield break;
	}

	// Token: 0x060014B4 RID: 5300 RVA: 0x0007CFF8 File Offset: 0x0007B1F8
	private IEnumerator CleanupMusic()
	{
		int num = this.endSoundTrackID;
		this.endSoundTrackID = 0;
		if (num > 0 && SoundTracks.Instance.Has(num))
		{
			AreaData areaData = (Game.Instance != null) ? Game.Instance.AreaData : null;
			if (areaData != null)
			{
				areaData.SoundTrackID = num;
			}
			yield return SoundTracks.Instance.Play(num, false);
			yield break;
		}
		yield return SoundTracks.Instance.PlayPrevious();
		yield break;
	}

	// Token: 0x060014B5 RID: 5301 RVA: 0x0007D008 File Offset: 0x0007B208
	public void DisableCams()
	{
		this._uicamera.cullingMask &= ~(1 << LayerMask.NameToLayer("NGUI"));
		this._uicamera.cullingMask |= 1 << LayerMask.NameToLayer("NGUIFLY");
		this.dialogueCams = (from p in Camera.allCameras
		where p.enabled && p != this._uicamera && p.GetComponentInParent<Cutscene>() == null
		select p).ToList<Camera>();
		this.dialogueCams.ForEach(delegate(Camera p)
		{
			p.enabled = false;
		});
	}

	// Token: 0x060014B6 RID: 5302 RVA: 0x0007D0A4 File Offset: 0x0007B2A4
	public void EnableCams(bool setbloom = true)
	{
		if (this._uicamera != null)
		{
			this._uicamera.cullingMask = this._cameraMask;
		}
		this.dialogueCams.ForEach(delegate(Camera p)
		{
			if (p != null)
			{
				p.enabled = true;
			}
		});
		this.dialogueCams.Clear();
	}

	// Token: 0x060014B7 RID: 5303 RVA: 0x0007D108 File Offset: 0x0007B308
	private void OnCompleteCallback()
	{
		List<string> list = new List<string>(this.choiceActions);
		this.choiceActions.Clear();
		foreach (string action in list)
		{
			ClientTriggerAction.CallFromString(action);
		}
		if (!this.skipCompleteAction)
		{
			ClientTriggerAction.CallFromString(this.dialogueOutline.CompleteAction);
		}
		Action callback = this.Callback;
		if (callback != null)
		{
			callback();
		}
		this.Callback = null;
	}

	// Token: 0x060014B8 RID: 5304 RVA: 0x0007D198 File Offset: 0x0007B398
	private void Clear()
	{
		this.ResetPreview();
		try
		{
			if (this.currentFrame != null && ((double)this.currentFrame.FadeHoldAfterEndTime > 0.001 || (double)this.currentFrame.FadeInAfterEndTime > 0.001))
			{
				UIFade instance = UIFade.Instance;
				float fadeHoldAfterEndTime = this.currentFrame.FadeHoldAfterEndTime;
				instance.FadeIn(this.currentFrame.FadeInAfterEndTime, fadeHoldAfterEndTime);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not locate dialog frame on close");
			Debug.LogError(ex.ToString());
		}
		this.currentFrame = null;
		if (this.loadRoutine != null)
		{
			base.StopCoroutine(this.loadRoutine);
			this.loadRoutine = null;
		}
		foreach (CutsceneCinema cutsceneCinema in this.cinematicMap.Values)
		{
			cutsceneCinema.CinematicComplete = (Action)Delegate.Remove(cutsceneCinema.CinematicComplete, new Action(this.OnCinematicComplete));
			cutsceneCinema.StopCutscene();
			cutsceneCinema.SetCameraLayers(-1);
		}
		this.cinematicMap.Clear();
		this.cinematicCharMap.Clear();
		DialogueOverlay.Close();
		Loader.close();
		this.CamSlot.StopMove();
		this.CamSlot.StopOrbit();
		this.StopActionTimers();
		this.StopMarkerJump();
		this.StopLerp();
		this.StopExtras();
		this.CamSlot.ResetLighting();
		this.HideMapCopies(false);
		base.StartCoroutine(this.CleanupMusic());
		base.StopCoroutine("RunLoader");
		base.StopCoroutine("RunDialogue");
		base.StopCoroutine("StartTimeout");
		this.SlotManager.ClearObjects();
		DialoguePlayerCopy.Release();
		UnityEngine.Object.Destroy(this.Container);
		this.Container = new GameObject("Container");
		this.Container.transform.parent = base.transform;
		this.CamSlot.ActiveCam.gameObject.SetActive(false);
		this.EnableCams(false);
		this.inprogress = false;
		this.isPreLoaded = false;
		this.isLoading = false;
		this.DialogueID = -1;
		DialogueSlotManager.LoadErrorMsg = null;
		Resources.UnloadUnusedAssets();
		LoaderScreenie.Close();
		Action closed = DialogueSlotManager.Closed;
		if (closed == null)
		{
			return;
		}
		closed();
	}

	// Token: 0x04000E62 RID: 3682
	private static readonly JsonSerializerSettings EditJson = new JsonSerializerSettings
	{
		ContractResolver = new DialogueSlotManager.EditContractResolver()
	};

	// Token: 0x04000E63 RID: 3683
	private const int MaxUndo = 100;

	// Token: 0x04000E64 RID: 3684
	private string editOriginal;

	// Token: 0x04000E65 RID: 3685
	private readonly List<string> undoStack = new List<string>();

	// Token: 0x04000E66 RID: 3686
	private readonly List<string> redoStack = new List<string>();

	// Token: 0x04000E67 RID: 3687
	private readonly HashSet<int> editedFrames = new HashSet<int>();

	// Token: 0x04000E68 RID: 3688
	private readonly List<int> deletedFrames = new List<int>();

	// Token: 0x04000E69 RID: 3689
	private bool orderEdited;

	// Token: 0x04000E6A RID: 3690
	private bool settingsEdited;

	// Token: 0x04000E6B RID: 3691
	private bool charactersEdited;

	// Token: 0x04000E6C RID: 3692
	private bool needsReload;

	// Token: 0x04000E6D RID: 3693
	private List<DialogueCharacter> previewRawCharacters;

	// Token: 0x04000E6E RID: 3694
	private DialogueOutline previewReloadOutline;

	// Token: 0x04000E6F RID: 3695
	private DialogueSlotManager.CarriedEdits carriedEdits;

	// Token: 0x04000E70 RID: 3696
	private string mapSoundTrack;

	// Token: 0x04000E71 RID: 3697
	private string shownSoundTrack;

	// Token: 0x04000E72 RID: 3698
	private DialogueSceneType shownSceneType = (DialogueSceneType)(-1);

	// Token: 0x04000E73 RID: 3699
	private string shownBackground;

	// Token: 0x04000E74 RID: 3700
	private readonly Dictionary<int, int> loadedSlotNpcs = new Dictionary<int, int>();

	// Token: 0x04000E75 RID: 3701
	private static List<DialogueShot> previewShots;

	// Token: 0x04000E76 RID: 3702
	private static bool previewShotsLoading;

	// Token: 0x04000E78 RID: 3704
	public static readonly string[] CompleteActionTypes = new string[]
	{
		"CTADialogue",
		"CTARandomDialogue",
		"CTACinematic",
		"CTAVideo",
		"CTAQuestLoad",
		"CTACompleteQuest",
		"CTADungeonLoad",
		"CTATransfer",
		"CTATransferMap",
		"CTATransferRandom",
		"CTAShop",
		"CTACraftShop",
		"CTAIAPStore",
		"CTALoadClassUI",
		"CTATutorial",
		"CTASetBitFlag"
	};

	// Token: 0x04000E79 RID: 3705
	private const string LocalShotsFile = "DialogueShots.json";

	// Token: 0x04000E7A RID: 3706
	private const float EffectScanSeconds = 30f;

	// Token: 0x04000E7B RID: 3707
	private readonly Dictionary<string, Vector3> previewLookPoints = new Dictionary<string, Vector3>();

	// Token: 0x04000E7C RID: 3708
	private readonly Dictionary<string, Vector3> previewLookFixed = new Dictionary<string, Vector3>();

	// Token: 0x04000E7D RID: 3709
	public const float DefaultLookBlend = 0.4f;

	// Token: 0x04000E7E RID: 3710
	private readonly Dictionary<string, DialogueSlotManager.PreviewEffect> previewEffects = new Dictionary<string, DialogueSlotManager.PreviewEffect>();

	// Token: 0x04000E7F RID: 3711
	public const int NewFrameIDBase = 2000000000;

	// Token: 0x04000E80 RID: 3712
	private static readonly HashSet<string> ResetKeeps = new HashSet<string>
	{
		"ID",
		"SlotData",
		"ShotGroupID",
		"dialogueScenePosition",
		"dialogueSceneRotation"
	};

	// Token: 0x04000E81 RID: 3713
	public const string BackgroundFolder = "dialogues";

	// Token: 0x04000E82 RID: 3714
	public const string StillFolder = "dialoguestills";

	// Token: 0x04000E83 RID: 3715
	private readonly Dictionary<string, List<string>> imageLists = new Dictionary<string, List<string>>();

	// Token: 0x04000E84 RID: 3716
	private readonly HashSet<string> imageListsLoading = new HashSet<string>();

	// Token: 0x04000E85 RID: 3717
	private readonly Dictionary<string, string> imageListErrors = new Dictionary<string, string>();

	// Token: 0x04000E86 RID: 3718
	private readonly Dictionary<string, Texture2D> stills = new Dictionary<string, Texture2D>();

	// Token: 0x04000E87 RID: 3719
	private readonly HashSet<string> stillsLoading = new HashSet<string>();

	// Token: 0x04000E88 RID: 3720
	private const float LineNeutral = 0.05f;

	// Token: 0x04000E89 RID: 3721
	private const float LineCentral = 0.15f;

	// Token: 0x04000E90 RID: 3728
	public readonly List<DialogueSlotManager.PreviewFrame> PreviewTimeline = new List<DialogueSlotManager.PreviewFrame>();

	// Token: 0x04000E91 RID: 3729
	private readonly Dictionary<int, int> previewChoices = new Dictionary<int, int>();

	// Token: 0x04000E92 RID: 3730
	private readonly Dictionary<int, float> previewLengths = new Dictionary<int, float>();

	// Token: 0x04000E93 RID: 3731
	private readonly Dictionary<int, DialogueSlotManager.PreviewSnapshot> previewEnds = new Dictionary<int, DialogueSlotManager.PreviewSnapshot>();

	// Token: 0x04000E94 RID: 3732
	private DialogueSlotManager.PreviewSnapshot previewInitial;

	// Token: 0x04000E95 RID: 3733
	private int previewApplied = -1;

	// Token: 0x04000E96 RID: 3734
	private float previewLocal;

	// Token: 0x04000E97 RID: 3735
	private bool previewWasLive;

	// Token: 0x04000E98 RID: 3736
	private string previewCutscene;

	// Token: 0x04000E99 RID: 3737
	private string previewText;

	// Token: 0x04000E9A RID: 3738
	private string previewLoadKey;

	// Token: 0x04000E9B RID: 3739
	private int previewDialogue = -1;

	// Token: 0x04000E9C RID: 3740
	private Coroutine previewRefetch;

	// Token: 0x04000E9D RID: 3741
	private const float PreviewStep = 0.016666668f;

	// Token: 0x04000E9E RID: 3742
	private const float MinFrameLength = 0.05f;

	// Token: 0x04000E9F RID: 3743
	private const float DefaultPreviewLength = 2f;

	// Token: 0x04000EA1 RID: 3745
	private bool sceneCameraOn;

	// Token: 0x04000EA2 RID: 3746
	private Vector3?[] previewGaits = new Vector3?[0];

	// Token: 0x04000EA3 RID: 3747
	private const int MaxSaveMessageBytes = 15000;

	// Token: 0x04000EA4 RID: 3748
	private static readonly JsonSerializerSettings SaveMessageJson = new JsonSerializerSettings
	{
		DefaultValueHandling = DefaultValueHandling.Ignore,
		NullValueHandling = NullValueHandling.Ignore
	};

	// Token: 0x04000EA5 RID: 3749
	private RequestSaveDialogue saveSending;

	// Token: 0x04000EA6 RID: 3750
	private ResponseSaveDialogue saveResponse;

	// Token: 0x04000EA7 RID: 3751
	private bool saveOk;

	// Token: 0x04000EA8 RID: 3752
	private int saveTag;

	// Token: 0x04000EA9 RID: 3753
	private int saveGeneration;

	// Token: 0x04000EAA RID: 3754
	private Dictionary<int, string> saveSentKeys;

	// Token: 0x04000EAB RID: 3755
	private string refetchStatus;

	// Token: 0x04000EAC RID: 3756
	private const float SaveTimeoutSeconds = 20f;

	// Token: 0x04000EAF RID: 3759
	private int createTag;

	// Token: 0x04000EB0 RID: 3760
	private Action<ResponseSaveDialogue> createDone;

	// Token: 0x04000EB1 RID: 3761
	public DialogueBGSlot BGSlot;

	// Token: 0x04000EB2 RID: 3762
	public DialogueCameraSlot CamSlot;

	// Token: 0x04000EB3 RID: 3763
	public DialogueSlotPositioner SlotManager;

	// Token: 0x04000EB4 RID: 3764
	private bool nextframe;

	// Token: 0x04000EB5 RID: 3765
	private bool skipRequested;

	// Token: 0x04000EB6 RID: 3766
	private int skipToIndex = -1;

	// Token: 0x04000EB7 RID: 3767
	private DialogueChoice pickedChoice;

	// Token: 0x04000EB8 RID: 3768
	private List<string> choiceActions = new List<string>();

	// Token: 0x04000EB9 RID: 3769
	private bool inprogress;

	// Token: 0x04000EBA RID: 3770
	private int DialogueID = -1;

	// Token: 0x04000EBB RID: 3771
	private DialogueOutline dialogueOutline;

	// Token: 0x04000EBC RID: 3772
	private Action Callback;

	// Token: 0x04000EBF RID: 3775
	public GameObject MusicPlayerGO;

	// Token: 0x04000EC0 RID: 3776
	private AssetBundleLoader soundtrackloader;

	// Token: 0x04000EC1 RID: 3777
	private AssetBundleLoader bgstageLoader;

	// Token: 0x04000EC2 RID: 3778
	private List<Camera> dialogueCams = new List<Camera>();

	// Token: 0x04000EC3 RID: 3779
	private Camera _uicamera;

	// Token: 0x04000EC4 RID: 3780
	private int _cameraMask;

	// Token: 0x04000EC5 RID: 3781
	private Dictionary<string, CutsceneCinema> cinematicMap = new Dictionary<string, CutsceneCinema>();

	// Token: 0x04000EC6 RID: 3782
	private Dictionary<string, List<GameObject>> cinematicCharMap = new Dictionary<string, List<GameObject>>();

	// Token: 0x04000EC7 RID: 3783
	private bool isLoading;

	// Token: 0x04000EC8 RID: 3784
	private bool isPreLoaded;

	// Token: 0x04000EC9 RID: 3785
	private bool timeout = true;

	// Token: 0x04000ECA RID: 3786
	private bool loadFailed;

	// Token: 0x04000ECB RID: 3787
	private Coroutine loadRoutine;

	// Token: 0x04000ECC RID: 3788
	private bool skipCompleteAction;

	// Token: 0x04000ECD RID: 3789
	private int endSoundTrackID;

	// Token: 0x04000ECE RID: 3790
	private int curFrame;

	// Token: 0x04000ECF RID: 3791
	private string loadErrorMsg;

	// Token: 0x04000ED0 RID: 3792
	public static int ReloadID = -1;

	// Token: 0x04000ED1 RID: 3793
	public static int ReloadFrame = 0;

	// Token: 0x04000ED2 RID: 3794
	public GameObject Container;

	// Token: 0x04000ED3 RID: 3795
	private static DialogueSlotManager mInstance;

	// Token: 0x04000ED4 RID: 3796
	private int SkipToFrame;

	// Token: 0x04000ED5 RID: 3797
	private DialogueFrame currentFrame;

	// Token: 0x04000ED6 RID: 3798
	private bool lastFrameDialogOnly;

	// Token: 0x04000ED7 RID: 3799
	private Coroutine lerpRoutine;

	// Token: 0x04000ED8 RID: 3800
	private float lerpShotEnd;

	// Token: 0x04000ED9 RID: 3801
	private float lerpSlotsEnd;

	// Token: 0x04000EDA RID: 3802
	private Vector3 lerpCamPos;

	// Token: 0x04000EDB RID: 3803
	private Quaternion lerpCamRot;

	// Token: 0x04000EDC RID: 3804
	private float lerpCamFov;

	// Token: 0x04000EDD RID: 3805
	private readonly Dictionary<int, Pose> lerpSlotStart = new Dictionary<int, Pose>();

	// Token: 0x04000EDE RID: 3806
	private const float OrbitChestHeight = 1.2f;

	// Token: 0x04000EDF RID: 3807
	private readonly Dictionary<Camera, int> defaultCameraMasks = new Dictionary<Camera, int>();

	// Token: 0x04000EE0 RID: 3808
	private readonly List<Renderer> hiddenMapCopies = new List<Renderer>();

	// Token: 0x04000EE1 RID: 3809
	private readonly List<Coroutine> actionTimers = new List<Coroutine>();

	// Token: 0x04000EE2 RID: 3810
	private static readonly List<KeyValuePair<string, Texture2D>> backgroundCache = new List<KeyValuePair<string, Texture2D>>();

	// Token: 0x04000EE3 RID: 3811
	private GameObject stage;

	// Token: 0x04000EE4 RID: 3812
	private static bool cinemaTypesWarming;

	// Token: 0x04000EE5 RID: 3813
	private const float PlayerCopyPrewarmDelay = 2f;

	// Token: 0x04000EE6 RID: 3814
	private static readonly Dictionary<int, EntityAsset> npcAssetCache = new Dictionary<int, EntityAsset>();

	// Token: 0x04000EE7 RID: 3815
	private static int npcAssetCacheMap = int.MinValue;

	// Token: 0x04000EE8 RID: 3816
	private readonly Dictionary<int, string> slotNames = new Dictionary<int, string>();

	// Token: 0x04000EE9 RID: 3817
	private bool choicesShown;

	// Token: 0x04000EEA RID: 3818
	private readonly List<int> shownChoices = new List<int>();

	// Token: 0x04000EEB RID: 3819
	private Coroutine markerJump;

	// Token: 0x02000A1D RID: 2589
	private class EditContractResolver : DefaultContractResolver
	{
		// Token: 0x060041C4 RID: 16836 RVA: 0x001AB140 File Offset: 0x001A9340
		protected override JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
		{
			JsonProperty jsonProperty = base.CreateProperty(member, memberSerialization);
			if (member is PropertyInfo && (member.DeclaringType.Namespace == "UnityEngine" || !jsonProperty.Writable))
			{
				jsonProperty.ShouldSerialize = ((object _) => false);
			}
			return jsonProperty;
		}
	}

	// Token: 0x02000A1E RID: 2590
	public class DialogueSettings
	{
		// Token: 0x04004049 RID: 16457
		public string Name;

		// Token: 0x0400404A RID: 16458
		public string About;

		// Token: 0x0400404B RID: 16459
		public string BackgroundImage;

		// Token: 0x0400404C RID: 16460
		public string CompleteAction;

		// Token: 0x0400404D RID: 16461
		public string SoundTrack;

		// Token: 0x0400404E RID: 16462
		public BundleInfo SoundTrackBundle;

		// Token: 0x0400404F RID: 16463
		public int SoundTrackID;

		// Token: 0x04004050 RID: 16464
		public int EndSoundTrackID;

		// Token: 0x04004051 RID: 16465
		public DialogueSceneType SceneType;

		// Token: 0x04004052 RID: 16466
		public DialogueLightingType LightingType;

		// Token: 0x04004053 RID: 16467
		public List<DialogueSlotManager.CharacterStart> Starts;
	}

	// Token: 0x02000A1F RID: 2591
	public class CharacterStart
	{
		// Token: 0x04004054 RID: 16468
		public int SlotID;

		// Token: 0x04004055 RID: 16469
		public int NPCID;

		// Token: 0x04004056 RID: 16470
		public ComVector3 Offset;

		// Token: 0x04004057 RID: 16471
		public ComVector3 Rotation;

		// Token: 0x04004058 RID: 16472
		public float Scale;

		// Token: 0x04004059 RID: 16473
		public string NameOverride;
	}

	// Token: 0x02000A20 RID: 2592
	private class EditState
	{
		// Token: 0x0400405A RID: 16474
		public DialogueSlotManager.DialogueSettings Settings;

		// Token: 0x0400405B RID: 16475
		public DialogueFrame[] Frames;
	}

	// Token: 0x02000A21 RID: 2593
	private class CarriedEdits
	{
		// Token: 0x0400405C RID: 16476
		public string Original;

		// Token: 0x0400405D RID: 16477
		public List<string> Undo;

		// Token: 0x0400405E RID: 16478
		public List<string> Redo;
	}

	// Token: 0x02000A22 RID: 2594
	private class PreviewEffect
	{
		// Token: 0x0400405F RID: 16479
		public GameObject Go;

		// Token: 0x04004060 RID: 16480
		public bool Playing;

		// Token: 0x04004061 RID: 16481
		public bool Seen;
	}

	// Token: 0x02000A23 RID: 2595
	public class LineCrossing
	{
		// Token: 0x04004062 RID: 16482
		public int P;

		// Token: 0x04004063 RID: 16483
		public int SlotA;

		// Token: 0x04004064 RID: 16484
		public int SlotB;

		// Token: 0x04004065 RID: 16485
		public bool Major;

		// Token: 0x04004066 RID: 16486
		public string Text;
	}

	// Token: 0x02000A24 RID: 2596
	public class PreviewFrame
	{
		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x060041CC RID: 16844 RVA: 0x001AB1DB File Offset: 0x001A93DB
		public float Length
		{
			get
			{
				return this.FadeIn + this.Body + this.FadeOut;
			}
		}

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x060041CD RID: 16845 RVA: 0x001AB1F1 File Offset: 0x001A93F1
		public float End
		{
			get
			{
				return this.Start + this.Length;
			}
		}

		// Token: 0x04004067 RID: 16487
		public int Index;

		// Token: 0x04004068 RID: 16488
		public float Start;

		// Token: 0x04004069 RID: 16489
		public float FadeIn;

		// Token: 0x0400406A RID: 16490
		public float Body;

		// Token: 0x0400406B RID: 16491
		public float FadeOut;

		// Token: 0x0400406C RID: 16492
		public float CutsceneOffset;

		// Token: 0x0400406D RID: 16493
		public bool PreviewLength;

		// Token: 0x0400406E RID: 16494
		public bool LerpIn;
	}

	// Token: 0x02000A25 RID: 2597
	private struct PreviewPose
	{
		// Token: 0x0400406F RID: 16495
		public bool Exists;

		// Token: 0x04004070 RID: 16496
		public bool Active;

		// Token: 0x04004071 RID: 16497
		public Vector3 Position;

		// Token: 0x04004072 RID: 16498
		public Vector3 Scale;

		// Token: 0x04004073 RID: 16499
		public Quaternion Rotation;
	}

	// Token: 0x02000A26 RID: 2598
	private class PreviewSnapshot
	{
		// Token: 0x04004074 RID: 16500
		public DialogueSlotManager.PreviewPose Stage;

		// Token: 0x04004075 RID: 16501
		public DialogueSlotManager.PreviewPose Camera;

		// Token: 0x04004076 RID: 16502
		public float Fov;

		// Token: 0x04004077 RID: 16503
		public DialogueSlotManager.PreviewPose[] Slots;

		// Token: 0x04004078 RID: 16504
		public DialogueSlotManager.PreviewPose[] Characters;
	}

	// Token: 0x02000A27 RID: 2599
	private class PreviewMove
	{
		// Token: 0x04004079 RID: 16505
		public int Slot;

		// Token: 0x0400407A RID: 16506
		public float At;

		// Token: 0x0400407B RID: 16507
		public float Delay;

		// Token: 0x0400407C RID: 16508
		public DialogueFrameTransition Trans;

		// Token: 0x0400407D RID: 16509
		public float Start;

		// Token: 0x0400407E RID: 16510
		public SlotPosition Shot;

		// Token: 0x0400407F RID: 16511
		public bool Started;

		// Token: 0x04004080 RID: 16512
		public bool Done;

		// Token: 0x04004081 RID: 16513
		public Vector3 StartPos;

		// Token: 0x04004082 RID: 16514
		public Vector3 EndPos;

		// Token: 0x04004083 RID: 16515
		public Quaternion StartRot;

		// Token: 0x04004084 RID: 16516
		public Quaternion EndRot;

		// Token: 0x04004085 RID: 16517
		public float StartFov;

		// Token: 0x04004086 RID: 16518
		public bool AutoGait;

		// Token: 0x04004087 RID: 16519
		public bool AutoFace;
	}
}
