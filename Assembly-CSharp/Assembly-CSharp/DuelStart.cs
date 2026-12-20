using System;
using UnityEngine;

// Token: 0x020005D2 RID: 1490
public class DuelStart : MonoBehaviour
{
	// Token: 0x06002530 RID: 9520 RVA: 0x000D9FB2 File Offset: 0x000D81B2
	public static void Show()
	{
		UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/DuelStart"), UIManager.Instance.transform);
	}

	// Token: 0x06002531 RID: 9521 RVA: 0x000D9FCE File Offset: 0x000D81CE
	private void Start()
	{
		this.ParticleSystem.gameObject.SetActive(false);
		base.InvokeRepeating("CountDown", 1f, 1f);
	}

	// Token: 0x06002532 RID: 9522 RVA: 0x000D9FF8 File Offset: 0x000D81F8
	private void CountDown()
	{
		this.CounterTime--;
		this.CounterText.text = this.CounterTime.ToString();
		if (this.CounterTime <= 0)
		{
			this.Anime.SetBool("Start", true);
			this.ActivateParticles();
			this.CounterText.text = "Duel!";
			base.Invoke("Remove", 0.5f);
		}
	}

	// Token: 0x06002533 RID: 9523 RVA: 0x000DA069 File Offset: 0x000D8269
	private void Remove()
	{
		UnityEngine.Object.Destroy(base.transform.parent.gameObject);
	}

	// Token: 0x06002534 RID: 9524 RVA: 0x000DA080 File Offset: 0x000D8280
	private void ActivateParticles()
	{
		this.ParticleSystem.gameObject.SetActive(true);
		this.ParticleSystem.Play();
	}

	// Token: 0x04002333 RID: 9011
	public int CounterTime;

	// Token: 0x04002334 RID: 9012
	public UILabel CounterText;

	// Token: 0x04002335 RID: 9013
	public Animator Anime;

	// Token: 0x04002336 RID: 9014
	public ParticleSystem ParticleSystem;
}
