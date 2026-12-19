using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace Poyraz.Launcher;

public static class HookPrompt
{
	private delegate bool EnumProc(IntPtr h, IntPtr l);

	private const int Yes = 6;

	private const int No = 7;

	private const int WM_GETTEXT = 13;

	private const int BM_CLICK = 245;

	[DllImport("user32")]
	private static extern bool EnumWindows(EnumProc p, IntPtr l);

	[DllImport("user32")]
	private static extern bool EnumChildWindows(IntPtr h, EnumProc p, IntPtr l);

	[DllImport("user32")]
	private static extern bool IsWindowVisible(IntPtr h);

	[DllImport("user32")]
	private static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);

	[DllImport("user32")]
	private static extern IntPtr GetDlgItem(IntPtr h, int id);

	[DllImport("user32")]
	private static extern bool PostMessageW(IntPtr h, int m, IntPtr w, IntPtr l);

	[DllImport("user32", CharSet = CharSet.Unicode)]
	private static extern int GetClassNameW(IntPtr h, StringBuilder s, int n);

	[DllImport("user32", CharSet = CharSet.Unicode)]
	private static extern IntPtr SendMessageTimeoutW(IntPtr h, int m, IntPtr w, StringBuilder s, int flags, int ms, out IntPtr r);

	private static string TextOf(IntPtr h)
	{
		StringBuilder stringBuilder = new StringBuilder(4096);
		SendMessageTimeoutW(h, 13, (IntPtr)stringBuilder.Capacity, stringBuilder, 2, 200, out var _);
		return stringBuilder.ToString();
	}

	public static int Dismiss()
	{
		HashSet<uint> pids = new HashSet<uint>();
		string[] array = new string[4] { "GTA5", "GTA5_Enhanced", "PlayGTAV", "GTAVLauncher" };
		for (int i = 0; i < array.Length; i++)
		{
			Process[] processesByName = Process.GetProcessesByName(array[i]);
			foreach (Process process in processesByName)
			{
				using (process)
				{
					pids.Add((uint)process.Id);
				}
			}
		}
		if (pids.Count == 0)
		{
			return 0;
		}
		int found = 0;
		EnumWindows((IntPtr h, IntPtr l) =>
		{
			GetWindowThreadProcessId(h, out var pid);
			if (!pids.Contains(pid) || !IsWindowVisible(h))
			{
				return true;
			}
			StringBuilder stringBuilder = new StringBuilder(32);
			GetClassNameW(h, stringBuilder, 32);
			if (stringBuilder.ToString() != "#32770" || GetDlgItem(h, 6) == IntPtr.Zero || GetDlgItem(h, 7) == IntPtr.Zero)
			{
				return true;
			}
			string text = "";
			EnumChildWindows(h, (IntPtr c, IntPtr x) =>
			{
				text = text + TextOf(c) + "\n";
				return true;
			}, IntPtr.Zero);
			text = text.ToUpperInvariant();
			int num = (text.Contains("CHECK FOR SCRIPT HOOK V UPDATES") ? 1 : ((text.Contains("UNKNOWN GAME VERSION") && text.Contains("SCRIPTHOOKV")) ? 2 : 0));
			if (num == 0)
			{
				return true;
			}
			PostMessageW(GetDlgItem(h, 7), 245, IntPtr.Zero, IntPtr.Zero);
			found = num;
			return false;
		}, IntPtr.Zero);
		return found;
	}
}
