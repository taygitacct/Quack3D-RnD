using System;
using System.Collections;
using UnityEngine;

// Token: 0x020001AB RID: 427
public class RoutineRunner : MonoBehaviour
{
	// Token: 0x06000721 RID: 1825 RVA: 0x000230B0 File Offset: 0x000212B0
	private void Awake()
	{
		if (RoutineRunner.Instance != null)
		{
			UnityEngine.Object.Destroy(this);
			return;
		}
		RoutineRunner.Instance = this;
	}

	// Token: 0x06000722 RID: 1826 RVA: 0x000230CC File Offset: 0x000212CC
	public void RunCoroutine(float delay, Action action)
	{
		base.StartCoroutine(this.RunCoroutine_R(delay, action));
	}

	// Token: 0x06000723 RID: 1827 RVA: 0x000230DD File Offset: 0x000212DD
	private IEnumerator RunCoroutine_R(float delay, Action action)
	{
		yield return new WaitForSeconds(delay);
		action();
		yield break;
	}

	// Token: 0x040005ED RID: 1517
	public static RoutineRunner Instance;
}
