using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace StageManager.Model
{
	/// <summary>
	/// Puts an app icon that has no background of its own on a rounded square, in the style of
	/// iOS app icons. The square is dark for light icons and light for dark ones, so the
	/// glyph always contrasts with whatever sits behind it.
	/// </summary>
	internal static class IconBadge
	{
		// Share of the icon's area that is opaque above which it is taken to carry its own
		// background (a plated square). A round glyph such as WhatsApp covers ~78 %.
		private const double OwnBackgroundCoverage = 0.88;

		private const double Canvas = 100.0;
		private const double Inset = 16.0;
		private const double CornerRadius = 22.0;

		public static ImageSource Apply(BitmapSource raw)
		{
			try
			{
				var bgra = new FormatConvertedBitmap(raw, PixelFormats.Bgra32, null, 0);
				int w = bgra.PixelWidth, h = bgra.PixelHeight;
				if (w < 4 || h < 4) return raw;

				var px = new byte[w * h * 4];
				bgra.CopyPixels(px, w * 4, 0);

				double alphaSum = 0, lumSum = 0;
				for (int i = 0; i < px.Length; i += 4)
				{
					double a = px[i + 3] / 255.0;
					if (a <= 0) continue;
					double lum = (0.2126 * px[i + 2] + 0.7152 * px[i + 1] + 0.0722 * px[i]) / 255.0;
					alphaSum += a;
					lumSum += lum * a;
				}

				double coverage = alphaSum / (w * h);
				if (alphaSum <= 0 || coverage >= OwnBackgroundCoverage) return raw;

				bool darkBackground = lumSum / alphaSum >= 0.5;
				var top = darkBackground ? Color.FromRgb(0x4A, 0x50, 0x5C) : Color.FromRgb(0xFF, 0xFF, 0xFF);
				var bottom = darkBackground ? Color.FromRgb(0x1F, 0x22, 0x29) : Color.FromRgb(0xDD, 0xE1, 0xE8);

				var fill = new LinearGradientBrush(top, bottom, 90.0);
				fill.Freeze();
				var edge = new SolidColorBrush(Color.FromArgb(0x40, 0x80, 0x80, 0x80));
				edge.Freeze();
				var pen = new Pen(edge, 1.5);
				pen.Freeze();

				var group = new DrawingGroup();
				group.Children.Add(new GeometryDrawing(fill, pen, new RectangleGeometry(new Rect(1, 1, Canvas - 2, Canvas - 2), CornerRadius, CornerRadius)));
				group.Children.Add(new ImageDrawing(raw, new Rect(Inset, Inset, Canvas - 2 * Inset, Canvas - 2 * Inset)));
				group.ClipGeometry = new RectangleGeometry(new Rect(0, 0, Canvas, Canvas));
				group.Freeze();

				var image = new DrawingImage(group);
				image.Freeze();
				return image;
			}
			catch (Exception ex)
			{
				Log.Info("ICON", $"Badge failed, using plain icon: {ex.Message}");
				return raw;
			}
		}
	}
}
