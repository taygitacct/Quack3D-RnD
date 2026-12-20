using System;
using UnityEngine;

// Token: 0x02000028 RID: 40
public class CameraMan : MonoBehaviour
{
	// Token: 0x0600011E RID: 286 RVA: 0x00009BC8 File Offset: 0x00007DC8
	private void Start()
	{
	}

	// Token: 0x0600011F RID: 287 RVA: 0x00009BCC File Offset: 0x00007DCC
	private void Update()
	{
		if (Input.GetKey(KeyCode.W))
		{
			base.transform.Translate(Vector3.forward * this.moveSpeed * Time.deltaTime);
		}
		if (Input.GetKey(KeyCode.A))
		{
			base.transform.Translate(Vector3.left * this.moveSpeed * Time.deltaTime);
		}
		if (Input.GetKey(KeyCode.S))
		{
			base.transform.Translate(Vector3.back * this.moveSpeed * Time.deltaTime);
		}
		if (Input.GetKey(KeyCode.D))
		{
			base.transform.Translate(Vector3.right * this.moveSpeed * Time.deltaTime);
		}
		float angle = Input.GetAxis("Mouse X") * 40f * Time.deltaTime;
		float angle2 = Input.GetAxis("Mouse Y") * -40f * Time.deltaTime;
		Quaternion lhs = Quaternion.AngleAxis(angle, Vector3.up);
		Quaternion rhs = Quaternion.AngleAxis(angle2, Vector3.right);
		if (Input.GetMouseButton(0))
		{
			base.transform.localRotation *= lhs * rhs;
		}
	}

	// Token: 0x04000106 RID: 262
	public float moveSpeed;
}
