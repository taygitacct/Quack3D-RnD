using System;
using UnityEngine;

// Token: 0x02000242 RID: 578
public class FPSController : MonoBehaviour
{
	// Token: 0x06000FCF RID: 4047 RVA: 0x0005CE08 File Offset: 0x0005B008
	private void Start()
	{
	}

	// Token: 0x06000FD0 RID: 4048 RVA: 0x0005CE0C File Offset: 0x0005B00C
	private void Update()
	{
		this.CamAnimator.SetBool("Running", Input.GetKey(KeyCode.W));
		this.WeaponAnimator.SetBool("Fire", Input.GetKey(KeyCode.Space));
		if (Input.GetKey(KeyCode.W))
		{
			base.transform.position = base.transform.position + base.transform.forward * this.moveSpeed * Time.deltaTime;
		}
	}

	// Token: 0x04000B90 RID: 2960
	public Animator CamAnimator;

	// Token: 0x04000B91 RID: 2961
	public Animator WeaponAnimator;

	// Token: 0x04000B92 RID: 2962
	public float moveSpeed;
}
