using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace AQ3D.DialogueSystem
{
	// Token: 0x0200080C RID: 2060
	public class DialogueActionExtras
	{
		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x060038E9 RID: 14569 RVA: 0x00186A34 File Offset: 0x00184C34
		[JsonIgnore]
		public bool IsEmpty
		{
			get
			{
				return this.LookAt == null && this.Effect == null && this.Focus == null && this.Bloom == null && this.Vignette == null && this.Still == null && !this.AutoGait && !this.AutoFace;
			}
		}

		// Token: 0x060038EA RID: 14570 RVA: 0x00186A84 File Offset: 0x00184C84
		public static DialogueActionExtras Get(DialogueFrameAction action)
		{
			if (action == null || string.IsNullOrEmpty(action.ActionData))
			{
				return null;
			}
			DialogueActionExtras dialogueActionExtras;
			if (DialogueActionExtras.parsed.TryGetValue(action.ActionData, out dialogueActionExtras))
			{
				return dialogueActionExtras;
			}
			try
			{
				dialogueActionExtras = JsonConvert.DeserializeObject<DialogueActionExtras>(action.ActionData);
			}
			catch (Exception ex)
			{
				Debug.LogWarning("Dialogue action data isn't readable (" + ex.Message + "): " + action.ActionData);
				dialogueActionExtras = null;
			}
			if (DialogueActionExtras.parsed.Count > 500)
			{
				DialogueActionExtras.parsed.Clear();
			}
			DialogueActionExtras.parsed[action.ActionData] = dialogueActionExtras;
			return dialogueActionExtras;
		}

		// Token: 0x060038EB RID: 14571 RVA: 0x00186B2C File Offset: 0x00184D2C
		public static DialogueActionExtras Copy(DialogueFrameAction action)
		{
			DialogueActionExtras dialogueActionExtras = DialogueActionExtras.Get(action);
			if (dialogueActionExtras == null)
			{
				return new DialogueActionExtras();
			}
			return JsonConvert.DeserializeObject<DialogueActionExtras>(JsonConvert.SerializeObject(dialogueActionExtras, DialogueActionExtras.writeSettings));
		}

		// Token: 0x060038EC RID: 14572 RVA: 0x00186B59 File Offset: 0x00184D59
		public static void Set(DialogueFrameAction action, DialogueActionExtras extras)
		{
			action.ActionData = ((extras == null || extras.IsEmpty) ? null : JsonConvert.SerializeObject(extras, DialogueActionExtras.writeSettings));
		}

		// Token: 0x04003789 RID: 14217
		public DialogueLookAtData LookAt;

		// Token: 0x0400378A RID: 14218
		public DialogueEffectData Effect;

		// Token: 0x0400378B RID: 14219
		public DialogueFocusData Focus;

		// Token: 0x0400378C RID: 14220
		public DialogueBloomData Bloom;

		// Token: 0x0400378D RID: 14221
		public DialogueVignetteData Vignette;

		// Token: 0x0400378E RID: 14222
		public DialogueStillData Still;

		// Token: 0x0400378F RID: 14223
		public bool AutoGait;

		// Token: 0x04003790 RID: 14224
		public bool AutoFace;

		// Token: 0x04003791 RID: 14225
		private static readonly Dictionary<string, DialogueActionExtras> parsed = new Dictionary<string, DialogueActionExtras>();

		// Token: 0x04003792 RID: 14226
		private static readonly JsonSerializerSettings writeSettings = new JsonSerializerSettings
		{
			NullValueHandling = NullValueHandling.Ignore
		};
	}
}
