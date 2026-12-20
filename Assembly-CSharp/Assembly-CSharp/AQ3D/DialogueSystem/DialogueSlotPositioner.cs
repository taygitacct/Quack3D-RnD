using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace AQ3D.DialogueSystem
{
	// Token: 0x0200082A RID: 2090
	public class DialogueSlotPositioner : MonoBehaviour
	{
		// Token: 0x06003974 RID: 14708 RVA: 0x0018A483 File Offset: 0x00188683
		public Transform GetSlot(int slotid)
		{
			if (slotid <= 0 || slotid >= this.DialogueSlots.Length || !(this.DialogueSlots[slotid] != null))
			{
				return null;
			}
			return this.DialogueSlots[slotid].transform;
		}

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x06003975 RID: 14709 RVA: 0x0018A4B3 File Offset: 0x001886B3
		public int SlotCount
		{
			get
			{
				return this.DialogueSlots.Length;
			}
		}

		// Token: 0x06003976 RID: 14710 RVA: 0x0018A4BD File Offset: 0x001886BD
		public DialogueSlot GetDialogueSlot(int slotid)
		{
			if (slotid <= 0 || slotid >= this.DialogueSlots.Length)
			{
				return null;
			}
			return this.DialogueSlots[slotid];
		}

		// Token: 0x06003977 RID: 14711 RVA: 0x0018A4D8 File Offset: 0x001886D8
		public void AddCharacterToSlot(int slotid, GameObject go)
		{
			if (slotid > 0 && slotid <= this.DialogueSlots.Length - 1)
			{
				this.DialogueSlots[slotid].Init(go);
			}
		}

		// Token: 0x06003978 RID: 14712 RVA: 0x0018A4F9 File Offset: 0x001886F9
		public void SetWeapon(int slotid, bool useweapon)
		{
			if (this.DialogueSlots[slotid].player)
			{
				this.DialogueSlots[slotid].player.HideWeaponGos(useweapon);
			}
		}

		// Token: 0x06003979 RID: 14713 RVA: 0x0018A524 File Offset: 0x00188724
		public static List<DialogueSlotPositioner.ScenePoint> ScenePoints()
		{
			List<DialogueSlotPositioner.ScenePoint> list = new List<DialogueSlotPositioner.ScenePoint>();
			DialogueScene currentDialogueScene = DialogueScene.currentDialogueScene;
			if (currentDialogueScene != null && currentDialogueScene.SceneSpace != null)
			{
				for (int i = 0; i < currentDialogueScene.SceneSpace.Count; i++)
				{
					Transform transform = currentDialogueScene.SceneSpace[i];
					if (transform != null)
					{
						list.Add(new DialogueSlotPositioner.ScenePoint
						{
							Index = -1 - i,
							Position = transform.position,
							RotationY = transform.eulerAngles.y,
							Name = "Dialogue Scene point " + i.ToString()
						});
					}
				}
			}
			int num = 0;
			List<ComMapEntity> list2 = (Game.Instance != null && Game.Instance.AreaData != null) ? Game.Instance.AreaData.mapEntityPlayerSpawners : null;
			if (list2 != null)
			{
				foreach (ComMapEntity comMapEntity in from x in list2
				orderby x.ID
				select x)
				{
					list.Add(new DialogueSlotPositioner.ScenePoint
					{
						Index = num++,
						Position = comMapEntity.Position,
						RotationY = comMapEntity.RotationY,
						Name = "player spawn " + comMapEntity.ID.ToString()
					});
				}
			}
			if (Game.Instance != null && Game.Instance.Spawns != null)
			{
				foreach (NPCSpawn npcspawn in from x in Game.Instance.Spawns.Values
				where x != null
				orderby x.ID
				select x)
				{
					list.Add(new DialogueSlotPositioner.ScenePoint
					{
						Index = num++,
						Position = npcspawn.transform.position,
						RotationY = npcspawn.transform.eulerAngles.y,
						Name = "NPC spawn " + npcspawn.ID.ToString()
					});
				}
			}
			return (from x in list
			orderby x.Index
			select x).ToList<DialogueSlotPositioner.ScenePoint>();
		}

		// Token: 0x0600397A RID: 14714 RVA: 0x0018A804 File Offset: 0x00188A04
		public static bool FindScenePoint(int sceneIndex, out DialogueSlotPositioner.ScenePoint found)
		{
			List<DialogueSlotPositioner.ScenePoint> list = (from x in DialogueSlotPositioner.ScenePoints()
			where x.Index < 0 == sceneIndex < 0
			select x).ToList<DialogueSlotPositioner.ScenePoint>();
			if (list.Count == 0 && sceneIndex < 0)
			{
				list = DialogueSlotPositioner.ScenePoints();
			}
			found = default(DialogueSlotPositioner.ScenePoint);
			if (list.Count == 0)
			{
				return false;
			}
			int num = (sceneIndex < 0) ? (-1 - sceneIndex) : sceneIndex;
			if (list[0].Index < 0)
			{
				list = (from x in list
				orderby x.Index descending
				select x).ToList<DialogueSlotPositioner.ScenePoint>();
			}
			found = list[num % list.Count];
			return true;
		}

		// Token: 0x0600397B RID: 14715 RVA: 0x0018A8CC File Offset: 0x00188ACC
		public void SetPosition(DialogueSceneType sceneType, int sceneIndex = 0, float angle = 0f)
		{
			if (sceneType == DialogueSceneType.Scene)
			{
				DialogueSlotPositioner.ScenePoint scenePoint;
				Vector3 position;
				float num;
				if (DialogueSlotPositioner.FindScenePoint(sceneIndex, out scenePoint))
				{
					position = scenePoint.Position;
					num = scenePoint.RotationY;
				}
				else
				{
					Player player = (Entities.Instance != null) ? Entities.Instance.me : null;
					if (player == null || player.wrapper == null)
					{
						this.SetPosition(DialogueSceneType.BackgroundImage, 0, 0f);
						return;
					}
					position = player.wrapper.transform.position;
					num = player.wrapper.transform.eulerAngles.y;
				}
				base.transform.position = position;
				base.transform.rotation = Quaternion.AngleAxis(num + angle, Vector3.up);
				return;
			}
			base.transform.position = new Vector3(0f, -1000f, 0f);
			base.transform.localEulerAngles = Vector3.zero;
		}

		// Token: 0x0600397C RID: 14716 RVA: 0x0018A9AC File Offset: 0x00188BAC
		public void InitSlots(List<SlotPosition> Slots, GameObject cam = null)
		{
			if (Slots != null)
			{
				for (int i = 0; i < Slots.Count; i++)
				{
					if (Slots[i].SlotID == 0)
					{
						if (cam != null)
						{
							Vector3 vector = Slots[i].Position;
							Vector3 vector2 = Slots[i].Rotation;
							cam.transform.localPosition = vector;
							cam.transform.localEulerAngles = vector2;
							cam.GetComponent<Camera>().fieldOfView = Slots[i].FOV;
							if (Slots[i].OwnOffset)
							{
								Quaternion quaternion = Quaternion.Euler(vector2);
								Vector3 point = (Slots[i].OffsetPosition != null) ? Slots[i].OffsetPosition : Vector3.zero;
								Vector3 euler = (Slots[i].OffsetRotation != null) ? Slots[i].OffsetRotation : Vector3.zero;
								cam.transform.localPosition = vector + quaternion * point;
								cam.transform.localRotation = quaternion * Quaternion.Euler(euler);
							}
						}
					}
					else
					{
						GameObject gameObject = this.DialogueSlots[Slots[i].SlotID].gameObject;
						if (gameObject != null)
						{
							Vector3 localPosition = Slots[i].Position;
							Vector3 localEulerAngles = Slots[i].Rotation;
							gameObject.transform.localPosition = localPosition;
							gameObject.transform.localEulerAngles = localEulerAngles;
							if (gameObject.transform.childCount > 0)
							{
								Vector3 localPosition2 = Slots[i].OffsetPosition;
								Vector3 localEulerAngles2 = Slots[i].OffsetRotation;
								float scale = Slots[i].Scale;
								gameObject.transform.GetChild(0).localPosition = localPosition2;
								gameObject.transform.GetChild(0).localEulerAngles = localEulerAngles2;
								gameObject.transform.GetChild(0).localScale = Vector3.one * scale;
								gameObject.transform.GetChild(0).gameObject.SetActive(!Slots[i].Hidden);
							}
						}
					}
				}
			}
		}

		// Token: 0x0600397D RID: 14717 RVA: 0x0018ABFC File Offset: 0x00188DFC
		public void ResetSlotsToIdle()
		{
			foreach (DialogueSlot dialogueSlot in this.DialogueSlots)
			{
				if (dialogueSlot != null)
				{
					dialogueSlot.ResetToIdle();
				}
			}
		}

		// Token: 0x0600397E RID: 14718 RVA: 0x0018AC31 File Offset: 0x00188E31
		public void PlayAnimation(int dialogid, int frameid, string animationstate, int slotid, float blendTime = 0f)
		{
			if (string.IsNullOrEmpty(animationstate))
			{
				return;
			}
			this.DialogueSlots[slotid].PlayAnimation(dialogid, frameid, animationstate, slotid, blendTime);
		}

		// Token: 0x0600397F RID: 14719 RVA: 0x0018AC54 File Offset: 0x00188E54
		public void SetFace(float[] mouth, float[] eyes, int slotid, bool isempty = true)
		{
			if (mouth[0] != -1f && mouth[1] != -1f && eyes[0] != -1f && eyes[1] != -1f)
			{
				Vector4 faceOffset = new Vector4(eyes[0], eyes[1], mouth[0], mouth[1]);
				if (this.DialogueSlots[slotid].player)
				{
					this.DialogueSlots[slotid].player.DisableFaceAnimationCurveInfluence();
					this.DialogueSlots[slotid].player.SetFaceOffset(faceOffset);
					return;
				}
			}
			else if (this.DialogueSlots[slotid].player)
			{
				this.DialogueSlots[slotid].player.EnableFaceAnimationCurveInfluence();
			}
		}

		// Token: 0x06003980 RID: 14720 RVA: 0x0018ACFC File Offset: 0x00188EFC
		public void MoveSlot(int slotid, DialogueFrameTransition trans, Transform cam, bool autoGait = false, bool autoFace = false)
		{
			if (trans == null || slotid <= 0 || slotid >= this.DialogueSlots.Length)
			{
				return;
			}
			List<Coroutine> list;
			if (!this.moveRoutines.TryGetValue(slotid, out list))
			{
				list = (this.moveRoutines[slotid] = new List<Coroutine>());
			}
			Coroutine previous = (list.Count > 0) ? list[list.Count - 1] : null;
			list.Add(base.StartCoroutine(this.MoveSlotRoutine(slotid, trans, cam, previous, autoGait, autoFace)));
		}

		// Token: 0x06003981 RID: 14721 RVA: 0x0018AD74 File Offset: 0x00188F74
		public void StopMove(int slotid)
		{
			List<Coroutine> list;
			if (!this.moveRoutines.TryGetValue(slotid, out list))
			{
				return;
			}
			foreach (Coroutine coroutine in list)
			{
				if (coroutine != null)
				{
					base.StopCoroutine(coroutine);
				}
			}
			this.moveRoutines.Remove(slotid);
		}

		// Token: 0x06003982 RID: 14722 RVA: 0x0018ADE4 File Offset: 0x00188FE4
		public void StopMoves()
		{
			foreach (List<Coroutine> list in this.moveRoutines.Values)
			{
				foreach (Coroutine coroutine in list)
				{
					if (coroutine != null)
					{
						base.StopCoroutine(coroutine);
					}
				}
			}
			this.moveRoutines.Clear();
		}

		// Token: 0x06003983 RID: 14723 RVA: 0x0018AE80 File Offset: 0x00189080
		internal static Quaternion MoveRotation(Vector3 startPos, Vector3 endPos, Quaternion startRot, Quaternion endRot, float k, float elapsed, float length, bool autoFace)
		{
			Vector3 forward = endPos - startPos;
			forward.y = 0f;
			if (!autoFace || length <= 0f || forward.magnitude < 0.2f)
			{
				return Quaternion.SlerpUnclamped(startRot, endRot, k);
			}
			if (elapsed >= length)
			{
				return endRot;
			}
			Quaternion quaternion = Quaternion.LookRotation(forward, Vector3.up);
			float num = Mathf.Min(0.25f, length * 0.25f);
			if (elapsed < num)
			{
				return Quaternion.Slerp(startRot, quaternion, Mathf.SmoothStep(0f, 1f, elapsed / num));
			}
			if (elapsed > length - num)
			{
				return Quaternion.Slerp(quaternion, endRot, Mathf.SmoothStep(0f, 1f, (elapsed - (length - num)) / num));
			}
			return quaternion;
		}

		// Token: 0x06003984 RID: 14724 RVA: 0x0018AF36 File Offset: 0x00189136
		private IEnumerator MoveSlotRoutine(int slotid, DialogueFrameTransition trans, Transform cam, Coroutine previous, bool autoGait, bool autoFace)
		{
			if (trans.Delay > 0f)
			{
				yield return new WaitForSeconds(trans.Delay);
			}
			if (previous != null)
			{
				yield return previous;
			}
			Transform slot = this.DialogueSlots[slotid].transform;
			Vector3 startPos = slot.position;
			Quaternion startRot = slot.rotation;
			Vector3 endPos;
			Quaternion endRot;
			if (trans.Space == 1)
			{
				endPos = trans.Position;
				endRot = Quaternion.Euler(trans.Rotation);
			}
			else if (trans.Space == 2 && cam != null)
			{
				endPos = cam.TransformPoint(trans.Position);
				endRot = cam.rotation * Quaternion.Euler(trans.Rotation);
			}
			else
			{
				endPos = base.transform.TransformPoint(trans.Position);
				endRot = base.transform.rotation * Quaternion.Euler(trans.Rotation);
			}
			float elapsed = 0f;
			DialogueSlot walker = autoGait ? this.DialogueSlots[slotid] : null;
			Vector3 last = slot.position;
			for (;;)
			{
				elapsed += Time.deltaTime;
				float num = (trans.TransitionTime > 0f) ? DialogueEasing.Evaluate(trans.Easing, elapsed / trans.TransitionTime) : 1f;
				Vector3 vector = Vector3.LerpUnclamped(startPos, endPos, num);
				if (trans.Grounded)
				{
					vector = DialogueSlotPositioner.Ground(vector);
				}
				slot.SetPositionAndRotation(vector, DialogueSlotPositioner.MoveRotation(startPos, endPos, startRot, endRot, num, elapsed, trans.TransitionTime, autoFace));
				if (elapsed >= trans.TransitionTime)
				{
					break;
				}
				if (walker != null && Time.deltaTime > 0f)
				{
					walker.DriveGait((vector - last) / Time.deltaTime);
				}
				last = vector;
				yield return null;
			}
			if (walker != null)
			{
				walker.StopDrivingGait(0.25f);
			}
			yield break;
		}

		// Token: 0x06003985 RID: 14725 RVA: 0x0018AF74 File Offset: 0x00189174
		internal static Vector3 Ground(Vector3 pos)
		{
			RaycastHit raycastHit;
			if (Physics.Raycast(pos + Vector3.up * 2f, Vector3.down, out raycastHit, 10f, Layers.MASK_GROUNDTRACK, QueryTriggerInteraction.Ignore))
			{
				pos.y = raycastHit.point.y;
			}
			return pos;
		}

		// Token: 0x06003986 RID: 14726 RVA: 0x0018AFC4 File Offset: 0x001891C4
		public void ClearObjects()
		{
			this.StopMoves();
			for (int i = 0; i < 5; i++)
			{
				this.SetFace(new float[2], new float[2], i, true);
				this.DialogueSlots[i].Clear();
			}
		}

		// Token: 0x040038D6 RID: 14550
		[SerializeField]
		private DialogueSlot[] DialogueSlots;

		// Token: 0x040038D7 RID: 14551
		private readonly Dictionary<int, List<Coroutine>> moveRoutines = new Dictionary<int, List<Coroutine>>();

		// Token: 0x040038D8 RID: 14552
		private const float GaitStopBlend = 0.25f;

		// Token: 0x040038D9 RID: 14553
		private const float FaceTurnTime = 0.25f;

		// Token: 0x040038DA RID: 14554
		private const float FaceMinDistance = 0.2f;

		// Token: 0x02000E4C RID: 3660
		public struct ScenePoint
		{
			// Token: 0x04005449 RID: 21577
			public int Index;

			// Token: 0x0400544A RID: 21578
			public Vector3 Position;

			// Token: 0x0400544B RID: 21579
			public float RotationY;

			// Token: 0x0400544C RID: 21580
			public string Name;
		}
	}
}
