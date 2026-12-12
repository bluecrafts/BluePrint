// Reads barcodes and QR codes back out of images, and prints what each image holds.
//
//   dotnet run --project Demo.Barcode.Reader
//
// First it writes a folder of sample images next to its executable - one per
// symbology, plus a label with three symbols on it, a tilted JPEG photo and a
// dark-mode phone screen (see SampleImages.cs). Then it reads every one of them
// with BarcodeReader and prints, for each image, which symbology it found and
// the text that symbol carries.
//
// Point it at your own pictures instead by passing a folder:
//
//   dotnet run --project Demo.Barcode.Reader -- my-photos

using BluePrint.Barcode;
using BluePrint.Barcode.Reader;
using Demo.Barcode.Reader;
using SkiaSharp;

IReadOnlyList<string> images;
if (args.Length > 0)
{
    images = Directory.EnumerateFiles(args[0])
        .Where(f => Path.GetExtension(f).ToLowerInvariant() is ".png" or ".jpg" or ".jpeg" or ".webp" or ".bmp" or ".gif")
        .Order(StringComparer.OrdinalIgnoreCase)
        .ToList();
}
else
{
    using var typeface = SKTypeface.FromFamilyName("Arial") ?? SKTypeface.Default;
    var folder = Path.Combine(AppContext.BaseDirectory, "samples");
    images = SampleImages.WriteAll(folder, typeface);
    Console.WriteLine();
    Console.WriteLine($"  Wrote {images.Count} sample images to {folder}");
}

// ---- 1. read every image ------------------------------------------------------
//
// One reader, created once and reused: it holds no state between calls and is
// safe to share between threads. MaxSymbols lets one image return several
// symbols - the label carries three. Everything else is left at its default:
// every symbology, Balanced effort, half a second at most per image.
var reader = new BarcodeReader(new BarcodeReaderOptions { MaxSymbols = 8 });

Console.WriteLine();
Console.WriteLine("  image                        symbology      text");
Console.WriteLine("  ---------------------------- -------------- ------------------------------------------");

foreach (var path in images)
{
    // A result, never an exception and never null: an image without a readable
    // symbol comes back as NotFound, a file that is not an image as
    // UnsupportedImageFormat, and so on.
    var result = reader.Read(path);
    string name = Path.GetFileName(path);

    if (!result.IsFound)
    {
        Console.WriteLine($"  {name,-28} ({result.Status})");
        continue;
    }

    foreach (var barcode in result.Barcodes)
    {
        string note = barcode.IsInverted ? "   [light on dark]" : "";
        Console.WriteLine($"  {name,-28} {barcode.Symbology,-14} {barcode.Text}{note}");
        name = "";   // the file name only on the first line of an image
    }
}

// ---- 2. tell the reader what you are looking for ---------------------------
//
// A host that knows what it scans should say so. Every symbology left out is
// work the reader skips, and a symbology it does not look for can never be
// misread as one it should. Here the same label is read three ways.
var label = images.FirstOrDefault(p => Path.GetFileName(p) == "label-three-symbols.png");
if (label is not null)
{
    Console.WriteLine();
    Console.WriteLine("  The label again, with options:");

    // Only product codes (EAN-13, EAN-8, UPC-A, UPC-E). Ready-made sets live in
    // BarcodeSymbologySets; any list of symbologies works just as well.
    Show("Symbologies = Retail", new BarcodeReaderOptions
    {
        Symbologies = BarcodeSymbologySets.Retail,
        MaxSymbols = 8,
    });

    // Two symbologies picked by hand.
    Show("Symbologies = [QRCode, Code128]", new BarcodeReaderOptions
    {
        Symbologies = [BarcodeSymbology.QRCode, BarcodeSymbology.Code128],
        MaxSymbols = 8,
    });

    // One symbol, chosen by its content. A result the filter turns down is not
    // returned and does not count towards MaxSymbols, so the reader keeps
    // looking - unlike filtering afterwards, where MaxSymbols = 1 could stop at
    // the wrong symbol. Printed labels are dark on light, so the inverted passes
    // are skipped as well.
    Show("ResultFilter = starts with \"SHIP-\"", new BarcodeReaderOptions
    {
        MaxSymbols = 1,
        Polarity = BarcodePolarity.DarkOnLight,
        ResultFilter = b => b.Text.StartsWith("SHIP-", StringComparison.Ordinal),
    });

    void Show(string title, BarcodeReaderOptions options)
    {
        var result = new BarcodeReader(options).Read(label);
        Console.WriteLine($"    {title}");
        foreach (var barcode in result.Barcodes)
            Console.WriteLine($"      {barcode.Symbology,-14} {barcode.Text}");
        if (!result.IsFound)
            Console.WriteLine($"      ({result.Status})");
    }
}

Console.WriteLine();
