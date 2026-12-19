using System;
using System.Threading;
using System.Windows;

namespace Poyraz.Launcher;

internal static class Program
{
	[STAThread]
	private static void Main()
	{
		bool createdNew;
		using (new Mutex(initiallyOwned: true, "PoyrazLanLauncher", out createdNew))
		{
			if (!createdNew)
			{
				MessageBox.Show("IKYG launcher ya da co-op test aracı zaten açık. Aynı anda yalnızca biri çalışabilir.", "IKYG Co-op Test");
				return;
			}
			new Application().Run(new CoopWindow());
		}
	}
}
