using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200071D RID: 1821
public abstract class TextureCompositor : MonoBehaviour
{
	// Token: 0x060034A6 RID: 13478 RVA: 0x00171A30 File Offset: 0x0016FC30
	public static TextureCompositor Init(Transform parent, bool isBlit)
	{
		GameObject gameObject;
		if (isBlit)
		{
			gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("CompositorBlit/BlitCompositor"));
		}
		else
		{
			gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("Compositor/OrthoCompositor"));
		}
		gameObject.name = "Compositor";
		gameObject.transform.SetParent(parent, false);
		return gameObject.GetComponent<TextureCompositor>();
	}

	// Token: 0x060034A7 RID: 13479 RVA: 0x00171A80 File Offset: 0x0016FC80
	public void Composite(CompositorRequest cr)
	{
		Debug.Log("Add Composite request");
		this.requests.Enqueue(cr);
	}

	// Token: 0x060034A8 RID: 13480
	public abstract IEnumerator FinalizeJob(CompositorRequest cr);

	// Token: 0x060034A9 RID: 13481 RVA: 0x00171A98 File Offset: 0x0016FC98
	private void Start()
	{
	}

	// Token: 0x060034AA RID: 13482 RVA: 0x00171A9A File Offset: 0x0016FC9A
	private void Update()
	{
		while (this.requests.Count > 0)
		{
			base.StartCoroutine("FinalizeJob", this.requests.Dequeue());
		}
	}

	// Token: 0x04003273 RID: 12915
	public static TextureCompositor Instance;

	// Token: 0x04003274 RID: 12916
	public Queue<CompositorRequest> requests = new Queue<CompositorRequest>();

	// Token: 0x02000DE2 RID: 3554
	public enum Region
	{
		// Token: 0x040052A5 RID: 21157
		Helm,
		// Token: 0x040052A6 RID: 21158
		Hair,
		// Token: 0x040052A7 RID: 21159
		BackHair,
		// Token: 0x040052A8 RID: 21160
		Weapon,
		// Token: 0x040052A9 RID: 21161
		Back,
		// Token: 0x040052AA RID: 21162
		Full,
		// Token: 0x040052AB RID: 21163
		Shield,
		// Token: 0x040052AC RID: 21164
		Armor,
		// Token: 0x040052AD RID: 21165
		FrontArm,
		// Token: 0x040052AE RID: 21166
		FrontForeArm,
		// Token: 0x040052AF RID: 21167
		FrontThigh,
		// Token: 0x040052B0 RID: 21168
		FrontCalf,
		// Token: 0x040052B1 RID: 21169
		FrontFoot,
		// Token: 0x040052B2 RID: 21170
		Belt,
		// Token: 0x040052B3 RID: 21171
		Torso,
		// Token: 0x040052B4 RID: 21172
		BackArm,
		// Token: 0x040052B5 RID: 21173
		BackForeArm,
		// Token: 0x040052B6 RID: 21174
		BackThigh,
		// Token: 0x040052B7 RID: 21175
		BackCalf,
		// Token: 0x040052B8 RID: 21176
		BackFoot
	}
}
