using System;
using StatCurves.LiveEvents;
using UnityEngine;

// Token: 0x020003B4 RID: 948
public class UILiveEventCommandVector : UILiveEventCommandData
{
	// Token: 0x06001F10 RID: 7952 RVA: 0x000BF65C File Offset: 0x000BD85C
	public void Show(LiveEventCommand cmd, LiveEventVector3 vector, int vectorID)
	{
		this.FieldID = vectorID;
		this.Label.text = vector.DisplayName;
		if (cmd.ShowDefault)
		{
			this.X.value = 0.0.ToString();
			this.Y.value = 0.0.ToString();
			this.Z.value = 0.0.ToString();
		}
		else
		{
			this.X.value = cmd.LiveEvent.GetFloat(cmd.Schema, cmd.CommandIndex, vector.XFieldID).ToString();
			this.Y.value = cmd.LiveEvent.GetFloat(cmd.Schema, cmd.CommandIndex, vector.YFieldID).ToString();
			this.Z.value = cmd.LiveEvent.GetFloat(cmd.Schema, cmd.CommandIndex, vector.ZFieldID).ToString();
		}
		base.gameObject.SetActive(true);
		Action onUpdate = this.OnUpdate;
		if (onUpdate == null)
		{
			return;
		}
		onUpdate();
	}

	// Token: 0x06001F11 RID: 7953 RVA: 0x000BF790 File Offset: 0x000BD990
	public void Show(LiveEventCommand cmd, Vector3 vector)
	{
		this.X.value = vector.x.ToString();
		this.Y.value = vector.y.ToString();
		this.Z.value = vector.z.ToString();
	}

	// Token: 0x04001836 RID: 6198
	public UILabel Label;

	// Token: 0x04001837 RID: 6199
	public UIInput X;

	// Token: 0x04001838 RID: 6200
	public UIInput Y;

	// Token: 0x04001839 RID: 6201
	public UIInput Z;

	// Token: 0x0400183A RID: 6202
	public Action OnUpdate;
}
