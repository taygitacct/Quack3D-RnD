using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AQ3D.DialogueSystem
{
	// Token: 0x02000818 RID: 2072
	public class DialogueCameraSlot : MonoBehaviour
	{
		// Token: 0x06003925 RID: 14629 RVA: 0x00187FFE File Offset: 0x001861FE
		private void Awake()
		{
			this.sceneprobes = LightmapSettings.lightProbes;
		}

		// Token: 0x06003926 RID: 14630 RVA: 0x0018800C File Offset: 0x0018620C
		public void InitCam(Vector3 camPos, Vector3 camRotation)
		{
			if (this.ActiveCam != null)
			{
				this.ActiveCam.localEulerAngles = camRotation;
				this.ActiveCam.localPosition = camPos;
				if (!this.ActiveCam.gameObject.activeInHierarchy)
				{
					this.ActiveCam.gameObject.SetActive(true);
				}
			}
		}

		// Token: 0x06003927 RID: 14631 RVA: 0x00188062 File Offset: 0x00186262
		private void SetProbeData()
		{
			if (this.lpData == null)
			{
				this.lpData = Resources.Load<SavedLightProbeData>("DialogueLightProbeData");
			}
			this.lpData.CreateProbeData(this.probeId, this.probeName, LightmapSettings.lightProbes);
		}

		// Token: 0x06003928 RID: 14632 RVA: 0x001880A0 File Offset: 0x001862A0
		public void InitLighting(DialogueCameraSlot.LightingType lt)
		{
			if (!this.lightingOverridden)
			{
				this.sceneprobes = LightmapSettings.lightProbes;
			}
			if (lt == DialogueCameraSlot.LightingType.scene)
			{
				this.CurrentType = lt;
				this.ResetLighting();
				return;
			}
			this.lightingOverridden = true;
			if (this.lpData == null)
			{
				this.lpData = Resources.Load<SavedLightProbeData>("DialogueLightProbeData");
			}
			if (lt != DialogueCameraSlot.LightingType.scene)
			{
				this.CurrentType = lt;
				switch (lt)
				{
				case DialogueCameraSlot.LightingType.morning:
					LightmapSettings.lightProbes = this.ProbesMorning.GetComponent<BakeProbes>().bakedProbes;
					return;
				case DialogueCameraSlot.LightingType.afternoon:
					LightmapSettings.lightProbes = this.ProbesAfternoon.GetComponent<BakeProbes>().bakedProbes;
					return;
				case DialogueCameraSlot.LightingType.evening:
					LightmapSettings.lightProbes = this.ProbesEvening.GetComponent<BakeProbes>().bakedProbes;
					return;
				case DialogueCameraSlot.LightingType.gloomy:
					LightmapSettings.lightProbes = this.ProbesGloomy.GetComponent<BakeProbes>().bakedProbes;
					return;
				case DialogueCameraSlot.LightingType.night:
					LightmapSettings.lightProbes = this.ProbesNight.GetComponent<BakeProbes>().bakedProbes;
					return;
				case DialogueCameraSlot.LightingType.campfire:
					LightmapSettings.lightProbes = this.ProbesCamp.GetComponent<BakeProbes>().bakedProbes;
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x06003929 RID: 14633 RVA: 0x001881A7 File Offset: 0x001863A7
		public void ResetLighting()
		{
			if (this.lightingOverridden)
			{
				LightmapSettings.lightProbes = this.sceneprobes;
			}
			this.lightingOverridden = false;
		}

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x0600392A RID: 14634 RVA: 0x001881C3 File Offset: 0x001863C3
		public bool Moving
		{
			get
			{
				return this.movesLeft > 0;
			}
		}

		// Token: 0x0600392B RID: 14635 RVA: 0x001881CE File Offset: 0x001863CE
		public void StartOrbit(Func<Vector3> target, float degreesPerSecond, float delay, bool aim = false, bool snap = false)
		{
			this.orbitTarget = target;
			this.orbitSpeed = degreesPerSecond;
			this.orbitAim = aim;
			this.orbitSnap = (aim && snap);
			this.orbitStartTime = Time.time + Mathf.Max(0f, delay);
		}

		// Token: 0x0600392C RID: 14636 RVA: 0x00188208 File Offset: 0x00186408
		public void StopOrbit()
		{
			this.orbitTarget = null;
		}

		// Token: 0x0600392D RID: 14637 RVA: 0x00188211 File Offset: 0x00186411
		public void StartShake(float intensity, float duration)
		{
			this.shakeIntensity = intensity;
			this.shakeDuration = duration;
			this.shakeStartTime = Time.time;
		}

		// Token: 0x0600392E RID: 14638 RVA: 0x0018822C File Offset: 0x0018642C
		public void StopShake()
		{
			this.shakeDuration = 0f;
		}

		// Token: 0x0600392F RID: 14639 RVA: 0x0018823C File Offset: 0x0018643C
		public static Vector3 ShakeOffset(float intensity, float duration, float elapsed)
		{
			if (intensity <= 0f || duration <= 0f || elapsed < 0f || elapsed >= duration)
			{
				return Vector3.zero;
			}
			float d = 1f - elapsed / duration;
			float x = Mathf.PerlinNoise(elapsed * 25f, 0.37f) * 2f - 1f;
			float y = Mathf.PerlinNoise(0.71f, elapsed * 25f) * 2f - 1f;
			return new Vector3(x, y, 0f) * intensity * d;
		}

		// Token: 0x06003930 RID: 14640 RVA: 0x001882C8 File Offset: 0x001864C8
		private void LateUpdate()
		{
			if (this.ActiveCam == null)
			{
				return;
			}
			if (this.shakeApplied && this.ActiveCam.position == this.shakenPosition)
			{
				this.ActiveCam.position -= this.shakeOffset;
			}
			this.shakeApplied = false;
			this.Orbit();
			if (this.shakeDuration > 0f)
			{
				Vector3 vector = DialogueCameraSlot.ShakeOffset(this.shakeIntensity, this.shakeDuration, Time.time - this.shakeStartTime);
				if (Time.time - this.shakeStartTime >= this.shakeDuration)
				{
					this.shakeDuration = 0f;
				}
				this.shakeOffset = this.ActiveCam.right * vector.x + this.ActiveCam.up * vector.y;
				this.ActiveCam.position += this.shakeOffset;
				this.shakenPosition = this.ActiveCam.position;
				this.shakeApplied = true;
			}
		}

		// Token: 0x06003931 RID: 14641 RVA: 0x001883E8 File Offset: 0x001865E8
		private void Orbit()
		{
			if (this.orbitTarget == null)
			{
				return;
			}
			if (this.Moving)
			{
				this.orbitSnap = false;
			}
			if (this.Moving || Time.time < this.orbitStartTime)
			{
				return;
			}
			Vector3 vector = this.orbitTarget();
			if (this.orbitSnap)
			{
				this.orbitSnap = false;
				Vector3 forward = vector - this.ActiveCam.position;
				if (forward.sqrMagnitude > 0.0001f)
				{
					this.ActiveCam.rotation = Quaternion.LookRotation(forward);
				}
			}
			if (this.orbitSpeed != 0f)
			{
				this.ActiveCam.RotateAround(vector, Vector3.up, this.orbitSpeed * Time.deltaTime);
			}
			if (this.orbitAim)
			{
				Vector3 forward2 = vector - this.ActiveCam.position;
				if (forward2.sqrMagnitude > 0.0001f)
				{
					this.ActiveCam.rotation = Quaternion.Slerp(this.ActiveCam.rotation, Quaternion.LookRotation(forward2), 1f - Mathf.Exp(-4f * Time.deltaTime));
				}
			}
		}

		// Token: 0x06003932 RID: 14642 RVA: 0x001884F8 File Offset: 0x001866F8
		public void MoveCam(DialogueFrameTransition trans, SlotPosition slotpos)
		{
			Coroutine previous = (this.moveRoutines.Count > 0) ? this.moveRoutines[this.moveRoutines.Count - 1] : null;
			this.movesLeft++;
			this.moveRoutines.Add(base.StartCoroutine(this.movecam(trans, slotpos, previous)));
		}

		// Token: 0x06003933 RID: 14643 RVA: 0x00188558 File Offset: 0x00186758
		public void StopMove()
		{
			foreach (Coroutine coroutine in this.moveRoutines)
			{
				if (coroutine != null)
				{
					base.StopCoroutine(coroutine);
				}
			}
			this.moveRoutines.Clear();
			this.movesLeft = 0;
		}

		// Token: 0x06003934 RID: 14644 RVA: 0x001885C0 File Offset: 0x001867C0
		private IEnumerator movecam(DialogueFrameTransition trans, SlotPosition pos, Coroutine previous)
		{
			yield return new WaitForSeconds(trans.Delay);
			if (previous != null)
			{
				yield return previous;
			}
			Camera cam = this.ActiveCam.GetComponent<Camera>();
			Vector3 spos = this.ActiveCam.localPosition;
			Vector3 epos = trans.Position;
			Vector3 erot = trans.Rotation;
			float sfov = (cam != null) ? cam.fieldOfView : pos.FOV;
			float efov = (trans.FOV > 0f) ? trans.FOV : pos.FOV;
			Quaternion sq = this.ActiveCam.localRotation;
			Quaternion eq = Quaternion.Euler(erot);
			float elapsedtime = 0f;
			while (elapsedtime < trans.TransitionTime)
			{
				elapsedtime += Time.deltaTime;
				float t = DialogueEasing.Evaluate(trans.Easing, elapsedtime / trans.TransitionTime);
				this.ActiveCam.localPosition = Vector3.LerpUnclamped(spos, epos, t);
				this.ActiveCam.localRotation = Quaternion.SlerpUnclamped(sq, eq, t);
				if (cam != null)
				{
					cam.fieldOfView = Mathf.LerpUnclamped(sfov, efov, t);
				}
				yield return null;
			}
			this.ActiveCam.localPosition = epos;
			this.ActiveCam.localEulerAngles = erot;
			if (cam != null)
			{
				cam.fieldOfView = efov;
			}
			this.movesLeft = Mathf.Max(0, this.movesLeft - 1);
			yield break;
		}

		// Token: 0x040037F9 RID: 14329
		private LightProbes sceneprobes;

		// Token: 0x040037FA RID: 14330
		private SavedLightProbeData lpData;

		// Token: 0x040037FB RID: 14331
		public Transform ActiveCam;

		// Token: 0x040037FC RID: 14332
		public DialogueCameraSlot.LightingType CurrentType;

		// Token: 0x040037FD RID: 14333
		private int probeId;

		// Token: 0x040037FE RID: 14334
		private string probeName;

		// Token: 0x040037FF RID: 14335
		public GameObject ProbesMorning;

		// Token: 0x04003800 RID: 14336
		public GameObject ProbesAfternoon;

		// Token: 0x04003801 RID: 14337
		public GameObject ProbesEvening;

		// Token: 0x04003802 RID: 14338
		public GameObject ProbesNight;

		// Token: 0x04003803 RID: 14339
		public GameObject ProbesGloomy;

		// Token: 0x04003804 RID: 14340
		public GameObject ProbesCamp;

		// Token: 0x04003805 RID: 14341
		private bool lightingOverridden;

		// Token: 0x04003806 RID: 14342
		private readonly List<Coroutine> moveRoutines = new List<Coroutine>();

		// Token: 0x04003807 RID: 14343
		private int movesLeft;

		// Token: 0x04003808 RID: 14344
		private Func<Vector3> orbitTarget;

		// Token: 0x04003809 RID: 14345
		private float orbitSpeed;

		// Token: 0x0400380A RID: 14346
		private float orbitStartTime;

		// Token: 0x0400380B RID: 14347
		private bool orbitAim;

		// Token: 0x0400380C RID: 14348
		private bool orbitSnap;

		// Token: 0x0400380D RID: 14349
		public const float OrbitAimSharpness = 4f;

		// Token: 0x0400380E RID: 14350
		public const float ShakeFrequency = 25f;

		// Token: 0x0400380F RID: 14351
		private float shakeIntensity;

		// Token: 0x04003810 RID: 14352
		private float shakeDuration;

		// Token: 0x04003811 RID: 14353
		private float shakeStartTime;

		// Token: 0x04003812 RID: 14354
		private bool shakeApplied;

		// Token: 0x04003813 RID: 14355
		private Vector3 shakeOffset;

		// Token: 0x04003814 RID: 14356
		private Vector3 shakenPosition;

		// Token: 0x02000E45 RID: 3653
		public enum LightingType
		{
			// Token: 0x04005412 RID: 21522
			morning,
			// Token: 0x04005413 RID: 21523
			afternoon,
			// Token: 0x04005414 RID: 21524
			evening,
			// Token: 0x04005415 RID: 21525
			gloomy,
			// Token: 0x04005416 RID: 21526
			night,
			// Token: 0x04005417 RID: 21527
			campfire,
			// Token: 0x04005418 RID: 21528
			scene
		}
	}
}
