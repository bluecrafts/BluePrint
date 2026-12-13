
# BluePrint

**Fast, free, and flexible reporting for .NET.** Design once. Render anywhere.

BluePrint is an open reporting library for .NET. Design a report once, then
render it to PDF, Excel, HTML, a printer, or a live preview inside your own WPF
application - straight from your code, with no report server and no extra
infrastructure to run.

<p align="center">
  <img src="media/blueprint-studio.png" alt="BluePrint Studio, the standalone report designer, showing a report open in the designer with its property panel" width="800">
</p>

*BluePrint Studio - the standalone designer built on the same `BluePrint.Designer`
control you can embed in your own application.*

## Why BluePrint

- **Open and free** - free to use, including in the commercial products you
  sell. No per-report fees, no runtime license, no registration.
- **Fast to use** - a report is one `.bpt` file and a few lines of C#. Load it,
  retrieve the data, export or print. Nothing to deploy beside your application.
- **Reports in minutes** - lay a report out visually, drag fields in from the
  query, and start from finished templates instead of a blank page.
- **Embed it in your WPF app** - put the preview, or the complete report
  designer, inside your own C# WPF window, so your users never leave your
  application to view or change a report.
- **A designer application included** - **BluePrint Studio** designs, previews
  and saves `.bpt` reports on its own, connected to your database.

### One report, many outputs

| Design it in | Save it as | Render it to |
| --- | --- | --- |
| BluePrint Studio, or the designer inside your own app | one `.bpt` file | PDF, Excel, HTML, CSV, image, a printer, or the WPF preview |

The same definition drives every target, so the PDF you send matches the page
your user previewed.

### The designer, inside your application

`BluePrintDesignerControl` is the designer from Studio as a WPF control: put it
in a window, a dialog, or a tab of your own application. Ship reports with your
software, and let your users adjust a layout or build a new one without a change
to your source code - a natural fit for ERP, POS, accounting, inventory and other
line-of-business software. [`Demo.Designer`](Demo/Demo.Designer) shows it hosted
in a small application.

### What you can build

Invoices, receipts, purchase orders, customer statements, sales and financial
reports, grouped reports with totals, crosstabs, charts, label sheets, barcode
and QR documents, and business forms.

This repository is where BluePrint is distributed and documented. It carries the
released binaries, the sample projects, and the place to report a problem.

## Six lines to a printed report

BluePrint is BluePrintDocument-centric: one `BluePrintDocument` does it all.
Create it, load it, retrieve, print. That is the whole program - here for
the invoice in [`NorthwindBpt`](NorthwindBpt), reading the SQLite copy of
Northwind in [`NorthwindDB`](NorthwindDB):

```csharp
using System.IO;
using BluePrint.Render;
using BluePrint.Render.WPF;        // Print() - WPF, Windows only
using Microsoft.Data.Sqlite;

// 1. create the report
var report = new BluePrintDocument();

// 2. load the definition - LoadBpt takes the content of the .bpt, not its path
report.LoadBpt(File.ReadAllText("nw-05-invoice.bpt"));

// 3. connect to the database
await using var connection = new SqliteConnection("Data Source=northwind.db");

// 4. retrieve - runs the query in the .bpt, and keeps the rows in the report
await report.RetrieveAsync(connection, new Dictionary<string, object?> { ["OrderId"] = 11077L });

// 5. print - to the default printer
report.Print();

// 6. export to PDF
report.ExportToPdf("invoice-11077.pdf");
```

### What happens underneath

- `RetrieveAsync` runs the report's own query - the main one and every lookup,
  with `@OrderId` bound for SQLite. The connection is opened for the retrieve and
  closed again; an open one, or one inside a transaction, is used and left open.
- Print and export use the rows the report holds, so there is nothing more to
  pass. `ExportToExcel`, `ExportToHtml`, `ExportToCsv` and `ExportToImage` work
  the same way, and every export can write to a stream instead of a file.
- BluePrint ships no database driver: reference the one for your database
  (here `Microsoft.Data.Sqlite`). `Print()` comes with
  `BlueCrafts.BluePrint.Render.WPF`; without it, everything else runs on
  `BlueCrafts.BluePrint.Render` alone, on Windows or Linux.
- Rows you already have - a `List<T>` from Entity Framework or Dapper - go in
  with `report.SetData(list)` instead of the retrieve.

[`Demo.Render`](Demo/Demo.Render) and [`Demo.Preview`](Demo/Demo.Preview) run
this same invoice four ways, ready to build.

## Document

Documentation with worked examples for reports, expressions, and data sources lives on the
[BluePrint wiki](https://github.com/bluecrafts/BluePrint/wiki).

## Packages

| Package | What it gives you |
| --- | --- |
| [`BlueCrafts.BluePrint.Render`](https://www.nuget.org/packages/BlueCrafts.BluePrint.Render) | the report engine: load a `.bpt` definition, export to PDF, Excel, HTML or print |
| [`BlueCrafts.BluePrint.Render.WPF`](https://www.nuget.org/packages/BlueCrafts.BluePrint.Render.WPF) | `BluePrintPreviewControl`, the on-screen preview for WPF |
| [`BlueCrafts.BluePrint.Designer`](https://www.nuget.org/packages/BlueCrafts.BluePrint.Designer) | `BluePrintDesignerControl`, an embeddable WPF report designer |
| [`BlueCrafts.BluePrint.Barcode`](https://www.nuget.org/packages/BlueCrafts.BluePrint.Barcode) | barcode and QR symbols, and a reader that decodes them from images, with no third party barcode dependency |

Each package depends on the one below it, so install only the package that
matches what you are building and the rest of the chain comes with it.

```
dotnet add package BlueCrafts.BluePrint.Render
```

| Package | Target framework |
| --- | --- |
| `BlueCrafts.BluePrint.Barcode`, `BlueCrafts.BluePrint.Render` | `net10.0` |
| `BlueCrafts.BluePrint.Render.WPF`, `BlueCrafts.BluePrint.Designer` | `net10.0-windows` with `<UseWPF>true</UseWPF>` |

Every package carries its own readme with a quick start, shown on its page on
nuget.org.

## BluePrint Studio

The standalone report designer ships as a binary, attached to each release. It
hosts the designer and the preview together, and reads and writes the same
`.bpt` files the libraries do.

## Barcodes

`BlueCrafts.BluePrint.Barcode` is the symbol generator the report engine uses,
and it stands on its own. There is no third party barcode library behind it, and
no graphics dependency at all until you ask for pixels.

| Family | Symbologies |
| --- | --- |
| Linear | Code 39, Code 128, ITF, Codabar |
| Retail | EAN-13, EAN-8, UPC-A, UPC-E |
| GS1 | GS1-128, GS1 DataMatrix |
| 2D | QR Code, DataMatrix, PDF417, Aztec |
| Payment | Swiss QR (QR-bill) - the barcode only; the bill data is yours, and SIX does not certify BluePrint. See the barcode reference in the manual |

Encoding returns a grid of modules with no unit attached to it, which you can
write straight out as SVG, or draw as a bitmap through `BluePrint.Barcode.Render`.
A value the symbology cannot carry comes back as a reason instead: a bad check
digit, a character outside its set, more data than it holds.

<p align="center">
  <img src="media/blueprint-barcode.png" alt="The Demo.Barcode.Wpf sample showing EAN-13, EAN-8, UPC-A, UPC-E, GS1-128, GS1 DataMatrix, QR Code and DataMatrix symbols side by side, each with the number of modules it uses" width="800">
</p>

*`Demo/Demo.Barcode.Wpf` - every symbology on screen, re-encoded as you type and
drawn as vector geometry by about a hundred lines of WPF.*

### Barcode Reader

The same package also reads barcodes back. `BarcodeReader` finds and decodes
every symbology above in photos, scans, screenshots, raw camera buffers and
video frames, and returns which symbology it found and the text it carries -
several symbols per image if you ask for them. You can tell it what to look for
(symbologies, polarity, effort, how many results) so it reads faster. It needs
no other software and no licence, and gives the same result on Windows and
Linux.

The manual explains it step by step:
[Reading Barcodes From Images](https://github.com/bluecrafts/BluePrint/wiki/Render-17-Reading-Barcodes).
[`Demo/Demo.Barcode.Reader`](Demo/Demo.Barcode.Reader) is a ready-to-run
example: it writes a folder of sample images - one per symbology, a label with
three symbols, a tilted photo and a dark-mode phone screen - then reads every
one and prints what each image holds. Pass a folder to read your own pictures
instead.

## Samples

`Demo/` holds small, self-contained projects: the smallest thing that renders a
report, the preview control in a WPF window, the designer embedded in a host
application, and three that use the barcode package on its own - one writing every
symbology out as SVG and PNG, one drawing them on screen with WPF, and one reading
them back out of images. The three
report samples all open the same report, an invoice from the Northwind database
below, so the same output can be followed from the designer to the preview to
the PDF. Each builds against the published packages, so what you read is what
you would write.

[`Showcase/`](Showcase/) holds complete applications. `LabelPrinting` designs a
label, fills it from a CSV or Excel file and prints it straight to a label
printer - over USB, the network, the Windows spooler or a serial port - as a
1-bit image in TSPL, ZPL, EPL or EZPL, with no printer driver in
between. `ReceiptPrinting` opens ready-made receipt forms for 80 mm and 58 mm
paper, fills them from the Northwind database with retrieval arguments and
prints them to a receipt printer in ESC/POS, the same way - from a three-line
receipt to one of 5,000 lines. `Localization` prints one invoice report in seven
languages - English, German, Japanese, Korean, Thai, Lao and Chinese - with the
dates, numbers and fonts of each, and shows seven ways to keep the translations,
from inside the report to files and a translator's CSV file.
`SharingHTMLReportsViaEmail` sends one of seven monthly Northwind reports -
tables, charts and a crosstab - as HTML in the body of an email, with inline
styles that Gmail and Outlook keep and the charts as pictures inside the
message, through SMTP, an `.eml` file or your own mail program.
`ReportServer` is an ASP.NET Core API and a web page: it renders six Northwind
reports - among them invoices with a Code 128 barcode and a QR code - with the
conditions picked in the browser, sends them one page at a
time as HTML, restyles them with CSS themes and prints the page on the screen or
downloads a PDF - on Windows, on Linux or in Docker.

<table>
  <tr>
    <td align="center" width="50%">
      <a href="Showcase/LabelPrinting"><img src="Showcase/LabelPrinting/media/labelprinting-preview.png" alt="LabelPrinting: the Preview tab with product labels as the 1-bit image the printer will receive" width="380"></a><br>
      <a href="Showcase/LabelPrinting"><code>LabelPrinting</code></a>
    </td>
    <td align="center" width="50%">
      <a href="Showcase/ReceiptPrinting"><img src="Showcase/ReceiptPrinting/media/receiptprinting-main.png" alt="ReceiptPrinting: an 80 mm receipt for a Northwind order as the 1-bit image the printer will receive, with the printer profile beside it" width="380"></a><br>
      <a href="Showcase/ReceiptPrinting"><code>ReceiptPrinting</code></a>
    </td>
  </tr>
  <tr>
    <td align="center" width="50%">
      <a href="Showcase/Localization"><img src="Showcase/Localization/media/localization-main.png" alt="Localization: a Northwind invoice in Thai, with the language list and the translation sources beside it" width="380"></a><br>
      <a href="Showcase/Localization"><code>Localization</code></a>
    </td>
    <td align="center" width="50%">
      <a href="Showcase/SharingHTMLReportsViaEmail"><img src="Showcase/SharingHTMLReportsViaEmail/media/sharinghtml-email.png" alt="SharingHTMLReportsViaEmail: the Monthly Sales Dashboard for April 1998 as the email will be sent, with its three charts, and the email settings beside it" width="380"></a><br>
      <a href="Showcase/SharingHTMLReportsViaEmail"><code>SharingHTMLReportsViaEmail</code></a>
    </td>
  </tr>
  <tr>
    <td align="center" width="50%">
      <a href="Showcase/ReportServer"><img src="Showcase/ReportServer/media/reportserver-paper.png" alt="ReportServer: the Sales Dashboard of 1997 in the browser, one page from the server, with the reports and their conditions beside it" width="380"></a><br>
      <a href="Showcase/ReportServer"><code>ReportServer</code></a>
    </td>
    <td align="center" width="50%">
      <a href="Showcase/ReportServer"><img src="Showcase/ReportServer/media/reportserver-table.png" alt="ReportServer: a page of Sales by Employee as a plain table styled by the Ocean theme" width="380"></a><br>
      <a href="Showcase/ReportServer"><code>ReportServer</code> - Table layout, Ocean theme</a>
    </td>
  </tr>
</table>

[`SampleReport/`](SampleReport/) holds finished `.bpt` report templates you can open
in Studio directly, five of which need no data source at all.

[`NorthwindBpt/`](NorthwindBpt/) holds twenty-nine more built on the classic
Northwind database - real queries, retrieval arguments, lookup datasets,
subbands, crosstabs, charts and barcodes.

[`NorthwindDB/`](NorthwindDB/) holds that database - a SQLite file that runs with no
server, plus the same tables and rows as a SQL script for SQL Server, PostgreSQL,
MySQL, Oracle and Firebird, so the samples can be pointed at a real server instead.

## Text rendering

Text measurement and line breaking use ICU. On Linux install `libicu` and set
`DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false`; on Alpine use `icu-libs` together
with `icu-data-full`, because `icu-data-en` omits the Thai dictionary.

## Getting help

| | |
| --- | --- |
| A bug in a published package or in Studio | open an issue |
| A security vulnerability | see `SECURITY.md` - do not open a public issue |
| Improving the docs or the samples | see `CONTRIBUTING.md` |

## Buy me a coffee

BluePrint is built and maintained independently, and everything here is free to use. If it saved you 
an afternoon of work, you are welcome to buy me a coffee. A $10 contribution is a nice way to say thanks, 
but any amount is fine, and none of it unlocks anything.

The coffee fund runs on Bitcoin:

<img src="media/readme-donate-btc.png" alt="QR code for the Bitcoin address below" width="200" align="left" hspace="20" vspace="6">

```
bc1q62zsxh2qmrsplpg4vu8lesev5y7hgjlra8v455
```

The QR code holds **exactly the address printed above** and nothing else - scan it, then check the
first and last few characters against the text before you send anything.

<br clear="left">

> **Warning: this page is the only official address.** We never send a donation address by email,
> chat, or issue comment, and we never ask you to send funds to a different address. If you see one
> anywhere else, it is not ours - come back here and check.

A coffee is a gift, not a purchase: it does not create a support contract, a warranty, or a promise
to build a particular feature. If you need any of those, get in touch about a commercial license.

## License

BluePrint is free to use, including for commercial work. Build it into your
applications, your internal tools, and the products and services you sell, and ship
it to your customers - no fee and no registration.

Only enterprises (annual revenue above USD 10 million, counting affiliates) need a
commercial license, and only for production use. Evaluation, development, and
testing stay free.

The full text is in `LICENSE.txt`, and a copy is included in every package.
Commercial licenses and questions: craftman@bluecrafts.co

---

<p align="center">
  <strong>BluePrint</strong> - fast, free, and flexible reporting for .NET.<br>
  If it is useful to you, a star on GitHub helps others find it.
</p>
