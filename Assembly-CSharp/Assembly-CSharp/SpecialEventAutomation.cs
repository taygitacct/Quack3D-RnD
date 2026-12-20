using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x02000730 RID: 1840
public class SpecialEventAutomation : MonoBehaviour
{
	// Token: 0x06003509 RID: 13577 RVA: 0x00173489 File Offset: 0x00171689
	public void Start()
	{
		Chat.Instance.chatInput.onChatSubmit += this.OnChatSubmit;
	}

	// Token: 0x0600350A RID: 13578 RVA: 0x001734A6 File Offset: 0x001716A6
	public void OnDestroy()
	{
		Chat.Instance.chatInput.onChatSubmit -= this.OnChatSubmit;
	}

	// Token: 0x0600350B RID: 13579 RVA: 0x001734C4 File Offset: 0x001716C4
	private bool HandleCommand(string command, string[] args)
	{
		uint num = <PrivateImplementationDetails>.ComputeStringHash(command);
		if (num <= 1702306534U)
		{
			if (num <= 771402418U)
			{
				if (num <= 273690397U)
				{
					if (num != 225642847U)
					{
						if (num != 273690397U)
						{
							return false;
						}
						if (!(command == "/add"))
						{
							return false;
						}
						if (args.Length < 2)
						{
							Chat.AddMessage(InterfaceColors.Chat.Red.ToBBCode() + "/add <varname> <number>");
							return true;
						}
						float num2 = 0f;
						if (!float.TryParse(args[1], out num2))
						{
							Chat.AddMessage(InterfaceColors.Chat.Red.ToBBCode() + "/add <varname> <number>");
							return true;
						}
						if (this.floatValueDictionary.ContainsKey(args[0]))
						{
							Dictionary<string, float> dictionary = this.floatValueDictionary;
							string key = args[0];
							dictionary[key] += num2;
							Chat.AddMessage(InterfaceColors.Chat.Yellow.ToBBCode() + string.Format("Updated {0} to {1} within the dictionary", args[0], this.floatValueDictionary[args[0]]));
							return true;
						}
						this.floatValueDictionary.Add(args[0], num2);
						Chat.AddMessage(InterfaceColors.Chat.Yellow.ToBBCode() + string.Format("{0} doesn't exist within the dictionary. It has been added.", args[0]));
						return true;
					}
					else
					{
						if (!(command == "/moveright"))
						{
							return false;
						}
						OmniMovementController omniMovementController = UnityEngine.Object.FindObjectOfType<OmniMovementController>();
						float num3;
						if (args.Length == 0)
						{
							num3 = 1f;
						}
						else
						{
							num3 = float.Parse(args[0]);
						}
						Vector3 vector = new Vector3(num3, 0f, 0f);
						omniMovementController.transform.Translate(vector);
						return true;
					}
				}
				else if (num != 735719808U)
				{
					if (num != 771402418U)
					{
						return false;
					}
					if (!(command == "/moveleft"))
					{
						return false;
					}
					OmniMovementController omniMovementController = UnityEngine.Object.FindObjectOfType<OmniMovementController>();
					float num3;
					if (args.Length == 0)
					{
						num3 = 1f;
					}
					else
					{
						num3 = float.Parse(args[0]);
					}
					Vector3 vector = new Vector3(-num3, 0f, 0f);
					omniMovementController.transform.Translate(vector);
					return true;
				}
				else
				{
					if (!(command == "/startrec"))
					{
						return false;
					}
					this.recording = true;
					this.recordingValues = new List<string>();
					Chat.AddMessage(InterfaceColors.Chat.Green.ToBBCode() + "Recording has started.");
					return true;
				}
			}
			else if (num <= 884210955U)
			{
				if (num != 877214550U)
				{
					if (num != 884210955U)
					{
						return false;
					}
					if (!(command == "/saverec"))
					{
						return false;
					}
					if (args.Length < 1)
					{
						Chat.AddMessage(InterfaceColors.Chat.Red.ToBBCode() + "/saverec filename.txt");
						return true;
					}
					using (StreamWriter streamWriter = new StreamWriter(Path.Combine(this.routineDirectory, args[0])))
					{
						using (List<string>.Enumerator enumerator = this.recordingValues.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								string value = enumerator.Current;
								streamWriter.WriteLine(value);
							}
							return true;
						}
					}
				}
				else
				{
					if (!(command == "/runlocal"))
					{
						return false;
					}
					if (args.Length == 0)
					{
						Chat.AddMessage("Please enter a file name.");
						return true;
					}
					this.LoadRoutineLocal(args[0]);
					return true;
				}
			}
			else if (num != 915491344U)
			{
				if (num != 1594120349U)
				{
					if (num != 1702306534U)
					{
						return false;
					}
					if (!(command == "/set"))
					{
						return false;
					}
					if (args.Length < 2)
					{
						Chat.AddMessage(InterfaceColors.Chat.Red.ToBBCode() + "/set <varname> <number>");
						return true;
					}
					float num4 = 0f;
					if (float.TryParse(args[1], out num4))
					{
						if (this.floatValueDictionary.ContainsKey(args[0]))
						{
							this.floatValueDictionary[args[0]] = num4;
						}
						else
						{
							this.floatValueDictionary.Add(args[0], num4);
						}
						Chat.AddMessage(InterfaceColors.Chat.Yellow.ToBBCode() + string.Format("Added {0} - {1} to the dictionary", args[0], num4));
						return true;
					}
					Chat.AddMessage(InterfaceColors.Chat.Red.ToBBCode() + "/set <varname> <number>");
					return true;
				}
				else
				{
					if (!(command == "/rotate"))
					{
						return false;
					}
					OmniMovementController omniMovementController = UnityEngine.Object.FindObjectOfType<OmniMovementController>();
					float num3;
					if (args.Length == 0)
					{
						num3 = 1f;
					}
					else
					{
						num3 = float.Parse(args[0]);
					}
					Vector3 vector = new Vector3(0f, num3, 0f);
					omniMovementController.transform.Rotate(vector, Space.Self);
					return true;
				}
			}
			else
			{
				if (!(command == "/moveforward"))
				{
					return false;
				}
				OmniMovementController omniMovementController = UnityEngine.Object.FindObjectOfType<OmniMovementController>();
				float num3;
				if (args.Length == 0)
				{
					num3 = 1f;
				}
				else
				{
					num3 = float.Parse(args[0]);
				}
				Vector3 vector = new Vector3(0f, 0f, num3);
				omniMovementController.transform.Translate(vector);
				return true;
			}
		}
		else if (num <= 2823525093U)
		{
			if (num <= 2402921388U)
			{
				if (num != 2382882074U)
				{
					if (num != 2402921388U)
					{
						return false;
					}
					if (!(command == "/getloc"))
					{
						return false;
					}
					OmniMovementController omniMovementController = UnityEngine.Object.FindObjectOfType<OmniMovementController>();
					Chat.AddMessage(string.Format("Your current position {0} {1} {2}", omniMovementController.transform.position.x, omniMovementController.transform.position.y, omniMovementController.transform.position.z));
					return true;
				}
				else
				{
					if (!(command == "/screenshot"))
					{
						return false;
					}
					string arg;
					if (args.Length < 1)
					{
						arg = "monster";
					}
					else
					{
						arg = args[0];
					}
					if (!Directory.Exists("C:/Screenshots"))
					{
						Directory.CreateDirectory("C:/Screenshots");
					}
					RenderTexture renderTexture = new RenderTexture(1920, 1080, 24);
					Camera.main.targetTexture = renderTexture;
					Texture2D texture2D = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
					Camera.main.Render();
					RenderTexture.active = renderTexture;
					texture2D.ReadPixels(new Rect(0f, 0f, 1920f, 1080f), 0, 0);
					Camera.main.targetTexture = null;
					RenderTexture.active = null;
					UnityEngine.Object.Destroy(renderTexture);
					byte[] bytes = texture2D.EncodeToPNG();
					string text = string.Format("C:/Screenshots/{0}.png", arg);
					File.WriteAllBytes(text, bytes);
					Debug.Log(string.Format("Took screenshot: {0}", text));
					return true;
				}
			}
			else if (num != 2578200184U)
			{
				if (num != 2823525093U)
				{
					return false;
				}
				if (!(command == "/clearvars"))
				{
					return false;
				}
			}
			else
			{
				if (!(command == "/stoprec"))
				{
					return false;
				}
				this.recording = false;
				Chat.AddMessage(InterfaceColors.Chat.Green.ToBBCode() + "Recording has stopped.");
				return true;
			}
		}
		else if (num <= 3184088788U)
		{
			if (num != 2825122574U)
			{
				if (num != 3184088788U)
				{
					return false;
				}
				if (!(command == "/rotateabsolute"))
				{
					return false;
				}
				OmniMovementController omniMovementController = UnityEngine.Object.FindObjectOfType<OmniMovementController>();
				float num3;
				if (args.Length == 0)
				{
					num3 = 1f;
				}
				else
				{
					num3 = float.Parse(args[0]);
				}
				Vector3 vector = new Vector3(0f, num3, 0f);
				omniMovementController.transform.Rotate(vector, Space.World);
				return true;
			}
			else
			{
				if (!(command == "/movebackward"))
				{
					return false;
				}
				OmniMovementController omniMovementController = UnityEngine.Object.FindObjectOfType<OmniMovementController>();
				float num3;
				if (args.Length == 0)
				{
					num3 = 1f;
				}
				else
				{
					num3 = float.Parse(args[0]);
				}
				Vector3 vector = new Vector3(0f, 0f, -num3);
				omniMovementController.transform.Translate(vector);
				return true;
			}
		}
		else if (num != 3194272148U)
		{
			if (num != 3712264204U)
			{
				if (num != 4038933047U)
				{
					return false;
				}
				if (!(command == "/run"))
				{
					return false;
				}
				if (args.Length == 0)
				{
					Chat.AddMessage("Please enter a file name.");
					return true;
				}
				base.StartCoroutine(this.LoadRoutineRemote(args[0]));
				return true;
			}
			else
			{
				if (!(command == "/setpos"))
				{
					return false;
				}
				OmniMovementController omniMovementController = UnityEngine.Object.FindObjectOfType<OmniMovementController>();
				float x = 0f;
				float y = 0f;
				float z = 0f;
				if (!float.TryParse(args[0], out x))
				{
					Chat.AddMessage(InterfaceColors.Chat.Red.ToBBCode() + string.Format("Invalid number inserted for X: {0}", args[0]));
					return true;
				}
				if (!float.TryParse(args[1], out y))
				{
					Chat.AddMessage(InterfaceColors.Chat.Red.ToBBCode() + string.Format("Invalid number inserted for Y: {0}", args[1]));
					return true;
				}
				if (!float.TryParse(args[2], out z))
				{
					Chat.AddMessage(InterfaceColors.Chat.Red.ToBBCode() + string.Format("Invalid number inserted for Z: {0}", args[2]));
					return true;
				}
				Vector3 vector = new Vector3(x, y, z);
				omniMovementController.transform.localPosition = vector;
				return true;
			}
		}
		else
		{
			if (!(command == "/label"))
			{
				return false;
			}
			return true;
		}
		this.floatValueDictionary.Clear();
		Chat.AddMessage(InterfaceColors.Chat.Yellow.ToBBCode() + "Cleared variable dictionary.");
		return true;
	}

	// Token: 0x0600350C RID: 13580 RVA: 0x00173E14 File Offset: 0x00172014
	public void OnChatSubmit(string msg)
	{
		if (msg.Length > 0 && (Entities.Instance.me.AccessLevel >= 50 || Entities.Instance.me.name.ToLower() == "nazzer"))
		{
			string[] array = msg.Split(' ', StringSplitOptions.None);
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = array[i].Trim();
				string pattern = "(?<=\\{)(.*?)(?=\\})";
				string value = Regex.Match(array[i], pattern, RegexOptions.IgnoreCase | RegexOptions.Singleline).Value;
				if (this.floatValueDictionary.ContainsKey(value))
				{
					array[i] = Regex.Replace(array[i], "{(.*?)}", this.floatValueDictionary[value].ToString() ?? "");
				}
			}
			msg = string.Join(" ", array);
			string text = array[0].ToLower();
			string[] array2 = msg.Split(new string[]
			{
				array[0]
			}, StringSplitOptions.RemoveEmptyEntries);
			if (this.recording && text != "/stoprec")
			{
				if (text == "/logpos")
				{
					OmniMovementController omniMovementController = UnityEngine.Object.FindObjectOfType<OmniMovementController>();
					this.recordingValues.Add(string.Format("/setpos {0} {1} {2}", omniMovementController.transform.position.x, omniMovementController.transform.position.y, omniMovementController.transform.position.z));
				}
				else
				{
					this.recordingValues.Add(msg);
				}
			}
			if (array2.Length == 0)
			{
				array2 = new string[0];
			}
			else
			{
				array2 = array2[0].Split(new string[]
				{
					" "
				}, StringSplitOptions.RemoveEmptyEntries);
			}
			this.HandleCommand(text, array2);
		}
	}

	// Token: 0x0600350D RID: 13581 RVA: 0x00173FC7 File Offset: 0x001721C7
	private IEnumerator LoadRoutineRemote(string file)
	{
		using (UnityWebRequest www = UnityWebRequest.Get(this.RemoteURL + file))
		{
			string errorTitle = "Loading Error";
			string friendlyMsg = "Failed to load event routine.";
			string customContext = "URL: " + www.url;
			yield return www.SendWebRequest();
			customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
			if (www.isHttpError)
			{
				ErrorReporting.Instance.ReportHttpError(errorTitle, friendlyMsg, www.error, www.responseCode, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else if (www.isNetworkError)
			{
				ErrorReporting.Instance.ReportNetworkError(errorTitle, friendlyMsg, www.error, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else if (www.error != null)
			{
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, www.error, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else
			{
				this.routineLines = www.downloadHandler.text.Split(new string[]
				{
					System.Environment.NewLine
				}, StringSplitOptions.RemoveEmptyEntries);
				base.StartCoroutine(this.HandleRoutine());
			}
			errorTitle = null;
			friendlyMsg = null;
			customContext = null;
		}
		UnityWebRequest www = null;
		yield break;
		yield break;
	}

	// Token: 0x0600350E RID: 13582 RVA: 0x00173FE0 File Offset: 0x001721E0
	private void LoadRoutineLocal(string file)
	{
		if (!Directory.Exists(this.routineDirectory))
		{
			Directory.CreateDirectory(this.routineDirectory);
		}
		if (File.Exists(this.routineDirectory + file))
		{
			this.routineLines = File.ReadAllLines(this.routineDirectory + file);
			base.StartCoroutine(this.HandleRoutine());
			return;
		}
		Chat.AddMessage("That routine doesn't exist.");
	}

	// Token: 0x0600350F RID: 13583 RVA: 0x00174048 File Offset: 0x00172248
	private IEnumerator HandleRoutine()
	{
		Dictionary<string, int> pointers = new Dictionary<string, int>();
		for (int i = 0; i < this.routineLines.Length; i++)
		{
			string text = this.routineLines[i];
			string[] array = text.Split(' ', StringSplitOptions.None);
			string a2 = array[0].ToLower();
			string[] array2 = text.Split(new string[]
			{
				array[0]
			}, StringSplitOptions.RemoveEmptyEntries);
			if (array2.Length == 0)
			{
				array2 = new string[0];
			}
			else
			{
				array2 = array2[0].Split(new string[]
				{
					" "
				}, StringSplitOptions.RemoveEmptyEntries);
			}
			if (a2 == "/label")
			{
				if (array2.Length == 0)
				{
					Chat.AddMessage(string.Format("Unnamed label found on line {0}", i + 1));
				}
				else
				{
					pointers.Add(array2[0], i);
				}
			}
		}
		int num2;
		for (int a = 0; a < this.routineLines.Length; a = num2 + 1)
		{
			string text2 = this.routineLines[a];
			string[] array3 = text2.Split(' ', StringSplitOptions.None);
			for (int j = 0; j < array3.Length; j++)
			{
				array3[j] = array3[j].Trim();
				string pattern = "(?<=\\{)(.*?)(?=\\})";
				string value = Regex.Match(array3[j], pattern, RegexOptions.IgnoreCase | RegexOptions.Singleline).Value;
				if (this.floatValueDictionary.ContainsKey(value))
				{
					array3[j] = Regex.Replace(array3[j], "{(.*?)}", this.floatValueDictionary[value].ToString() ?? "");
				}
			}
			text2 = string.Join(" ", array3);
			string text3 = array3[0].ToLower();
			string[] array4 = text2.Split(new string[]
			{
				array3[0]
			}, StringSplitOptions.RemoveEmptyEntries);
			if (array4.Length == 0)
			{
				array4 = new string[0];
			}
			else
			{
				array4 = array4[0].Split(new string[]
				{
					" "
				}, StringSplitOptions.RemoveEmptyEntries);
			}
			if (!(text3 == "/if"))
			{
				if (!(text3 == "/jmp"))
				{
					float executionDelay;
					if (!(text3 == "/execdelay"))
					{
						float seconds;
						if (!(text3 == "/wait"))
						{
							if (text3 == "/end")
							{
								Chat.AddMessage(InterfaceColors.Chat.Yellow.ToBBCode() + "Ending routine.");
								yield break;
							}
							if (!this.HandleCommand(text3, array4))
							{
								Chat.AddMessage(InterfaceColors.Chat.Yellow.ToBBCode() + "Sending " + text2);
								Chat.Instance.OnChatSubmit(text2);
							}
						}
						else if (array4.Length == 0)
						{
							Chat.AddMessage(InterfaceColors.Chat.Red.ToBBCode() + "Sleep has no arguments provided.");
						}
						else if (float.TryParse(array4[0], out seconds))
						{
							Chat.AddMessage(InterfaceColors.Chat.Yellow.ToBBCode() + "Sleeping for " + seconds.ToString() + " second(s).");
							yield return new WaitForSeconds(seconds);
						}
						else
						{
							Chat.AddMessage(InterfaceColors.Chat.Red.ToBBCode() + "Invalid sleep number provided.");
						}
					}
					else if (array4.Length == 0)
					{
						Chat.AddMessage(InterfaceColors.Chat.Red.ToBBCode() + "Execdelay has no arguments provided.");
					}
					else if (float.TryParse(array4[0], out executionDelay))
					{
						Chat.AddMessage(InterfaceColors.Chat.Yellow.ToBBCode() + "Setting ExecutationDelay to " + executionDelay.ToString() + " second(s).");
						this.ExecutionDelay = executionDelay;
					}
					else
					{
						Chat.AddMessage(InterfaceColors.Chat.Red.ToBBCode() + "Invalid execdelay number provided.");
					}
				}
				else if (array4.Length == 0)
				{
					Chat.AddMessage(string.Format("Unable to execute jmp, no label provided. Line {0}", a + 1));
				}
				else if (pointers.ContainsKey(array4[0]))
				{
					a = pointers[array4[0]];
				}
				else
				{
					Chat.AddMessage(string.Format("Unable to find label {0} on line {1}", array4[0], a + 1));
				}
			}
			else if (array4.Length < 4)
			{
				Chat.AddMessage(InterfaceColors.Chat.Red.ToBBCode() + "/if varname operator number label");
			}
			else
			{
				float num = 0f;
				if (float.TryParse(array4[2], out num))
				{
					if (this.floatValueDictionary.ContainsKey(array4[0]))
					{
						string a3 = array4[1];
						if (!(a3 == ">"))
						{
							if (!(a3 == "<"))
							{
								if (!(a3 == "="))
								{
									Chat.AddMessage(InterfaceColors.Chat.Red.ToBBCode() + "Invalid operator provided");
								}
								else if (this.floatValueDictionary[array4[0]] == num)
								{
									if (pointers.ContainsKey(array4[3]))
									{
										a = pointers[array4[3]];
									}
									else
									{
										Chat.AddMessage(string.Format("Unable to find label {0} on line {1}", array4[3], a + 1));
									}
								}
							}
							else if (this.floatValueDictionary[array4[0]] < num)
							{
								if (pointers.ContainsKey(array4[3]))
								{
									a = pointers[array4[3]];
								}
								else
								{
									Chat.AddMessage(string.Format("Unable to find label {0} on line {1}", array4[3], a + 1));
								}
							}
						}
						else if (this.floatValueDictionary[array4[0]] > num)
						{
							if (pointers.ContainsKey(array4[3]))
							{
								a = pointers[array4[3]];
							}
							else
							{
								Chat.AddMessage(string.Format("Unable to find label {0} on line {1}", array4[3], a + 1));
							}
						}
					}
					else
					{
						Chat.AddMessage(InterfaceColors.Chat.Red.ToBBCode() + string.Format("{0} doesn't exist within the dictionary", array4[0]));
					}
				}
				else
				{
					Chat.AddMessage(InterfaceColors.Chat.Red.ToBBCode() + "Invalid value provided for value.");
				}
			}
			yield return new WaitForSeconds(this.ExecutionDelay);
			num2 = a;
		}
		yield break;
	}

	// Token: 0x040032B3 RID: 12979
	private string routineDirectory = "D:/aq3dscripts/";

	// Token: 0x040032B4 RID: 12980
	public string RemoteURL = "https://www.adambohn.com/routines/";

	// Token: 0x040032B5 RID: 12981
	public float ExecutionDelay;

	// Token: 0x040032B6 RID: 12982
	public string[] routineLines;

	// Token: 0x040032B7 RID: 12983
	public List<string> recordingValues;

	// Token: 0x040032B8 RID: 12984
	public bool recording;

	// Token: 0x040032B9 RID: 12985
	public Dictionary<string, float> floatValueDictionary = new Dictionary<string, float>();
}
