using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000760 RID: 1888
public class UINpcNotification : MonoBehaviour
{
	// Token: 0x060036AE RID: 13998 RVA: 0x0017F42D File Offset: 0x0017D62D
	private void Awake()
	{
		UINpcNotification.Instance = this;
	}

	// Token: 0x060036AF RID: 13999 RVA: 0x0017F435 File Offset: 0x0017D635
	private void QueueLabel(string npcName, string npcDialogue)
	{
		this.labels.Add(new UINpcNotification.NPCNotification(npcName, npcDialogue));
		if (this.coroutine == null)
		{
			this.StartQueue();
		}
	}

	// Token: 0x060036B0 RID: 14000 RVA: 0x0017F457 File Offset: 0x0017D657
	private void StartQueue()
	{
		this.coroutine = base.StartCoroutine(this.ShowNotification());
	}

	// Token: 0x060036B1 RID: 14001 RVA: 0x0017F46B File Offset: 0x0017D66B
	private IEnumerator ShowNotification()
	{
		UINpcNotification.NPCNotification npcnotification = this.labels.First<UINpcNotification.NPCNotification>();
		this.npcName.text = npcnotification.npcName;
		this.npcDialogue.text = npcnotification.npcDialogue;
		this.labels.RemoveAt(0);
		this.panel.alpha = 0f;
		for (;;)
		{
			this.panel.alpha += Time.deltaTime * 1.75f;
			if (this.panel.alpha >= 1f)
			{
				break;
			}
			yield return null;
		}
		this.panel.alpha = 1f;
		yield return new WaitForSeconds(3f);
		this.coroutine = base.StartCoroutine(this.HideNotification());
		yield break;
	}

	// Token: 0x060036B2 RID: 14002 RVA: 0x0017F47A File Offset: 0x0017D67A
	private IEnumerator HideNotification()
	{
		this.panel.alpha = 1f;
		for (;;)
		{
			this.panel.alpha -= Time.deltaTime * 3f;
			if (this.panel.alpha <= 0f)
			{
				break;
			}
			yield return null;
		}
		this.panel.alpha = 0f;
		if (this.labels.Count > 0)
		{
			this.StartQueue();
		}
		else
		{
			this.coroutine = null;
		}
		yield break;
	}

	// Token: 0x060036B3 RID: 14003 RVA: 0x0017F489 File Offset: 0x0017D689
	public static void Show(string npcName, string npcDialogue)
	{
		if (UINpcNotification.Instance == null)
		{
			UINpcNotification.CreateInstance();
		}
		UINpcNotification.Instance.QueueLabel(npcName, npcDialogue);
	}

	// Token: 0x060036B4 RID: 14004 RVA: 0x0017F4AA File Offset: 0x0017D6AA
	private static UINpcNotification CreateInstance()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/NpcNotification"), UIManager.Instance.transform);
		gameObject.name = "NPC Notification";
		return gameObject.GetComponent<UINpcNotification>();
	}

	// Token: 0x04003493 RID: 13459
	private static UINpcNotification Instance;

	// Token: 0x04003494 RID: 13460
	[SerializeField]
	private UILabel npcName;

	// Token: 0x04003495 RID: 13461
	[SerializeField]
	private UILabel npcDialogue;

	// Token: 0x04003496 RID: 13462
	[SerializeField]
	private UIPanel panel;

	// Token: 0x04003497 RID: 13463
	private Coroutine coroutine;

	// Token: 0x04003498 RID: 13464
	private List<UINpcNotification.NPCNotification> labels = new List<UINpcNotification.NPCNotification>();

	// Token: 0x02000E06 RID: 3590
	private struct NPCNotification
	{
		// Token: 0x06004DDE RID: 19934 RVA: 0x001D129D File Offset: 0x001CF49D
		public NPCNotification(string npcName, string npcDialogue)
		{
			this.npcName = npcName;
			this.npcDialogue = npcDialogue;
		}

		// Token: 0x04005340 RID: 21312
		public string npcName;

		// Token: 0x04005341 RID: 21313
		public string npcDialogue;
	}
}
