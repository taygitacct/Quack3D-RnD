using System;
using AQ3D.DialogueSystem;
using UnityEngine;

// Token: 0x02000034 RID: 52
public class CutsceneNPC : MonoBehaviour
{
	// Token: 0x17000033 RID: 51
	// (get) Token: 0x06000173 RID: 371 RVA: 0x0000BFD5 File Offset: 0x0000A1D5
	public float NPCMappedID
	{
		get
		{
			return this.NPCMAPPEDID;
		}
	}

	// Token: 0x06000174 RID: 372 RVA: 0x0000BFDD File Offset: 0x0000A1DD
	public void SetMappedID(float f)
	{
		this.NPCMAPPEDID = f;
	}

	// Token: 0x06000175 RID: 373 RVA: 0x0000BFE8 File Offset: 0x0000A1E8
	public DialogueCharacter CreateCharacterData(string cutscenename, int id, int instanceid, bool isMulti = false)
	{
		this._char = new DialogueCharacter
		{
			CutsceneName = cutscenename,
			NPCID = id,
			OffsetY = (float)instanceid,
			SlotID = -1,
			Rotation = base.transform.eulerAngles,
			WorldPosition = base.transform.position
		};
		return this._char;
	}

	// Token: 0x04000133 RID: 307
	public int NPCID;

	// Token: 0x04000134 RID: 308
	private float NPCMAPPEDID;

	// Token: 0x04000135 RID: 309
	private DialogueCharacter _char;
}
