// Writes the images the reader is pointed at.
//
// A sample that reads only clean, straight PNGs proves very little, so besides
// one image per symbology this writes the kinds of picture a real application
// is handed: a label carrying three different symbols, a photo taken at an
// angle and saved as JPEG, and a code shown on a phone in dark mode.
//
// Everything is drawn here, with BluePrint.Barcode and BluePrint.Barcode.Render,
// so the sample needs no image files of its own and you can see exactly what
// went into each picture.

using BluePrint.Barcode;
using BluePrint.Barcode.Render;
using Demo.Shared;
using SkiaSharp;

namespace Demo.Barcode.Reader;

internal static class SampleImages
{
    /// <summary>Writes every sample into <paramref name="folder"/> and returns the file paths in order.</summary>
    public static IReadOnlyList<string> WriteAll(string folder, SKTypeface typeface)
    {
        Directory.CreateDirectory(folder);
        var files = new List<string>();

        // ---- one clean image per symbology ----------------------------------
        int n = 1;
        foreach (var sample in BarcodeSamples.All)
        {
            using var bitmap = Draw(sample.Symbology, sample.Data, typeface, sample.EncodeOptions);
            if (bitmap is null)
                continue;
            using var page = Pad(bitmap, 40, SKColors.White);
            files.Add(Save(page, folder, $"{n++:00}-{sample.FileStem}.png"));
        }

        // ---- a shipping label with three symbols on it -----------------------
        using (var label = new SKBitmap(1000, 560))
        using (var canvas = new SKCanvas(label))
        {
            canvas.Clear(SKColors.White);
            using var border = new SKPaint { Color = SKColors.Black, IsStroke = true, StrokeWidth = 4 };
            canvas.DrawRect(10, 10, 980, 540, border);

            using var shipment = Draw(BarcodeSymbology.Code128, "SHIP-2026-0042", typeface);
            using var tracking = Draw(BarcodeSymbology.QRCode, "TRACK:SHIP-2026-0042", typeface);
            using var product = Draw(BarcodeSymbology.EAN13, "885000123456", typeface);
            Blit(canvas, shipment!, 50, 50);
            Blit(canvas, tracking!, 720, 50);   // right of the Code 128, clear of its quiet zone
            Blit(canvas, product!, 50, 330);
            files.Add(Save(label, folder, "label-three-symbols.png"));
        }

        // ---- a photo: tilted, a little soft, on a grey desk, saved as JPEG ---
        using (var qr = Draw(BarcodeSymbology.QRCode, "Photographed at an angle", typeface))
        using (var photo = new SKBitmap(1200, 900))
        using (var canvas = new SKCanvas(photo))
        {
            canvas.Clear(new SKColor(150, 146, 140));
            using var paper = new SKPaint { Color = new SKColor(238, 236, 230) };
            using var blur = new SKPaint { ImageFilter = SKImageFilter.CreateBlur(1.2f, 1.2f) };
            canvas.Translate(600, 450);
            canvas.RotateDegrees(-17);
            canvas.DrawRect(-qr!.Width / 2f - 60, -qr.Height / 2f - 60, qr.Width + 120, qr.Height + 120, paper);
            Blit(canvas, qr, -qr.Width / 2f, -qr.Height / 2f, blur);
            canvas.Flush();

            using var image = SKImage.FromBitmap(photo);
            using var jpeg = image.Encode(SKEncodedImageFormat.Jpeg, 80);
            string path = Path.Combine(folder, "photo-tilted.jpg");
            File.WriteAllBytes(path, jpeg.ToArray());
            files.Add(path);
        }

        // ---- a phone screen in dark mode: light symbol on a dark background ---
        using (var dark = Draw(BarcodeSymbology.DataMatrix, "DARK-MODE-7781", typeface, background: new SKColor(24, 24, 28), foreground: new SKColor(235, 235, 235)))
        using (var screen = Pad(dark!, 60, new SKColor(24, 24, 28)))
            files.Add(Save(screen, folder, "screen-dark-mode.png"));

        return files;
    }

    /// <summary>Encodes and draws one symbol, or returns null when the value cannot be encoded.</summary>
    private static SKBitmap? Draw(BarcodeSymbology symbology, string data, SKTypeface typeface,
                                  BarcodeEncodeOptions? options = null, SKColor? background = null, SKColor? foreground = null)
    {
        var result = BarcodeEncoders.Default.Encode(symbology, data, options ?? BarcodeEncodeOptions.Default);
        if (!result.IsOk)
        {
            Console.WriteLine($"  {symbology}: cannot encode - {result.Status}: {result.Message}");
            return null;
        }

        var symbol = result.Symbol!;
        bool is2d = symbol.Kind == SymbolKind.Matrix2D;
        int totalCols = symbol.Columns + symbol.QuietZoneLeft + symbol.QuietZoneRight;
        int totalRows = symbol.Rows + 2 * symbol.QuietZoneY;
        int moduleSize = is2d ? Math.Clamp(240 / totalCols, 3, 8) : 3;
        bool showHri = !is2d && !string.IsNullOrEmpty(symbol.HriText);
        int width = totalCols * moduleSize;
        int height = (is2d ? totalRows * moduleSize : 110) + (showHri ? 24 : 0);

        var render = SkiaBarcodeRenderer.Render(new BarcodeRenderRequest
        {
            Symbol = symbol,
            PixelWidth = width,
            PixelHeight = height,
            FixedModuleSize = moduleSize,
            ShowHri = showHri,
            HriTypeface = typeface,
            HriSizePx = 15f,
            Background = background ?? SKColors.White,
            Foreground = foreground ?? SKColors.Black,
        });
        return render.IsOk ? render.Bitmap : null;
    }

    private static SKBitmap Pad(SKBitmap bitmap, int margin, SKColor color)
    {
        var page = new SKBitmap(bitmap.Width + 2 * margin, bitmap.Height + 2 * margin);
        using var canvas = new SKCanvas(page);
        canvas.Clear(color);
        Blit(canvas, bitmap, margin, margin);
        return page;
    }

    /// <summary>Draws a bitmap at whole-pixel scale: nearest sampling keeps every module edge sharp.</summary>
    private static void Blit(SKCanvas canvas, SKBitmap bitmap, float x, float y, SKPaint? paint = null)
    {
        using var image = SKImage.FromBitmap(bitmap);
        canvas.DrawImage(image, x, y, new SKSamplingOptions(SKFilterMode.Nearest), paint);
    }

    private static string Save(SKBitmap bitmap, string folder, string name)
    {
        string path = Path.Combine(folder, name);
        File.WriteAllBytes(path, BarcodePng.Encode(bitmap));
        return path;
    }
}
