using StageManager.Native;
using StageManager.Native.Window;
using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace StageManager.Model
{
	[System.Diagnostics.DebuggerDisplay("{Title}")]
	public class WindowModel : INotifyPropertyChanged
	{
		//If you get 'dllimport unknown'-, then add 'using System.Runtime.InteropServices;'
		[DllImport("gdi32.dll", EntryPoint = "DeleteObject")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool DeleteObject([In] IntPtr hObject);

		private IWindow _window = null!;
		private ImageSource? _iconSource;

		public event PropertyChangedEventHandler? PropertyChanged;

		public WindowModel(IWindow window)
		{
			Window = window ?? throw new ArgumentNullException(nameof(window));
		}

		private void RaisePropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string memberName = "")
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(memberName));
		}

		public string Title => _window.Title.Length > 20 ? _window.Title.Substring(0, 17) + " ..." : _window.Title;

		public ImageSource? ImageSourceFromBitmap(System.Drawing.Bitmap bmp)
		{
			if (bmp is null)
				return null;

			var handle = bmp.GetHbitmap();
			try
			{
				return Imaging.CreateBitmapSourceFromHBitmap(handle, IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
			}
			finally { DeleteObject(handle); }
		}

		public static ImageSource? IconToImageSource(System.Drawing.Icon? icon)
		{
			if (icon is null)
				return null;

			var imageSource = Imaging.CreateBitmapSourceFromHIcon(
				icon.Handle,
				Int32Rect.Empty,
				BitmapSizeOptions.FromEmptyOptions());

			imageSource.Freeze();
			return imageSource;
		}

		// The taskbar re-reads a window's icon whenever the app changes it, and many apps only
		// publish theirs after the first paint. Reading it once at registration therefore
		// froze the exe's fallback icon on tiles whose window icon arrived a moment later.
		// While the icon is only a fallback it is re-read at a low rate, a few times.
		private const int MaxIconRetries = 8;
		private static readonly TimeSpan IconRetryInterval = TimeSpan.FromSeconds(2);
		private bool _iconIsFallback;
		private int _iconRetries;
		private DateTime _lastIconAttempt = DateTime.MinValue;

		private ImageSource? _badgedIcon;

		private ImageSource? ResolveIcon()
		{
			if (_iconSource is null) return null;
			if (!Services.SidebarLayout.IconBackgrounds || _iconSource is not BitmapSource bitmap)
				return _iconSource;
			return _badgedIcon ??= IconBadge.Apply(bitmap);
		}

		public ImageSource? Icon
		{
			get
			{
				if (_iconSource != null && !(_iconIsFallback && _iconRetries < MaxIconRetries
					&& DateTime.UtcNow - _lastIconAttempt >= IconRetryInterval))
					return ResolveIcon();

				if (_iconSource != null)
					_iconRetries++;
				_lastIconAttempt = DateTime.UtcNow;

				var win = (WindowsWindow)Window;
				using var icon = win.ExtractIcon();
				var fresh = IconToImageSource(icon);
				_iconIsFallback = !win.LastIconFromWindow;
				if (fresh != null)
				{
					_iconSource = fresh;
					_badgedIcon = null;
				}
				return ResolveIcon();
			}
		}

		// Scaled dimensions for the DWM thumbnail preview. These are updated by the owning SceneModel
		// whenever the window collection is (re)evaluated so that the preview keeps the correct aspect
		// ratio relative to other windows in the same scene.
		private double _previewWidth = 120; // default fallback
		private double _previewHeight = 90; // default fallback

		public double PreviewWidth
		{
			get => _previewWidth;
			set
			{
				if (Math.Abs(_previewWidth - value) > 0.1)
				{
					_previewWidth = value;
					RaisePropertyChanged();
				}
			}
		}

		public double PreviewHeight
		{
			get => _previewHeight;
			set
			{
				if (Math.Abs(_previewHeight - value) > 0.1)
				{
					_previewHeight = value;
					RaisePropertyChanged();
				}
			}
		}

		public IWindow Window
		{
			get => _window;
			set
			{
				_window = value;

				RaisePropertyChanged();
				RaisePropertyChanged(nameof(Title));
				RaisePropertyChanged(nameof(Handle));
			}
		}

		public IntPtr Handle => _window?.Handle ?? IntPtr.Zero;
	}
}
