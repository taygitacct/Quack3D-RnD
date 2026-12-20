using System;
using UnityEngine;

// Token: 0x020006EC RID: 1772
public static class ArtixUnity
{
	// Token: 0x060033DD RID: 13277 RVA: 0x0016B964 File Offset: 0x00169B64
	public static string KeyCodeName(KeyCode keyCode)
	{
		switch (keyCode)
		{
		case KeyCode.None:
			return "None";
		case (KeyCode)1:
		case (KeyCode)2:
		case (KeyCode)3:
		case (KeyCode)4:
		case (KeyCode)5:
		case (KeyCode)6:
		case (KeyCode)7:
		case (KeyCode)10:
		case (KeyCode)11:
		case (KeyCode)14:
		case (KeyCode)15:
		case (KeyCode)16:
		case (KeyCode)17:
		case (KeyCode)18:
		case (KeyCode)20:
		case (KeyCode)21:
		case (KeyCode)22:
		case (KeyCode)23:
		case (KeyCode)24:
		case (KeyCode)25:
		case (KeyCode)26:
		case (KeyCode)28:
		case (KeyCode)29:
		case (KeyCode)30:
		case (KeyCode)31:
		case KeyCode.Percent:
		case (KeyCode)65:
		case (KeyCode)66:
		case (KeyCode)67:
		case (KeyCode)68:
		case (KeyCode)69:
		case (KeyCode)70:
		case (KeyCode)71:
		case (KeyCode)72:
		case (KeyCode)73:
		case (KeyCode)74:
		case (KeyCode)75:
		case (KeyCode)76:
		case (KeyCode)77:
		case (KeyCode)78:
		case (KeyCode)79:
		case (KeyCode)80:
		case (KeyCode)81:
		case (KeyCode)82:
		case (KeyCode)83:
		case (KeyCode)84:
		case (KeyCode)85:
		case (KeyCode)86:
		case (KeyCode)87:
		case (KeyCode)88:
		case (KeyCode)89:
		case (KeyCode)90:
		case KeyCode.LeftCurlyBracket:
		case KeyCode.Pipe:
		case KeyCode.RightCurlyBracket:
		case KeyCode.Tilde:
			break;
		case KeyCode.Backspace:
			return "Backspace";
		case KeyCode.Tab:
			return "Tab";
		case KeyCode.Clear:
			return "Clear";
		case KeyCode.Return:
			return "Return";
		case KeyCode.Pause:
			return "Pause";
		case KeyCode.Escape:
			return "Esc";
		case KeyCode.Space:
			return "Space";
		case KeyCode.Exclaim:
			return "!";
		case KeyCode.DoubleQuote:
			return "\"";
		case KeyCode.Hash:
			return "#";
		case KeyCode.Dollar:
			return "$";
		case KeyCode.Ampersand:
			return "&";
		case KeyCode.Quote:
			return "'";
		case KeyCode.LeftParen:
			return "(";
		case KeyCode.RightParen:
			return ")";
		case KeyCode.Asterisk:
			return "*";
		case KeyCode.Plus:
			return "+";
		case KeyCode.Comma:
			return ",";
		case KeyCode.Minus:
			return "-";
		case KeyCode.Period:
			return ".";
		case KeyCode.Slash:
			return "/";
		case KeyCode.Alpha0:
			return "0";
		case KeyCode.Alpha1:
			return "1";
		case KeyCode.Alpha2:
			return "2";
		case KeyCode.Alpha3:
			return "3";
		case KeyCode.Alpha4:
			return "4";
		case KeyCode.Alpha5:
			return "5";
		case KeyCode.Alpha6:
			return "6";
		case KeyCode.Alpha7:
			return "7";
		case KeyCode.Alpha8:
			return "8";
		case KeyCode.Alpha9:
			return "9";
		case KeyCode.Colon:
			return ":";
		case KeyCode.Semicolon:
			return ";";
		case KeyCode.Less:
			return "<";
		case KeyCode.Equals:
			return "=";
		case KeyCode.Greater:
			return ">";
		case KeyCode.Question:
			return "?";
		case KeyCode.At:
			return "@";
		case KeyCode.LeftBracket:
			return "[";
		case KeyCode.Backslash:
			return "\\";
		case KeyCode.RightBracket:
			return "]";
		case KeyCode.Caret:
			return "^";
		case KeyCode.Underscore:
			return "_";
		case KeyCode.BackQuote:
			return "`";
		case KeyCode.A:
			return "A";
		case KeyCode.B:
			return "B";
		case KeyCode.C:
			return "C";
		case KeyCode.D:
			return "D";
		case KeyCode.E:
			return "E";
		case KeyCode.F:
			return "F";
		case KeyCode.G:
			return "G";
		case KeyCode.H:
			return "H";
		case KeyCode.I:
			return "I";
		case KeyCode.J:
			return "J";
		case KeyCode.K:
			return "K";
		case KeyCode.L:
			return "L";
		case KeyCode.M:
			return "M";
		case KeyCode.N:
			return "N";
		case KeyCode.O:
			return "O";
		case KeyCode.P:
			return "P";
		case KeyCode.Q:
			return "Q";
		case KeyCode.R:
			return "R";
		case KeyCode.S:
			return "S";
		case KeyCode.T:
			return "T";
		case KeyCode.U:
			return "U";
		case KeyCode.V:
			return "V";
		case KeyCode.W:
			return "W";
		case KeyCode.X:
			return "X";
		case KeyCode.Y:
			return "Y";
		case KeyCode.Z:
			return "Z";
		case KeyCode.Delete:
			return "Del";
		default:
			switch (keyCode)
			{
			case KeyCode.Keypad0:
				return "Keypad 0";
			case KeyCode.Keypad1:
				return "Keypad 1";
			case KeyCode.Keypad2:
				return "Keypad 2";
			case KeyCode.Keypad3:
				return "Keypad 3";
			case KeyCode.Keypad4:
				return "Keypad 4";
			case KeyCode.Keypad5:
				return "Keypad 5";
			case KeyCode.Keypad6:
				return "Keypad 6";
			case KeyCode.Keypad7:
				return "Keypad 7";
			case KeyCode.Keypad8:
				return "Keypad 8";
			case KeyCode.Keypad9:
				return "Keypad 9";
			case KeyCode.KeypadPeriod:
				return ".";
			case KeyCode.KeypadDivide:
				return "/";
			case KeyCode.KeypadMultiply:
				return "*";
			case KeyCode.KeypadMinus:
				return "-";
			case KeyCode.KeypadPlus:
				return "+";
			case KeyCode.KeypadEnter:
				return "Keypad Enter";
			case KeyCode.KeypadEquals:
				return "=";
			case KeyCode.UpArrow:
				return "Up Arrow";
			case KeyCode.DownArrow:
				return "Down Arrow";
			case KeyCode.RightArrow:
				return "Right Arrow";
			case KeyCode.LeftArrow:
				return "Left Arrow";
			case KeyCode.Insert:
				return "Insert";
			case KeyCode.Home:
				return "Home";
			case KeyCode.End:
				return "End";
			case KeyCode.PageUp:
				return "Page Up";
			case KeyCode.PageDown:
				return "Page Down";
			case KeyCode.F1:
				return "F1";
			case KeyCode.F2:
				return "F2";
			case KeyCode.F3:
				return "F3";
			case KeyCode.F4:
				return "F4";
			case KeyCode.F5:
				return "F5";
			case KeyCode.F6:
				return "F6";
			case KeyCode.F7:
				return "F7";
			case KeyCode.F8:
				return "F8";
			case KeyCode.F9:
				return "F9";
			case KeyCode.F10:
				return "F10";
			case KeyCode.F11:
				return "F11";
			case KeyCode.F12:
				return "F12";
			case KeyCode.F13:
				return "F13";
			case KeyCode.F14:
				return "F14";
			case KeyCode.F15:
				return "F15";
			case KeyCode.Numlock:
				return "NumLock";
			case KeyCode.CapsLock:
				return "CapsLock";
			case KeyCode.ScrollLock:
				return "ScrollLock";
			case KeyCode.RightShift:
				return "Right Shift";
			case KeyCode.LeftShift:
				return "Left Shift";
			case KeyCode.RightControl:
				return "Right Ctrl";
			case KeyCode.LeftControl:
				return "Left Ctrl";
			case KeyCode.RightAlt:
				return "Right Alt";
			case KeyCode.LeftAlt:
				return "Left Alt";
			case KeyCode.Mouse0:
				return "Left Click";
			case KeyCode.Mouse1:
				return "Right Click";
			case KeyCode.Mouse2:
				return "Middle Click";
			case KeyCode.Mouse3:
				return "Mouse 4";
			case KeyCode.Mouse4:
				return "Mouse 5";
			case KeyCode.Mouse5:
				return "Mouse 6";
			case KeyCode.Mouse6:
				return "Mouse 7";
			case KeyCode.JoystickButton0:
				return "(A)";
			case KeyCode.JoystickButton1:
				return "(B)";
			case KeyCode.JoystickButton2:
				return "(X)";
			case KeyCode.JoystickButton3:
				return "(Y)";
			case KeyCode.JoystickButton4:
				return "(RB)";
			case KeyCode.JoystickButton5:
				return "(LB)";
			case KeyCode.JoystickButton6:
				return "(Back)";
			case KeyCode.JoystickButton7:
				return "(Start)";
			case KeyCode.JoystickButton8:
				return "(LS)";
			case KeyCode.JoystickButton9:
				return "(RS)";
			case KeyCode.JoystickButton10:
				return "J10";
			case KeyCode.JoystickButton11:
				return "J11";
			case KeyCode.JoystickButton12:
				return "J12";
			case KeyCode.JoystickButton13:
				return "J13";
			case KeyCode.JoystickButton14:
				return "J14";
			case KeyCode.JoystickButton15:
				return "J15";
			case KeyCode.JoystickButton16:
				return "J16";
			case KeyCode.JoystickButton17:
				return "J17";
			case KeyCode.JoystickButton18:
				return "J18";
			case KeyCode.JoystickButton19:
				return "J19";
			}
			break;
		}
		return keyCode.ToString();
	}
}
