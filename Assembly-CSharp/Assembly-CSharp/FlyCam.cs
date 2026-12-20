using System;
using UnityEngine;

// Token: 0x020006FC RID: 1788
public class FlyCam : MonoBehaviour
{
	// Token: 0x06003409 RID: 13321 RVA: 0x0016CC1C File Offset: 0x0016AE1C
	private void Update()
	{
		if (UICamera.inputHasFocus)
		{
			return;
		}
		Input.GetMouseButtonDown(0);
		Input.GetMouseButtonUp(0);
		if (Input.GetMouseButtonDown(1))
		{
			this.isRotating = true;
		}
		if (Input.GetMouseButtonUp(1))
		{
			this.isRotating = false;
		}
		if (this.isRotating)
		{
			float y = base.transform.localEulerAngles.y + Input.GetAxis("Mouse X") * this.mouseSensitivity;
			this.rotationY += Input.GetAxis("Mouse Y") * this.mouseSensitivity;
			this.rotationY = Mathf.Clamp(this.rotationY, -90f, 90f);
			base.transform.localEulerAngles = new Vector3(-this.rotationY, y, 0f);
		}
		Vector3 vector = this.GetBaseInput();
		if (Input.GetKey(KeyCode.LeftShift))
		{
			this.totalRun += Time.deltaTime;
			vector = vector * this.totalRun * this.shiftAdd;
			vector.x = Mathf.Clamp(vector.x, -this.maxShift, this.maxShift);
			vector.y = Mathf.Clamp(vector.y, -this.maxShift, this.maxShift);
			vector.z = Mathf.Clamp(vector.z, -this.maxShift, this.maxShift);
			this.speedMultiplier = this.totalRun * this.shiftAdd * Time.deltaTime;
			this.speedMultiplier = Mathf.Clamp(this.speedMultiplier, -this.maxShift, this.maxShift);
		}
		else
		{
			this.totalRun = Mathf.Clamp(this.totalRun * 0.5f, 1f, 1000f);
			vector *= this.mainSpeed;
			this.speedMultiplier = this.mainSpeed * Time.deltaTime;
		}
		vector *= Time.deltaTime;
		Vector3 position = base.transform.position;
		base.transform.Translate(vector);
		position.x = base.transform.position.x;
		position.z = base.transform.position.z;
		position.y = base.transform.position.y;
		if (Input.GetKey(KeyCode.Q) || Input.GetKey(KeyCode.X))
		{
			position.y += -this.speedMultiplier;
		}
		if (Input.GetKey(KeyCode.E) || Input.GetKey(KeyCode.Space))
		{
			position.y += this.speedMultiplier;
		}
		base.transform.position = position;
	}

	// Token: 0x0600340A RID: 13322 RVA: 0x0016CEB0 File Offset: 0x0016B0B0
	public bool amIRotating()
	{
		return this.isRotating;
	}

	// Token: 0x0600340B RID: 13323 RVA: 0x0016CEB8 File Offset: 0x0016B0B8
	private Vector3 GetBaseInput()
	{
		Vector3 vector = default(Vector3);
		Input.GetMouseButtonDown(0);
		if (Input.GetKey(KeyCode.W))
		{
			vector += new Vector3(0f, 0f, 1f);
		}
		if (Input.GetKey(KeyCode.S))
		{
			vector += new Vector3(0f, 0f, -1f);
		}
		if (Input.GetKey(KeyCode.A))
		{
			vector += new Vector3(-1f, 0f, 0f);
		}
		if (Input.GetKey(KeyCode.D))
		{
			vector += new Vector3(1f, 0f, 0f);
		}
		return vector;
	}

	// Token: 0x0600340C RID: 13324 RVA: 0x0016CF65 File Offset: 0x0016B165
	private void OnEnable()
	{
		base.GetComponentInChildren<Camera>().cullingMask &= ~(1 << Layers.CLICKIES);
	}

	// Token: 0x0600340D RID: 13325 RVA: 0x0016CF84 File Offset: 0x0016B184
	private void OnDisable()
	{
		base.GetComponentInChildren<Camera>().cullingMask |= 1 << Layers.CLICKIES;
	}

	// Token: 0x040031D7 RID: 12759
	public float mainSpeed = 1f;

	// Token: 0x040031D8 RID: 12760
	public float shiftAdd = 20f;

	// Token: 0x040031D9 RID: 12761
	public float maxShift = 20f;

	// Token: 0x040031DA RID: 12762
	public float camSens = 0.2f;

	// Token: 0x040031DB RID: 12763
	private float totalRun = 1f;

	// Token: 0x040031DC RID: 12764
	private bool isRotating;

	// Token: 0x040031DD RID: 12765
	private float speedMultiplier;

	// Token: 0x040031DE RID: 12766
	public float mouseSensitivity = 5f;

	// Token: 0x040031DF RID: 12767
	private float rotationY;

	// Token: 0x040031E0 RID: 12768
	public bool isToMoveForward;
}
