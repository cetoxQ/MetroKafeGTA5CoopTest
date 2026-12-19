using System;
using System.Threading;
using System.Windows;

namespace MetroKafe.CoopPanel;

internal static class Program
{
	[STAThread]
	private static void Main(string[] args)
	{
		string updatedFrom = args.Length == 2 && args[0] == "--guncellendi" ? args[1] : null;
		using Mutex mutex = new Mutex(initiallyOwned: false, "MetroKafeCoopPanel");
		bool owned;
		try
		{
			// Güncellemeden sonra eski panel kapanırken yenisi açılır; eskisinin çıkmasını bekle.
			owned = mutex.WaitOne(updatedFrom != null ? 15000 : 0);
		}
		catch (AbandonedMutexException)
		{
			owned = true;
		}
		if (!owned)
		{
			MessageBox.Show("Kontrol paneli zaten açık.", "IKYG Co-op Kontrol Paneli");
			return;
		}
		try
		{
			new Application().Run(new PanelWindow(updatedFrom));
		}
		finally
		{
			mutex.ReleaseMutex();
		}
	}
}
