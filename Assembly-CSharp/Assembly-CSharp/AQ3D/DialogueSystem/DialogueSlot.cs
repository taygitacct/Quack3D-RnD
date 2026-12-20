using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

namespace AQ3D.DialogueSystem
{
	// Token: 0x02000829 RID: 2089
	public class DialogueSlot : MonoBehaviour
	{
		// Token: 0x06003952 RID: 14674 RVA: 0x00188EE8 File Offset: 0x001870E8
		public void Clear()
		{
			this.StopSequence();
			this.StopGait();
			this.changedParameters.Clear();
			this.player = null;
			this.anim = null;
			if (base.transform.childCount > 0)
			{
				GameObject gameObject = base.transform.GetChild(0).gameObject;
				if (DialoguePlayerCopy.IsCopy(gameObject))
				{
					DialoguePlayerCopy.Release();
					return;
				}
				UnityEngine.Object.Destroy(gameObject);
			}
		}

		// Token: 0x06003953 RID: 14675 RVA: 0x00188F4E File Offset: 0x0018714E
		private void StopSequence()
		{
			if (this.sequenceRoutine != null)
			{
				base.StopCoroutine(this.sequenceRoutine);
				this.sequenceRoutine = null;
			}
		}

		// Token: 0x06003954 RID: 14676 RVA: 0x00188F6C File Offset: 0x0018716C
		public void Init(GameObject go)
		{
			go.transform.SetParent(base.transform, false);
			if (go.GetComponentInChildren<PlayerAssetController>())
			{
				this.player = go.GetComponentInChildren<PlayerAssetController>();
			}
			if (go.GetComponentInChildren<Animator>())
			{
				this.anim = go.GetComponentInChildren<Animator>();
			}
		}

		// Token: 0x06003955 RID: 14677 RVA: 0x00188FC0 File Offset: 0x001871C0
		public void PlayAnimation(int dialogid, int frameid, string animationstate, int slotid, float blendTime = 0f)
		{
			this.StopSequence();
			if (this.anim == null)
			{
				return;
			}
			if (animationstate != null && animationstate.Contains(","))
			{
				string[] array = animationstate.Split(',', StringSplitOptions.None);
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = array[i].Trim();
				}
				this.sequenceRoutine = base.StartCoroutine(this.PlaySequence(dialogid, frameid, array, slotid, blendTime));
				return;
			}
			this.PlayState(dialogid, frameid, animationstate, slotid, blendTime);
		}

		// Token: 0x06003956 RID: 14678 RVA: 0x0018903D File Offset: 0x0018723D
		private IEnumerator PlaySequence(int dialogid, int frameid, string[] states, int slotid, float blendTime)
		{
			int num;
			for (int i = 0; i < states.Length; i = num + 1)
			{
				if (!string.IsNullOrEmpty(states[i]))
				{
					int fromHash = this.GetState().shortNameHash;
					int waitHash;
					if (this.PlayState(dialogid, frameid, states[i], slotid, blendTime, out waitHash) && i != states.Length - 1)
					{
						float timeout = Time.time + 2f;
						while (this.anim != null && Time.time < timeout && ((waitHash != 0) ? (this.GetState().shortNameHash != waitHash) : (this.GetState().shortNameHash == fromHash)))
						{
							yield return null;
						}
						if (this.anim == null)
						{
							break;
						}
						int hash = this.GetState().shortNameHash;
						while (this.anim != null && this.GetState().shortNameHash == hash && DialogueSlot.TimeLeft(this.GetState()) > blendTime)
						{
							yield return null;
						}
						if (this.anim == null)
						{
							break;
						}
					}
				}
				num = i;
			}
			this.sequenceRoutine = null;
			yield break;
		}

		// Token: 0x06003957 RID: 14679 RVA: 0x00189071 File Offset: 0x00187271
		private static float TimeLeft(AnimatorStateInfo state)
		{
			return (1f - state.normalizedTime) * state.length;
		}

		// Token: 0x06003958 RID: 14680 RVA: 0x00189088 File Offset: 0x00187288
		private AnimatorStateInfo GetState()
		{
			if (!this.anim.IsInTransition(0))
			{
				return this.anim.GetCurrentAnimatorStateInfo(0);
			}
			return this.anim.GetNextAnimatorStateInfo(0);
		}

		// Token: 0x06003959 RID: 14681 RVA: 0x001890B4 File Offset: 0x001872B4
		private void Play(string state, float blendTime, float start = 0f)
		{
			if (start > 0f)
			{
				float num = this.FullStepLength(state);
				if (blendTime > 0f && num > 0f)
				{
					this.anim.CrossFadeInFixedTime(state, blendTime, -1, start * num);
					return;
				}
				this.anim.Play(state, -1, start);
				return;
			}
			else
			{
				if (blendTime > 0f)
				{
					this.anim.CrossFadeInFixedTime(state, blendTime);
					return;
				}
				this.anim.Play(state);
				return;
			}
		}

		// Token: 0x0600395A RID: 14682 RVA: 0x00189124 File Offset: 0x00187324
		public static string SplitStart(string step, out float start)
		{
			start = 0f;
			if (string.IsNullOrEmpty(step) || step.IndexOf('=') >= 0)
			{
				return step;
			}
			int num = step.LastIndexOf(':');
			float value;
			if (num <= 0 || !float.TryParse(step.Substring(num + 1).Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out value))
			{
				return step;
			}
			start = Mathf.Clamp(value, 0f, 0.999f);
			return step.Substring(0, num).Trim();
		}

		// Token: 0x0600395B RID: 14683 RVA: 0x0018919C File Offset: 0x0018739C
		public static string WithStart(string name, float start)
		{
			if (start <= 0f)
			{
				return name;
			}
			return name + ":" + start.ToString("0.###", CultureInfo.InvariantCulture);
		}

		// Token: 0x0600395C RID: 14684 RVA: 0x001891C4 File Offset: 0x001873C4
		private bool PlayState(int dialogid, int frameid, string animationstate, int slotid, float blendTime)
		{
			int num;
			return this.PlayState(dialogid, frameid, animationstate, slotid, blendTime, out num);
		}

		// Token: 0x0600395D RID: 14685 RVA: 0x001891E0 File Offset: 0x001873E0
		public static bool IsGaitOrIdle(string animationstate)
		{
			float num;
			string text = DialogueSlot.SplitStart(animationstate, out num);
			return string.IsNullOrEmpty(text) || text == "Idle" || text == "Fight" || DialogueSlot.gaits.ContainsKey(text);
		}

		// Token: 0x0600395E RID: 14686 RVA: 0x00189228 File Offset: 0x00187428
		public void DriveGait(Vector3 velocity)
		{
			if (!this.FindAnimator())
			{
				return;
			}
			this.StopGait();
			Vector3 vector = Quaternion.Inverse(this.anim.transform.rotation) * velocity;
			vector.y = 0f;
			float magnitude = vector.magnitude;
			float num = (magnitude <= 1.625f) ? (0.5f * magnitude / 1.625f) : (0.5f + 0.5f * Mathf.Clamp01((magnitude - 1.625f) / 4.875f));
			float num2 = (vector.z < -0.1f * magnitude) ? -1f : 1f;
			float value = 1f;
			if (this.player != null)
			{
				if (magnitude < 0.3f)
				{
					num = 0f;
				}
				else if (magnitude < 2.4375f)
				{
					num = 0.5f;
					value = Mathf.Clamp(magnitude / 1.625f, 0.6f, 1.6f);
				}
				else
				{
					num = 1f;
					value = Mathf.Clamp(magnitude / 6.5f, 0.6f, 1.6f);
				}
			}
			if (!this.gaitDriven && !this.anim.GetCurrentAnimatorStateInfo(0).IsName("Idle") && this.anim.HasAnimatorState("Idle"))
			{
				this.anim.Play("Idle", 0);
			}
			if (this.HasParameter("Speed"))
			{
				this.anim.SetFloat("Speed", value);
			}
			this.SetGaitFloats(new Vector2(Mathf.Max(0.001f, num), num2 * num));
			this.gaitDriven = true;
		}

		// Token: 0x0600395F RID: 14687 RVA: 0x001893B8 File Offset: 0x001875B8
		public void StopDrivingGait(float blendTime)
		{
			if (!this.gaitDriven || this.anim == null)
			{
				return;
			}
			this.gaitDriven = false;
			if (this.HasParameter("Speed"))
			{
				this.anim.SetFloat("Speed", 1f);
			}
			this.SetGait(new Vector2(0.001f, 0f), blendTime);
		}

		// Token: 0x06003960 RID: 14688 RVA: 0x0018941C File Offset: 0x0018761C
		private bool FindAnimator()
		{
			if (this.anim != null && this.anim.isActiveAndEnabled)
			{
				return true;
			}
			if (base.transform.childCount == 0)
			{
				return this.anim != null;
			}
			Animator componentInChildren = base.transform.GetChild(0).GetComponentInChildren<Animator>();
			if (componentInChildren != null)
			{
				this.anim = componentInChildren;
			}
			return this.anim != null;
		}

		// Token: 0x06003961 RID: 14689 RVA: 0x00189490 File Offset: 0x00187690
		public void PreviewGait(Vector3? velocity)
		{
			if (!this.FindAnimator())
			{
				return;
			}
			if (velocity != null)
			{
				this.DriveGait(velocity.Value);
			}
			else
			{
				if (!this.gaitDriven)
				{
					return;
				}
				this.gaitDriven = false;
				if (this.HasParameter("Speed"))
				{
					this.anim.SetFloat("Speed", 1f);
				}
				this.SetGaitFloats(new Vector2(0.001f, 0f));
			}
			float speed = this.anim.speed;
			if (speed > 0f)
			{
				return;
			}
			this.anim.speed = 1f;
			if (velocity != null)
			{
				for (int i = 0; i < 8; i++)
				{
					this.anim.Update(0.05f);
				}
			}
			else
			{
				this.anim.Update(0f);
			}
			this.anim.speed = speed;
		}

		// Token: 0x06003962 RID: 14690 RVA: 0x00189570 File Offset: 0x00187770
		private bool PlayState(int dialogid, int frameid, string animationstate, int slotid, float blendTime, out int waitHash)
		{
			float start;
			animationstate = DialogueSlot.SplitStart(animationstate, out start);
			waitHash = Animator.StringToHash("Idle");
			if (string.IsNullOrEmpty(animationstate) || animationstate == "Idle" || animationstate == "Fight")
			{
				if (!this.anim.GetCurrentAnimatorStateInfo(0).IsName("Idle"))
				{
					this.Play("Idle", blendTime, 0f);
				}
				if (this.HasParameter("IdleBlend"))
				{
					this.anim.SetFloat("IdleBlend", (animationstate == "Fight") ? 0.5f : 0f);
				}
				this.SetGait(new Vector2(0.001f, 0f), blendTime);
				return true;
			}
			Vector2 target;
			if (DialogueSlot.gaits.TryGetValue(animationstate, out target))
			{
				if (!this.anim.GetCurrentAnimatorStateInfo(0).IsName("Idle"))
				{
					this.Play("Idle", blendTime, 0f);
				}
				if (this.HasParameter("Speed"))
				{
					this.anim.SetFloat("Speed", 1f);
				}
				this.SetGait(target, blendTime);
				return true;
			}
			if (this.anim.HasAnimatorState(animationstate))
			{
				waitHash = Animator.StringToHash(animationstate);
				this.Play(animationstate, blendTime, start);
				return true;
			}
			waitHash = 0;
			if (this.SetParameter(animationstate))
			{
				return true;
			}
			string text = this.MatchStateIgnoringCase(animationstate);
			if (text != null)
			{
				if (!this.previewing)
				{
					Debug.LogWarning(string.Concat(new string[]
					{
						"Animation '",
						animationstate,
						"' played as '",
						text,
						"' (state names are case sensitive: fix it in the admin), in DialogID: ",
						dialogid.ToString(),
						" FrameID: ",
						frameid.ToString(),
						" SlotID: ",
						slotid.ToString()
					}));
				}
				waitHash = Animator.StringToHash(text);
				this.Play(text, blendTime, start);
				return true;
			}
			if (!this.previewing)
			{
				Debug.LogError(string.Concat(new string[]
				{
					"Animation not found: '",
					animationstate,
					"' is not a state or parameter, in DialogID: ",
					dialogid.ToString(),
					" FrameID: ",
					frameid.ToString(),
					" SlotID: ",
					slotid.ToString()
				}));
			}
			return false;
		}

		// Token: 0x06003963 RID: 14691 RVA: 0x001897B0 File Offset: 0x001879B0
		private string MatchStateIgnoringCase(string name)
		{
			RuntimeAnimatorController runtimeAnimatorController = this.anim.runtimeAnimatorController;
			AnimatorOverrideController animatorOverrideController = runtimeAnimatorController as AnimatorOverrideController;
			foreach (RuntimeAnimatorController runtimeAnimatorController2 in new RuntimeAnimatorController[]
			{
				runtimeAnimatorController,
				(animatorOverrideController != null) ? animatorOverrideController.runtimeAnimatorController : null
			})
			{
				if (!(runtimeAnimatorController2 == null))
				{
					foreach (AnimationClip animationClip in runtimeAnimatorController2.animationClips)
					{
						if (animationClip != null && string.Equals(animationClip.name, name, StringComparison.OrdinalIgnoreCase) && this.anim.HasAnimatorState(animationClip.name))
						{
							return animationClip.name;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x06003964 RID: 14692 RVA: 0x00189867 File Offset: 0x00187A67
		private void StopGait()
		{
			if (this.gaitRoutine != null)
			{
				base.StopCoroutine(this.gaitRoutine);
				this.gaitRoutine = null;
			}
		}

		// Token: 0x06003965 RID: 14693 RVA: 0x00189884 File Offset: 0x00187A84
		private void SetGait(Vector2 target, float blendTime)
		{
			this.StopGait();
			if (blendTime <= 0f || this.previewing)
			{
				this.SetGaitFloats(target);
				return;
			}
			this.gaitRoutine = base.StartCoroutine(this.BlendGait(target, blendTime));
		}

		// Token: 0x06003966 RID: 14694 RVA: 0x001898B8 File Offset: 0x00187AB8
		private IEnumerator BlendGait(Vector2 target, float blendTime)
		{
			Vector2 start = new Vector2(this.GetFloatIfAny("CharBlend"), this.GetFloatIfAny("MoveBlend"));
			float t = 0f;
			while (t < blendTime && this.anim != null)
			{
				this.SetGaitFloats(Vector2.Lerp(start, target, t / blendTime));
				yield return null;
				t += Time.deltaTime;
			}
			if (this.anim != null)
			{
				this.SetGaitFloats(target);
			}
			this.gaitRoutine = null;
			yield break;
		}

		// Token: 0x06003967 RID: 14695 RVA: 0x001898D8 File Offset: 0x00187AD8
		private void SetGaitFloats(Vector2 v)
		{
			if (this.HasParameter("CharBlend"))
			{
				this.anim.SetFloat("CharBlend", v.x);
			}
			if (this.HasParameter("MoveBlend"))
			{
				this.anim.SetFloat("MoveBlend", v.y);
			}
		}

		// Token: 0x06003968 RID: 14696 RVA: 0x0018992B File Offset: 0x00187B2B
		private float GetFloatIfAny(string name)
		{
			if (!this.HasParameter(name))
			{
				return 0f;
			}
			return this.anim.GetFloat(name);
		}

		// Token: 0x06003969 RID: 14697 RVA: 0x00189948 File Offset: 0x00187B48
		private bool HasParameter(string name)
		{
			RuntimeAnimatorController runtimeAnimatorController = this.anim.runtimeAnimatorController;
			if (this.parameterNamesFor != this.anim || this.parameterNamesController != runtimeAnimatorController || this.parameterNames.Count == 0)
			{
				this.parameterNames.Clear();
				foreach (AnimatorControllerParameter animatorControllerParameter in this.anim.parameters)
				{
					this.parameterNames.Add(animatorControllerParameter.name);
				}
				this.parameterNamesFor = this.anim;
				this.parameterNamesController = runtimeAnimatorController;
			}
			return this.parameterNames.Contains(name);
		}

		// Token: 0x0600396A RID: 14698 RVA: 0x001899EC File Offset: 0x00187BEC
		public void ResetToIdle()
		{
			this.StopSequence();
			if (this.anim == null)
			{
				return;
			}
			if (this.changedParameters.Count > 0)
			{
				foreach (AnimatorControllerParameter animatorControllerParameter in this.anim.parameters)
				{
					if (this.changedParameters.Contains(animatorControllerParameter.name))
					{
						this.ResetParameter(animatorControllerParameter);
					}
				}
				this.changedParameters.Clear();
			}
			this.PlayState(0, 0, "Idle", 0, 0.25f);
		}

		// Token: 0x0600396B RID: 14699 RVA: 0x00189A74 File Offset: 0x00187C74
		private void ResetParameter(AnimatorControllerParameter p)
		{
			AnimatorControllerParameterType type = p.type;
			switch (type)
			{
			case AnimatorControllerParameterType.Float:
				this.anim.SetFloat(p.name, p.defaultFloat);
				break;
			case (AnimatorControllerParameterType)2:
				break;
			case AnimatorControllerParameterType.Int:
				this.anim.SetInteger(p.name, p.defaultInt);
				return;
			case AnimatorControllerParameterType.Bool:
				this.anim.SetBool(p.name, p.defaultBool);
				return;
			default:
				if (type == AnimatorControllerParameterType.Trigger)
				{
					this.anim.ResetTrigger(p.name);
					return;
				}
				break;
			}
		}

		// Token: 0x0600396C RID: 14700 RVA: 0x00189B00 File Offset: 0x00187D00
		public List<KeyValuePair<string, string>> AnimationChoices()
		{
			if (this.anim == null)
			{
				this.choices.Clear();
				this.choicesFor = null;
				return this.choices;
			}
			if (this.choicesFor == this.anim)
			{
				return this.choices;
			}
			this.choicesFor = this.anim;
			this.choices.Clear();
			HashSet<string> hashSet = new HashSet<string>();
			foreach (string text in new string[]
			{
				"Idle",
				"Fight"
			}.Concat(DialogueSlot.gaits.Keys))
			{
				if (hashSet.Add(text))
				{
					this.choices.Add(new KeyValuePair<string, string>(text, "gait"));
				}
			}
			RuntimeAnimatorController runtimeAnimatorController = this.anim.runtimeAnimatorController;
			AnimatorOverrideController animatorOverrideController = runtimeAnimatorController as AnimatorOverrideController;
			SortedSet<string> sortedSet = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (RuntimeAnimatorController runtimeAnimatorController2 in new RuntimeAnimatorController[]
			{
				runtimeAnimatorController,
				(animatorOverrideController != null) ? animatorOverrideController.runtimeAnimatorController : null
			})
			{
				if (!(runtimeAnimatorController2 == null))
				{
					foreach (AnimationClip animationClip in runtimeAnimatorController2.animationClips)
					{
						if (animationClip != null && !hashSet.Contains(animationClip.name) && this.anim.HasAnimatorState(animationClip.name))
						{
							sortedSet.Add(animationClip.name);
						}
					}
				}
			}
			foreach (string text2 in sortedSet)
			{
				if (hashSet.Add(text2))
				{
					this.choices.Add(new KeyValuePair<string, string>(text2, "state"));
				}
			}
			foreach (AnimatorControllerParameter animatorControllerParameter in this.anim.parameters)
			{
				AnimatorControllerParameterType type = animatorControllerParameter.type;
				switch (type)
				{
				case AnimatorControllerParameterType.Float:
					this.choices.Add(new KeyValuePair<string, string>(animatorControllerParameter.name + "=0", "float"));
					break;
				case (AnimatorControllerParameterType)2:
					break;
				case AnimatorControllerParameterType.Int:
					this.choices.Add(new KeyValuePair<string, string>(animatorControllerParameter.name + "=0", "int"));
					break;
				case AnimatorControllerParameterType.Bool:
					this.choices.Add(new KeyValuePair<string, string>(animatorControllerParameter.name + "=true", "bool"));
					break;
				default:
					if (type == AnimatorControllerParameterType.Trigger)
					{
						this.choices.Add(new KeyValuePair<string, string>(animatorControllerParameter.name, "trigger"));
					}
					break;
				}
			}
			return this.choices;
		}

		// Token: 0x0600396D RID: 14701 RVA: 0x00189DF8 File Offset: 0x00187FF8
		public float StepLength(string step)
		{
			float num2;
			float num = this.FullStepLength(DialogueSlot.SplitStart(step, out num2));
			if (num <= 0f)
			{
				return num;
			}
			return num * (1f - num2);
		}

		// Token: 0x0600396E RID: 14702 RVA: 0x00189E28 File Offset: 0x00188028
		private float FullStepLength(string step)
		{
			if (this.anim == null || this.anim.runtimeAnimatorController == null || string.IsNullOrEmpty(step))
			{
				return -1f;
			}
			if (step == "Idle" || step == "Fight" || DialogueSlot.gaits.ContainsKey(step))
			{
				return 0f;
			}
			RuntimeAnimatorController runtimeAnimatorController = this.anim.runtimeAnimatorController;
			if (this.stepLengthsFor != runtimeAnimatorController)
			{
				this.stepLengthsFor = runtimeAnimatorController;
				this.stepLengths.Clear();
			}
			float num;
			if (this.stepLengths.TryGetValue(step, out num))
			{
				return num;
			}
			num = -1f;
			AnimatorOverrideController animatorOverrideController = runtimeAnimatorController as AnimatorOverrideController;
			if (animatorOverrideController != null)
			{
				List<KeyValuePair<AnimationClip, AnimationClip>> list = new List<KeyValuePair<AnimationClip, AnimationClip>>(animatorOverrideController.overridesCount);
				animatorOverrideController.GetOverrides(list);
				foreach (KeyValuePair<AnimationClip, AnimationClip> keyValuePair in list)
				{
					if (keyValuePair.Key != null && string.Equals(keyValuePair.Key.name, step, StringComparison.OrdinalIgnoreCase))
					{
						num = ((keyValuePair.Value != null) ? keyValuePair.Value : keyValuePair.Key).length;
						break;
					}
				}
			}
			if (num < 0f)
			{
				foreach (AnimationClip animationClip in runtimeAnimatorController.animationClips)
				{
					if (animationClip != null && string.Equals(animationClip.name, step, StringComparison.OrdinalIgnoreCase))
					{
						num = animationClip.length;
						break;
					}
				}
			}
			this.stepLengths[step] = num;
			return num;
		}

		// Token: 0x0600396F RID: 14703 RVA: 0x00189FE0 File Offset: 0x001881E0
		public void SetPreviewSpeed(float speed)
		{
			if (this.anim != null)
			{
				this.anim.speed = speed;
			}
		}

		// Token: 0x06003970 RID: 14704 RVA: 0x00189FFC File Offset: 0x001881FC
		public void PreviewSample(List<DialogueSlot.PreviewAnimation> animations, float time, int dialogid, int frameid, int slotid)
		{
			this.StopSequence();
			this.StopGait();
			this.gaitDriven = false;
			if (this.anim == null)
			{
				return;
			}
			this.previewing = true;
			AnimatorCullingMode cullingMode = this.anim.cullingMode;
			this.anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
			try
			{
				this.anim.Rebind();
				this.anim.speed = 1f;
				foreach (AnimatorControllerParameter p in this.anim.parameters)
				{
					this.ResetParameter(p);
				}
				this.changedParameters.Clear();
				if (this.anim.HasAnimatorState("Idle"))
				{
					this.anim.Play("Idle", 0, 0f);
				}
				this.PlayState(dialogid, frameid, "Idle", slotid, 0f);
				this.anim.Update(0f);
				DialogueSlot.PreviewSequence previewSequence = null;
				float num = 0f;
				float num2 = 0f;
				int num3 = 0;
				for (;;)
				{
					if (num3 >= animations.Count || animations[num3].Time > num + 0.0001f)
					{
						if (previewSequence != null && previewSequence.Step(this, num, dialogid, frameid, slotid))
						{
							previewSequence = null;
						}
						if (num >= time)
						{
							break;
						}
						float num4 = (previewSequence != null || num - num2 < 1f) ? 0.033333335f : 0.25f;
						float num5 = Mathf.Min((Mathf.Floor(num / num4 + 0.0001f) + 1f) * num4, time);
						if (num3 < animations.Count)
						{
							num5 = Mathf.Min(num5, animations[num3].Time);
						}
						float num6 = Mathf.Max(0.0001f, num5 - num);
						this.anim.Update(num6);
						num += num6;
					}
					else
					{
						DialogueSlot.PreviewAnimation previewAnimation = animations[num3++];
						num2 = num;
						previewSequence = null;
						if (!string.IsNullOrEmpty(previewAnimation.State))
						{
							if (previewAnimation.State.Contains(","))
							{
								previewSequence = new DialogueSlot.PreviewSequence(previewAnimation.State, previewAnimation.BlendTime);
							}
							else
							{
								this.PlayState(dialogid, frameid, previewAnimation.State, slotid, previewAnimation.BlendTime);
							}
						}
					}
				}
			}
			finally
			{
				this.anim.speed = 0f;
				this.anim.cullingMode = cullingMode;
				this.previewing = false;
			}
		}

		// Token: 0x06003971 RID: 14705 RVA: 0x0018A268 File Offset: 0x00188468
		private bool SetParameter(string text)
		{
			string text2 = text;
			string text3 = null;
			int num = text.IndexOf('=');
			if (num > 0)
			{
				text2 = text.Substring(0, num).Trim();
				text3 = text.Substring(num + 1).Trim();
			}
			foreach (AnimatorControllerParameter animatorControllerParameter in this.anim.parameters)
			{
				if (!(animatorControllerParameter.name != text2))
				{
					this.changedParameters.Add(text2);
					AnimatorControllerParameterType type = animatorControllerParameter.type;
					switch (type)
					{
					case AnimatorControllerParameterType.Float:
					{
						float num2;
						if (text3 == null || !float.TryParse(text3, NumberStyles.Float, CultureInfo.InvariantCulture, out num2))
						{
							return false;
						}
						this.anim.SetFloat(text2, num2);
						return true;
					}
					case (AnimatorControllerParameterType)2:
						break;
					case AnimatorControllerParameterType.Int:
					{
						float num2;
						if (text3 == null || !float.TryParse(text3, NumberStyles.Float, CultureInfo.InvariantCulture, out num2))
						{
							return false;
						}
						this.anim.SetInteger(text2, Mathf.RoundToInt(num2));
						return true;
					}
					case AnimatorControllerParameterType.Bool:
					{
						bool flag;
						this.anim.SetBool(text2, text3 == null || (bool.TryParse(text3, out flag) ? flag : (text3 != "0")));
						return true;
					}
					default:
						if (type == AnimatorControllerParameterType.Trigger)
						{
							bool flag;
							if (text3 != null && bool.TryParse(text3, out flag) && !flag)
							{
								this.anim.ResetTrigger(text2);
							}
							else
							{
								this.anim.SetTrigger(text2);
							}
							return true;
						}
						break;
					}
				}
			}
			return false;
		}

		// Token: 0x040038BA RID: 14522
		public PlayerAssetController player;

		// Token: 0x040038BB RID: 14523
		public Animator anim;

		// Token: 0x040038BC RID: 14524
		private const string idleState = "Idle";

		// Token: 0x040038BD RID: 14525
		private const string fightState = "Fight";

		// Token: 0x040038BE RID: 14526
		private Coroutine sequenceRoutine;

		// Token: 0x040038BF RID: 14527
		private static readonly Dictionary<string, Vector2> gaits = new Dictionary<string, Vector2>
		{
			{
				"Walk",
				new Vector2(0.5f, 0.5f)
			},
			{
				"Run",
				new Vector2(1f, 1f)
			},
			{
				"WalkBack",
				new Vector2(0.5f, -0.5f)
			},
			{
				"RunBack",
				new Vector2(1f, -1f)
			}
		};

		// Token: 0x040038C0 RID: 14528
		private const float standCharBlend = 0.001f;

		// Token: 0x040038C1 RID: 14529
		private const float GaitStandSpeed = 0.3f;

		// Token: 0x040038C2 RID: 14530
		private const float GaitRunSpeed = 2.4375f;

		// Token: 0x040038C3 RID: 14531
		private const float GaitMinPlaySpeed = 0.6f;

		// Token: 0x040038C4 RID: 14532
		private const float GaitMaxPlaySpeed = 1.6f;

		// Token: 0x040038C5 RID: 14533
		private bool gaitDriven;

		// Token: 0x040038C6 RID: 14534
		private const int PreviewGaitSettleSteps = 8;

		// Token: 0x040038C7 RID: 14535
		private const float PreviewGaitSettleStep = 0.05f;

		// Token: 0x040038C8 RID: 14536
		private Coroutine gaitRoutine;

		// Token: 0x040038C9 RID: 14537
		private Animator parameterNamesFor;

		// Token: 0x040038CA RID: 14538
		private RuntimeAnimatorController parameterNamesController;

		// Token: 0x040038CB RID: 14539
		private readonly HashSet<string> parameterNames = new HashSet<string>();

		// Token: 0x040038CC RID: 14540
		private const float resetBlendTime = 0.25f;

		// Token: 0x040038CD RID: 14541
		private readonly HashSet<string> changedParameters = new HashSet<string>();

		// Token: 0x040038CE RID: 14542
		private Animator choicesFor;

		// Token: 0x040038CF RID: 14543
		private readonly List<KeyValuePair<string, string>> choices = new List<KeyValuePair<string, string>>();

		// Token: 0x040038D0 RID: 14544
		private readonly Dictionary<string, float> stepLengths = new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x040038D1 RID: 14545
		private RuntimeAnimatorController stepLengthsFor;

		// Token: 0x040038D2 RID: 14546
		private bool previewing;

		// Token: 0x040038D3 RID: 14547
		private const float PreviewFineStep = 0.033333335f;

		// Token: 0x040038D4 RID: 14548
		private const float PreviewCoarseStep = 0.25f;

		// Token: 0x040038D5 RID: 14549
		private const float PreviewFineWindow = 1f;

		// Token: 0x02000E48 RID: 3656
		public struct PreviewAnimation
		{
			// Token: 0x0400542A RID: 21546
			public float Time;

			// Token: 0x0400542B RID: 21547
			public string State;

			// Token: 0x0400542C RID: 21548
			public float BlendTime;
		}

		// Token: 0x02000E49 RID: 3657
		private class PreviewSequence
		{
			// Token: 0x06004EE1 RID: 20193 RVA: 0x001D3D84 File Offset: 0x001D1F84
			public PreviewSequence(string animationstate, float blendTime)
			{
				this.states = animationstate.Split(',', StringSplitOptions.None);
				for (int i = 0; i < this.states.Length; i++)
				{
					this.states[i] = this.states[i].Trim();
				}
				this.blendTime = blendTime;
			}

			// Token: 0x06004EE2 RID: 20194 RVA: 0x001D3DD8 File Offset: 0x001D1FD8
			public bool Step(DialogueSlot slot, float t, int dialogid, int frameid, int slotid)
			{
				while (this.index < this.states.Length)
				{
					if (this.phase == 0)
					{
						if (string.IsNullOrEmpty(this.states[this.index]))
						{
							this.index++;
						}
						else
						{
							this.fromHash = slot.GetState().shortNameHash;
							if (slot.PlayState(dialogid, frameid, this.states[this.index], slotid, this.blendTime, out this.waitHash) && this.index != this.states.Length - 1)
							{
								this.phase = 1;
								this.timeout = t + 2f;
								return false;
							}
							this.index++;
						}
					}
					else
					{
						if (this.phase == 1)
						{
							int shortNameHash = slot.GetState().shortNameHash;
							if (t < this.timeout && ((this.waitHash != 0) ? (shortNameHash != this.waitHash) : (shortNameHash == this.fromHash)))
							{
								return false;
							}
							this.hash = shortNameHash;
							this.phase = 2;
						}
						AnimatorStateInfo state = slot.GetState();
						if (state.shortNameHash == this.hash && DialogueSlot.TimeLeft(state) > this.blendTime)
						{
							return false;
						}
						this.index++;
						this.phase = 0;
					}
				}
				return true;
			}

			// Token: 0x0400542D RID: 21549
			private readonly string[] states;

			// Token: 0x0400542E RID: 21550
			private readonly float blendTime;

			// Token: 0x0400542F RID: 21551
			private int index;

			// Token: 0x04005430 RID: 21552
			private int phase;

			// Token: 0x04005431 RID: 21553
			private int fromHash;

			// Token: 0x04005432 RID: 21554
			private int waitHash;

			// Token: 0x04005433 RID: 21555
			private int hash;

			// Token: 0x04005434 RID: 21556
			private float timeout;
		}
	}
}
