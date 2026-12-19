using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace MetroKafe.CoopPanel;

internal class PanelWindow : Window
{
	private readonly TextBlock _panelVer = new TextBlock();
	private readonly TextBlock _launcherVer = new TextBlock();
	private readonly TextBlock _latest = new TextBlock { Text = "denetlenmedi" };
	private readonly TextBlock _state = new TextBlock { TextWrapping = TextWrapping.Wrap, FontWeight = FontWeights.SemiBold };
	private readonly TextBox _notes = new TextBox { IsReadOnly = true, Height = 90, TextWrapping = TextWrapping.Wrap, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
	private readonly Button _check = new Button { Content = "Güncellemeleri denetle" };
	private readonly Button _update = new Button { Content = "Güncelle", IsEnabled = false };
	private readonly Button _open = new Button { Content = "Launcher'ı aç" };
	private readonly ProgressBar _bar = new ProgressBar { Height = 6, IsIndeterminate = false, Visibility = Visibility.Hidden };
	private readonly TextBox _log = new TextBox { IsReadOnly = true, Height = 120, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, TextWrapping = TextWrapping.Wrap, FontFamily = new FontFamily("Consolas"), FontSize = 12.0 };
	private Updater.Release _release;
	private bool _busy;

	public PanelWindow(string updatedFrom)
	{
		Title = "IKYG Co-op Kontrol Paneli " + Updater.Show(Updater.PanelVersion);
		Width = 520.0;
		SizeToContent = SizeToContent.Height;
		ResizeMode = ResizeMode.CanMinimize;
		WindowStartupLocation = WindowStartupLocation.CenterScreen;
		FontSize = 13.0;
		try
		{
			Icon = System.Windows.Interop.Imaging.CreateBitmapSourceFromHIcon(System.Drawing.Icon.ExtractAssociatedIcon(Updater.PanelPath).Handle, Int32Rect.Empty, System.Windows.Media.Imaging.BitmapSizeOptions.FromEmptyOptions());
		}
		catch (Exception)
		{
		}

		StackPanel root = new StackPanel { Margin = new Thickness(14.0) };
		Content = root;
		root.Children.Add(Group("Sürümler", Row("Kontrol paneli", _panelVer), Row("Launcher", _launcherVer), Row("GitHub'daki son sürüm", _latest), _state));
		root.Children.Add(Group("Sürüm notları", _notes));
		_check.Click += (s, e) => Check();
		_update.Click += (s, e) => Apply();
		_open.Click += (s, e) => OpenLauncher();
		root.Children.Add(Group("İşlemler", Line(_check, _update, _open), _bar));
		root.Children.Add(Group("Kayıt", _log));

		Loaded += async (s, e) =>
		{
			Versions();
			if (updatedFrom != null)
			{
				Log("Güncelleme tamamlandı: " + updatedFrom + " → " + Updater.Show(Updater.PanelVersion));
			}
			await Task.Run(() => Updater.Sweep());
			Check();
		};
	}

	private static GroupBox Group(string title, params UIElement[] items)
	{
		StackPanel panel = new StackPanel { Margin = new Thickness(6.0) };
		foreach (UIElement item in items)
		{
			if (item is FrameworkElement fe)
			{
				fe.Margin = new Thickness(0.0, 3.0, 0.0, 3.0);
			}
			panel.Children.Add(item);
		}
		return new GroupBox { Header = title, Content = panel, Margin = new Thickness(0.0, 0.0, 0.0, 8.0) };
	}

	private static Grid Row(string label, FrameworkElement field)
	{
		Grid grid = new Grid();
		grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(170.0) });
		grid.ColumnDefinitions.Add(new ColumnDefinition());
		grid.Children.Add(new TextBlock { Text = label });
		Grid.SetColumn(field, 1);
		grid.Children.Add(field);
		return grid;
	}

	private static WrapPanel Line(params Button[] items)
	{
		WrapPanel panel = new WrapPanel();
		foreach (Button b in items)
		{
			b.Margin = new Thickness(0.0, 0.0, 10.0, 0.0);
			b.Padding = new Thickness(12.0, 4.0, 12.0, 4.0);
			panel.Children.Add(b);
		}
		return panel;
	}

	private void Log(string s)
	{
		_log.AppendText(DateTime.Now.ToString("HH:mm:ss") + "  " + s + "\r\n");
		_log.ScrollToEnd();
	}

	private void Versions()
	{
		_panelVer.Text = Updater.Show(Updater.PanelVersion);
		_launcherVer.Text = Updater.LauncherVersion == null ? "bulunamadı (" + Updater.LauncherFile + " bu klasörde değil)" : Updater.Show(Updater.LauncherVersion);
		_open.IsEnabled = Updater.LauncherVersion != null;
	}

	private void Busy(bool on)
	{
		_busy = on;
		_check.IsEnabled = !on;
		_update.IsEnabled = !on && _release != null && Updater.Needed(_release);
		_bar.IsIndeterminate = on;
		_bar.Visibility = on ? Visibility.Visible : Visibility.Hidden;
	}

	private async void Check()
	{
		if (_busy)
		{
			return;
		}
		Busy(on: true);
		Log("GitHub'da son sürüm denetleniyor (" + Updater.Repo + ")...");
		try
		{
			_release = await Task.Run(() => Updater.Latest());
			_latest.Text = Updater.Show(_release.Version);
			_notes.Text = _release.Notes.Trim() == "" ? "(not yok)" : _release.Notes.Trim();
			bool needed = Updater.Needed(_release);
			_state.Foreground = needed ? Brushes.DarkOrange : Brushes.SeaGreen;
			_state.Text = needed ? "Yeni sürüm var. Güncelle'ye basınca launcher ve kontrol paneli birlikte güncellenir." : "İki program da güncel.";
			Log("Son sürüm " + Updater.Show(_release.Version) + (needed ? ", güncelleme var." : ", güncelsin."));
		}
		catch (Exception ex)
		{
			_release = null;
			_latest.Text = "alınamadı";
			_state.Foreground = Brushes.Firebrick;
			_state.Text = ex is InvalidOperationException ? ex.Message : "Denetlenemedi. İnternet bağlantısını kontrol et.";
			Log("Denetlenemedi: " + Message(ex));
		}
		finally
		{
			Busy(on: false);
		}
	}

	private async void Apply()
	{
		if (_busy || _release == null)
		{
			return;
		}
		if (!CloseLaunchers())
		{
			return;
		}
		Busy(on: true);
		Updater.Release r = _release;
		string before = Updater.Show(Updater.PanelVersion);
		try
		{
			await Task.Run(() => Updater.Download(r, s => Dispatcher.Invoke(() => Log(s))));
			if (Updater.RunningLaunchers().Length > 0)
			{
				throw new InvalidOperationException("Launcher indirme sırasında yeniden açılmış. Kapatıp tekrar dene.");
			}
			Updater.Swap(Updater.LauncherPath);
			Log("Launcher " + Updater.Show(r.Version) + " oldu.");
			Updater.Swap(Updater.PanelPath);
			Log("Kontrol paneli yeniden başlatılıyor...");
			Process.Start(new ProcessStartInfo(Updater.PanelPath, "--guncellendi " + before)
			{
				UseShellExecute = false,
				WorkingDirectory = Updater.Dir
			});
			Application.Current.Shutdown();
		}
		catch (Exception ex)
		{
			Updater.Discard();
			Log("Güncelleme yapılamadı: " + Message(ex));
			if (ex is UnauthorizedAccessException)
			{
				Log("Bu klasöre yazma izni yok. Kontrol panelini yönetici olarak çalıştır ya da programları yazılabilir bir klasöre taşı.");
			}
			Versions();
			Busy(on: false);
		}
	}

	private bool CloseLaunchers()
	{
		Process[] running = Updater.RunningLaunchers();
		if (running.Length == 0)
		{
			return true;
		}
		if (MessageBox.Show("Launcher açık. Güncellemek için kapatılması gerekiyor. Kapatılsın mı?", Title, MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			Log("Güncelleme iptal edildi, launcher açık kaldı.");
			return false;
		}
		foreach (Process p in running)
		{
			p.CloseMainWindow();
		}
		foreach (Process p in running)
		{
			// Sunucuda oyuncu varsa launcher kapatmadan önce onay ister, kullanıcıya zaman tanı.
			if (!p.WaitForExit(30000))
			{
				Log("Launcher kapanmadı. Elle kapatıp tekrar dene.");
				return false;
			}
		}
		Log("Launcher kapatıldı.");
		return true;
	}

	private void OpenLauncher()
	{
		try
		{
			Process.Start(new ProcessStartInfo(Updater.LauncherPath) { WorkingDirectory = Updater.Dir });
		}
		catch (Exception ex)
		{
			Log("Launcher açılamadı: " + ex.Message);
		}
	}

	private static string Message(Exception ex)
	{
		return ex is System.Net.WebException w && w.Response == null ? "sunucuya ulaşılamadı (" + w.Status + ")" : ex.Message;
	}
}
