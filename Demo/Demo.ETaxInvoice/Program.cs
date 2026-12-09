// Thai e-Tax documents as PDF/A-3: one PDF a person reads, with the XML a
// machine reads inside it.
//
//   dotnet run --project Demo.ETaxInvoice
//
// For each document in Samples/documents the program
//
//   1. builds the e-Tax XML from the document          (InvoiceXml.cs)
//   2. fills the report with the same document         (Invoice.Rows)
//   3. exports PDF/A-3U with the XML attached as the
//      Alternative of the page, plus the e-Tax XMP
//      properties                                       (ETaxPdfA3.cs)
//
// and writes both files to etax/ next to the executable: the PDF to send, and
// the XML on its own so it can be compared with what a reader extracts.
//
// The data, the XML and the e-Tax values are the application's. BluePrint lays
// out the page and writes a valid PDF/A-3 file around whatever it is given.

using BluePrint.Render;
using BluePrint.Render.Text;

string baseDir = AppContext.BaseDirectory;

// ---- fonts -----------------------------------------------------------------------
// The form is drawn with the Sarabun files in fonts/, never with fonts installed
// on the machine, so a Linux server gives the same pages as a Windows desk.
// PDF/A requires every font to be embedded; BluePrint embeds what it draws with.
BpFonts.UseBundledFonts(Path.Combine(baseDir, "fonts"), fallbackFamily: "Sarabun");
BluePrintPdf.BpFontPolicy.PreferInstalledFonts = false;

string template = File.ReadAllText(Path.Combine(baseDir, "Samples", "etax-invoice.bpt"));
string outDir = Directory.CreateDirectory(Path.Combine(baseDir, "etax")).FullName;

var documents = Directory.GetFiles(Path.Combine(baseDir, "Samples", "documents"), "*.json")
                         .OrderBy(f => f, StringComparer.Ordinal)
                         .ToList();
if (documents.Count == 0)
{
    Console.Error.WriteLine("No document in Samples/documents.");
    return 1;
}

Console.WriteLine($"Writing to {outDir}");
foreach (string path in documents)
{
    string name = Path.GetFileNameWithoutExtension(path);
    var doc = Invoice.Load(path);

    // 1. the XML
    byte[] xml = InvoiceXml.Build(doc);
    File.WriteAllBytes(Path.Combine(outDir, name + ".xml"), xml);

    // 2. the report, filled with the rows of the same document
    var report = new BluePrintDocument();
    report.LoadBpt(template);
    report.SetData(doc.Rows());

    // 3. PDF/A-3U with the XML inside
    string pdfPath = Path.Combine(outDir, name + ".pdf");
    report.ExportToPdf(pdfPath, options: ETaxPdfA3.Options(doc, xml));

    Console.WriteLine($"  {name + ".pdf",-30} {doc.DocumentType,-12} {doc.Id,-16} {doc.Lines.Count,3} lines  " +
                      $"total {doc.GrandTotal,12:N2}");
}

Console.WriteLine();
Console.WriteLine("Check the files with any PDF/A validator (for example veraPDF, profile 3U),");
Console.WriteLine($"and extract {ETaxPdfA3.XmlFileName} from a PDF to compare it with the .xml file written beside it.");
return 0;
