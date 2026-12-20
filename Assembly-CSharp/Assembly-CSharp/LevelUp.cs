using System;
using UnityEngine;

// Token: 0x020005E5 RID: 1509
public class LevelUp : MonoBehaviour
{
	// Token: 0x060025B5 RID: 9653 RVA: 0x000DCC14 File Offset: 0x000DAE14
	public static void Show()
	{
		UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/LevelUp"), UIManager.Instance.transform);
	}

	// Token: 0x060025B6 RID: 9654 RVA: 0x000DCC30 File Offset: 0x000DAE30
	public void Remove()
	{
		Game.Instance.uigame.ShowNewStatsButton();
		UnityEngine.Object.Destroy(base.transform.parent.gameObject);
	}

	// Token: 0x060025B7 RID: 9655 RVA: 0x000DCC58 File Offset: 0x000DAE58
	private void StartTween()
	{
		TweenPosition component = this.dragonOpenMouth.GetComponent<TweenPosition>();
		TweenScale component2 = this.dragonOpenMouth.GetComponent<TweenScale>();
		TweenAlpha component3 = this.dragonOpenMouth.GetComponent<TweenAlpha>();
		component.to = this.dragonOpenMouth.transform.parent.InverseTransformPoint(Game.Instance.uigame.targetPositionForLevelUpDragon.position);
		component.from = this.dragonOpenMouth.transform.localPosition;
		component.enabled = true;
		base.transform.GetComponent<Animator>().enabled = false;
		component.PlayForward();
		component2.PlayForward();
		component3.PlayForward();
	}

	// Token: 0x060025B8 RID: 9656 RVA: 0x000DCCF6 File Offset: 0x000DAEF6
	private void ActivateParticles()
	{
	}

	// Token: 0x060025B9 RID: 9657 RVA: 0x000DCCF8 File Offset: 0x000DAEF8
	public void ShowUINButtonForNewStats()
	{
		Game.Instance.uigame.ShowNewStatsButton();
	}

	// Token: 0x0400239C RID: 9116
	public GameObject dragonOpenMouth;
}
