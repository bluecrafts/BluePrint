# Northwind Reports

Forty-five reports built on the classic **Northwind** sample database, running on **SQLite** - a
single file, no server, nothing to install.

These cover the things the [external-data samples](../SampleReport/README.md) cannot: real queries, retrieval
arguments, lookup datasets, and subbands.

---

## Setup, once

| | |
|---|---|
| **1** | Copy the `DataProvider` folder from the release next to `BluePrint.Studio.exe` |
| **2** | Start Studio, and check **Database > Database Profile...** shows **SQLite** with its driver name, not *unavailable* |
| **3** | **Database > Database Profile...** and add a profile pointing at `NorthwindDB/SQLite/northwind.db` |

The connection string is just the path to the file:

```
Data Source=path\to\NorthwindDB\SQLite\northwind.db
```

After that, open any report and press **Retrieve**.

> The `DataProvider` folder holds the SQLite driver. BluePrint ships no database driver inside the
> program - this folder is how you add one, and the same mechanism works for every other supported
> database. See **Connecting to a Database** in the BluePrint manual.

---

## The twelve standard Northwind reports

| Report | Shows |
|---|---|
| [`nw-01-alphabetical-list-of-products.bpt`](nw-01-alphabetical-list-of-products.bpt) | A plain list with a three-table join, sorted by name |
| [`nw-02-catalog.bpt`](nw-02-catalog.bpt) | A catalogue: one page per category, with the **category picture from a database blob** |
| [`nw-03-customer-labels.bpt`](nw-03-customer-labels.bpt) | **Label report** - mailing labels, two across |
| [`nw-04-employee-sales-by-country.bpt`](nw-04-employee-sales-by-country.bpt) | **Two levels of grouping** with subtotals at each |
| [`nw-05-invoice.bpt`](nw-05-invoice.bpt) | A full invoice for one order, chosen by a **retrieval argument**, with a barcode |
| [`nw-06-products-by-category.bpt`](nw-06-products-by-category.bpt) | Stock levels, with **colours from an expression** on anything at or below its reorder level |
| [`nw-07-sales-by-category.bpt`](nw-07-sales-by-category.bpt) | Sales per product with each one's **share of its group total** |
| [`nw-08-sales-by-year.bpt`](nw-08-sales-by-year.bpt) | **Crosstab** - categories down the side, year and quarter across the top |
| [`nw-09-ten-most-expensive-products.bpt`](nw-09-ten-most-expensive-products.bpt) | A top-ten list, ranked with `Row()` |
| [`nw-14-sales-totals-by-amount.bpt`](nw-14-sales-totals-by-amount.bpt) | Large orders sorted by value, split into **bands the query works out per row** |
| [`nw-15-summary-of-sales-by-quarter.bpt`](nw-15-summary-of-sales-by-quarter.bpt) | A summary with **no detail rows at all** - the detail band is there, at zero height |
| [`nw-16-summary-of-sales-by-year.bpt`](nw-16-summary-of-sales-by-year.bpt) | Quarters within years, with a **running total** and each line's share of the whole |

## Four that show what BluePrint adds

| Report | Shows |
|---|---|
| [`nw-10-orders-with-lines.bpt`](nw-10-orders-with-lines.bpt) | **Subband** - each order prints its own lines underneath, from a second query |
| [`nw-11-lookup-functions.bpt`](nw-11-lookup-functions.bpt) | **`Lookup`, `LookupSet` and `Join`** - values pulled from other queries by id |
| [`nw-12-sales-dashboard.bpt`](nw-12-sales-dashboard.bpt) | Column, line, and pie **charts** over one set of rows |
| [`nw-13-employee-directory.bpt`](nw-13-employee-directory.bpt) | **Photos from the database** on an image element, text that grows with its content, and portable functions throughout |

## Eight more, for the things a real report ends up needing

| Report | Shows |
|---|---|
| [`nw-17-monthly-sales-by-employee.bpt`](nw-17-monthly-sales-by-employee.bpt) | A **date range entered at run time**, and a **stacked column chart** of the same rows |
| [`nw-18-shipping-performance.bpt`](nw-18-shipping-performance.bpt) | Late and unshipped orders, where a **missing date stays missing** instead of counting as zero |
| [`nw-19-customer-statement.bpt`](nw-19-customer-statement.bpt) | **One page per customer**, with a running balance down their orders |
| [`nw-20-product-sales-abc.bpt`](nw-20-product-sales-abc.bpt) | Products ranked by sales, with a **cumulative percentage** and an A/B/C grade |
| [`nw-21-employee-territories.bpt`](nw-21-employee-territories.bpt) | Staff by region, each with the **list of territories read from a second query** |
| [`nw-22-reorder-list-by-supplier.bpt`](nw-22-reorder-list-by-supplier.bpt) | Stock to reorder, with a **QR code** of the supplier's contact card and a drawn frame |
| [`nw-23-customer-address-book.bpt`](nw-23-customer-address-book.bpt) | Customers in alphabetical sections, **grouped on a letter the query works out** |
| [`nw-24-sales-by-country-crosstab.bpt`](nw-24-sales-by-country-crosstab.bpt) | A second crosstab: countries down the side, years across the top |

## Six that fill in the rest of what BluePrint draws

| Report | Shows |
|---|---|
| [`nw-25-chart-gallery.bpt`](nw-25-chart-gallery.bpt) | **Area, scatter, stacked bar and 100 per cent stacked** over one set of rows |
| [`nw-26-barcode-symbologies.bpt`](nw-26-barcode-symbologies.bpt) | The same code as **Code128, DataMatrix, PDF417 and Aztec**, side by side |
| [`nw-27-client-side-filter.bpt`](nw-27-client-side-filter.bpt) | A query with **no WHERE clause** - the report decides which rows to keep |
| [`nw-28-sales-and-orders-crosstab.bpt`](nw-28-sales-and-orders-crosstab.bpt) | A crosstab with **two measures in every cell** |
| [`nw-29-order-settlement-slip.bpt`](nw-29-order-settlement-slip.bpt) | **Slots** - the goods on the left and the discounts on the right, from one query, line beside line |
| [`nw-30-lookup-across-tables.bpt`](nw-30-lookup-across-tables.bpt) | **Lookups that join several tables** - customer, salesperson and shipper from a four-table query, and each order's lines from a three-table one, with no `AS` on the table columns |

## Five that are three sheets wide

Each of these is 54 cm wide, so it prints on **three sheets side by side** (A4 portrait, 18 cm of
content per sheet). Every sheet has its own column headings and its own page footer, because headers
and footers are placed where they are drawn - an element at x = 0 only appears on the first sheet.
The footer shows `Page()`, `VPage()`, `HPage()`, `TotalVPages()` and `TotalHPages()` on every sheet,
together with totals "for page", which are the same on all three sheets of one row of pages.

| Report | Shows |
|---|---|
| [`nw-31-wide-order-register.bpt`](nw-31-wide-order-register.bpt) | **Row, group, page and report functions** - `Row()`, `GetRow()`, `RowCount()`, `GroupNumber()`, `ReportName()`, a four-step calculation, running totals and shares at every level, `First`/`Last`/`Min`/`Max` of a group, a country heading repeated on every page but a shipper heading that is not, and the report footer printed at the bottom |
| [`nw-32-wide-product-text-and-math.bpt`](nw-32-wide-product-text-and-math.bpt) | **Text and number functions** - about twenty-five text functions and fifteen rounding and math functions, `conditionalFormats` on a stock status, and a colour built with `RGB()` |
| [`nw-33-wide-order-calendar.bpt`](nw-33-wide-order-calendar.bpt) | **Date and time functions** in three group levels (year, quarter, month) - dates are built in the report with `Date(year, month, day)`, days to ship are counted three ways that must agree, and orders not yet shipped stay empty |
| [`nw-34-wide-customer-aggregates.bpt`](nw-34-wide-customer-aggregates.bpt) | **Every aggregate** over order lines in three group levels - `distinct` counts and freight counted once per order (next to the wrong per-line total), running totals at every level, `Percent` and `CumulativePercent`, and lines sorted by a calculated amount |
| [`nw-35-wide-report-options.bpt`](nw-35-wide-report-options.bpt) | **Report options** - a new page and new page numbers for each category with `GroupTotalPages()`, a German report culture, rows that grow with wrapped text, a badge shown only when a condition holds, empty rows that fill the page, a category footer at the bottom of the page and a summary on its own page |

## Two that put each category in two columns

Both use **Slot Data** (**Design > Rows > Slot Data...**) to send the odd rows of each category to the
left column and the even rows to the right. The numbering starts again at 1 in every category, so the
first product of a category is always on the left. The two reports print the same page.

| Report | Shows |
|---|---|
| [`nw-36-slot-by-row-of-group.bpt`](nw-36-slot-by-row-of-group.bpt) | **`RowOfGroup(1)`** in the slot expressions - the row number within the category |
| [`nw-37-slot-by-cumulative-sum.bpt`](nw-37-slot-by-cumulative-sum.bpt) | **`CumulativeSum(1 for group 1)`** - the same numbers, written as a running count |

## Three columns over several pages

[`nw-38-slot-three-columns.bpt`](nw-38-slot-three-columns.bpt) lists all 830 orders by the country they
shipped to, three to a line and read left to right, over ten pages. It uses three slots:
`Mod(RowOfGroup(1), 3) = 1`, `= 2` and `= 0`. The freight in each column is a computed field; when a
country runs out of orders part way along a line, the columns that are left stay empty.

## The print date in a calculation

[`nw-39-employee-service-record.bpt`](nw-39-employee-service-record.bpt) lists the nine employees with
their age, years of service and days employed, all counted up to the day the report is printed:
`Year(Today()) - BirthYear` and `DaysAfter(Date(...), Today())`. Employees whose hire anniversary falls in
the current month are highlighted with `HireMonth = Month(Today())`, and the report footer averages and
counts with `Today()` inside the aggregate. The header and footer show `Today()`, `Now()` and
`PrintDate()` both with a mask and without one. Every page, and every value, uses the same moment - the
time the report started to render - so the numbers change from one day to the next but never within one
report. From code, set `report.Clock` to a fixed `TimeProvider` to print the report as of another date.

## Page numbers in calculations

[`nw-40-page-and-system-functions.bpt`](nw-40-page-and-system-functions.bpt) uses every page and system
function, on its own and inside calculations. It lists the orders of two employees, each starting on a
new page, so it is four rows of pages long and three sheets wide - twelve pages in all.

Page numbers are ordinary numbers: `Page() + 1`, `TotalPages() - Page()`, `String(Page(), "000")`,
`Max(VPage(), HPage())`. The last sheet of the last page shows `This is the last page` in red through
`If(PageNumber() = TotalPages(), ...)`, and a line whose `visibleExpression` is
`Sum(FreightCost for page) > 0 and PageNumber() = TotalPages()` appears on that page only. A colour
expression and a conditional format change with the row of pages, and a detail row prints the page it
landed on. Sheet 3 also shows `ReportName()`, `Row()`, `GetRow()`, `RowCount()`, and `Now()`, `Today()`
and `PrintDate()` with masks and in date arithmetic.

Page numbers do not restart for each employee here, on purpose: with a restart, `PageNumber()` never
reaches `TotalPages()`. Report 35 shows the restarting kind with `GroupTotalPages()`.

## One report in three languages

[`nw-41-multilingual-products.bpt`](nw-41-multilingual-products.bpt) is the products-by-category list
of report 06, written once in English and translated into German and French. The translations live in
the report file itself, in its `localization` block, so there is still only one file to keep.

- **Labels** - the title and the column headings - have a translation per language. A label without one
  keeps its English text.
- **Text inside an expression** goes through `Tr()`: `Tr("product_count", Count(...))` gives
  `11 product(s)`, `11 Produkt(e)` or `11 produit(s)`, and the page footer uses
  `Tr("page_of", Page(), TotalPages())`. `{0}` and `{1}` mark where the values go, so each language
  can put them in its own order.
- **`Language()`** returns the language of the render; the line under the title prints it.
- **The number format follows the language.** The report maps `de` to the culture `de-DE`, so the
  German copy prints the grand total as `3.018`; the English one prints `3,018`.

Choose the language when you render. From code, set `report.Language = "de"`; on the print server,
send `"language": "de"` with the request. Without a language the report prints in English, its
source language. The product and category names come from the database and are not translated.

Translated text is often longer than the original: the German column headings were shortened to fit
the narrow number columns. Check every language by eye when you add one.

## Column headings turned on their side

[`nw-42-units-by-category-and-country.bpt`](nw-42-units-by-category-and-country.bpt) is a crosstab of
the units shipped in each product category to each of the 21 destination countries. Written across,
the country names would need columns several times wider than the numbers under them; turned 90 degrees
they need only the height of one line, so the whole table fits on one landscape page.

The turn is one setting on the column heading template: `"textAngle": 90`. Positive angles turn the
text counter-clockwise, so the names read from bottom to top. `vAlign: bottom` starts every name at the
same line just above the numbers, and `hAlign: center` keeps it in the middle of its column. Only the
text turns: the cell, its border and its background stay upright, so the headings still line up as a
table. The Grand Total heading is turned the same way.

In the Designer the setting is **Text angle** in the Font & Style group of the property panel, and the
canvas shows the text turned as it will print. Any angle from -90 to 90 works; 90 and -90 suit column
headings best.

## An invoice with a Swiss QR-bill

[`nw-43-swiss-qr-bill.bpt`](nw-43-swiss-qr-bill.bpt) prints one invoice per order for the two Swiss
customers - eighteen orders, one page each. The order lines are at the top; the bottom of the page is a
QR-bill payment part, with the receipt on the left and the **Swiss QR code** in the payment part. The
group footer that holds it has `printAtBottom`, so it always sits at the foot of the page however many
lines the order has.

- The barcode's symbology is **`swissQR`**. It is always 46 x 46 mm with the Swiss cross in the middle,
  so the element is 5.6 x 5.6 cm to leave room for the quiet zone.
- Its expression builds the QR-bill data line by line - `"SPC" + Char(10) + "0200" + ...` - from the
  creditor, the amount, the customer's address and the message `Order 10254`. The amount is written as
  the QR-bill expects it, digits and a dot with no thousands separator, whatever the report's culture.
- The amounts are worked out from whole cents, so every database gives the same total to the cent.

**BluePrint draws the code; the content of the bill is yours.** BluePrint checks only that the data
starts with `SPC`, fits the size limit and is valid UTF-8. The order of the lines, the account, the
reference and anything agreed with your bank follow the *Swiss Implementation Guidelines for the
QR-bill* published by SIX. The creditor account in this report is fictional, and the bills are not
payable.

---

## Column lines that follow the row height

[`nw-44-stretch-to-band.bpt`](nw-44-stretch-to-band.bpt) lists every product with its supplier and pack
size in a ruled table. Long names wrap onto two or three lines, and the detail band grows to fit them
(`autoHeight`). The vertical lines between the columns and the cells with a bottom border are set to
**`stretchToBand`**, so they always reach the bottom of the row - the lines join up from one row to the
next however tall each row grows, and the text in every cell stays in the middle of the row.

- In the Designer the setting is the **Stretch to band** check box in the Position & Size group of the
  property panel, for lines, shapes, labels, fields and computed fields.
- A line grows at its lower end only; a horizontal line is never stretched.
- Without it, the lines are as long as the band's design height and leave gaps beside the taller rows.

## A cover page and a closing page

[`nw-45-print-on-first-last-page.bpt`](nw-45-print-on-first-last-page.bpt) is a three-page price list
whose first and last pages differ from the page in between:

| Page | Top | Bottom |
|---|---|---|
| 1 | Report header: title and its own column headings | Page footer: `Continued on page 2` |
| 2 | Page header: `Price List (continued)` and column headings | Page footer: `Continued on page 3` |
| 3 | Page header | Report footer: totals and `Page 3 of 3` - no page footer |

- The page header band has **`printOnFirstPage: false`** and the page footer band has
  **`printOnLastPage: false`**. In the Designer these are the **PrintOnFirstPage** and
  **PrintOnLastPage** check boxes in the band's property panel; ticked (the default) prints the band on
  every page.
- On page 1 the rows start right under the report header's column headings: a page header that
  does not print takes no space. On page 3 the page footer's space is still kept, so the page count
  is the same as with the footer printed.
- Before these settings the same result needed a visibility expression such as
  `Page() = TotalPages()` on every element of the band.

## Running the invoice

`nw-05-invoice.bpt` takes an order number. Press **Retrieve** and you will be asked for it. Any
number from **10248 to 11077** works; try **10250**.

That is what a retrieval argument is for: one template, one order per run, no editing.

Two other reports ask for something when you retrieve them:

| Report | Asks for | Try |
|---|---|---|
| `nw-17-monthly-sales-by-employee.bpt` | a date range | **1997-01-01** to **1997-12-31** |
| `nw-19-customer-statement.bpt` | a country | **France** (eleven customers), or **Germany**, **USA**, **Brazil** |

Report 17 compares dates as `yyyy-MM-dd` text on both sides of the comparison, which is why the last
day of the range is included rather than dropped at midnight.

## Which report shows which feature

| You want to see | Open |
|---|---|
| A simple query and a plain list | 01 |
| Images stored in the database | 02, 13 |
| A label sheet | 03 |
| Nested groups and subtotals | 04 |
| A parameter entered at run time | 05 |
| Colours that follow the data | 06 |
| A percentage of a group total | 07 |
| A crosstab | 08 |
| Ranking and row numbers | 09 |
| Rows sorted into bands | 14 |
| A summary with the detail rows hidden | 15 |
| A running total, and a share of the whole | 16 |
| A child table under each row | 10 |
| Reading a second query by key | 11 |
| Charts | 12, 17, 20 |
| One report for every database | 13 |
| A date range asked for at run time | 17 |
| Missing values that must not read as zero | 18 |
| A page break per group | 19 |
| A running total and a cumulative percentage | 16, 19, 20 |
| A list gathered from another query | 21 |
| A QR code, and a drawn frame | 22 |
| Sections from the first letter of a name | 23 |
| Every chart type BluePrint draws | 12, 17, 25 |
| 2D barcodes | 22, 26 |
| Filtering in the report instead of the query | 27 |
| Two measures in one crosstab cell | 28 |
| Two lists side by side in one band | 29 |
| Lookups from queries that join several tables | 30 |
| A report wider than the paper, printed on several sheets | 31 to 35 |
| Page numbers for every sheet, and totals for the page | 31 to 35 |
| Text, math and conversion functions | 32 |
| Styles that change with a condition (`conditionalFormats`) | 32, 33 |
| Date and time functions | 33 |
| Counting each order once in line-level data (`distinct`) | 34 |
| Sorting in the report by a calculated value (`sortColumns`) | 31, 34, 35 |
| Page numbers that restart for each group | 35 |
| A report in another language's number and date format | 35 |
| The print date and time, shown and used in a calculation | 39, 40 |
| Page numbers used in arithmetic and conditions, such as a line on the last page only | 40 |
| Colours and conditional formats that depend on the page | 40 |
| One report in several languages - translated labels, `Tr()`, `Language()` and a number format per language | 41 |
| Column headings turned 90 degrees, so many narrow columns fit on one page (`textAngle`) | 42 |
| A payment slip with a Swiss QR code, and a group footer held at the bottom of the page | 43 |
| Column lines and cell borders that follow a row's height when text wraps (`stretchToBand`) | 44 |

---

## The database

These reports run on [`NorthwindDB/SQLite/northwind.db`](../NorthwindDB/SQLite/northwind.db) -
the classic Northwind sample, built from **Microsoft's own install script** and distributed under
its MIT licence. See [`../NorthwindDB/`](../NorthwindDB/) for where it comes from and for the same
data as a script for five other databases.

| Table | Rows |
|---|--:|
| Orders | 830 |
| Order Details | 2,155 |
| Customers | 91 |
| Products | 77 |
| Employees | 9 |
| Suppliers | 29 |
| Categories | 8 |
| Shippers | 3 |

**Two things to know about the data**

- **Dates are stored as text**, in `yyyy-MM-dd HH:mm:ss` form, which is how SQLite keeps dates. Every
  time in Northwind is midnight, so reports 04, 05 and 10 select `{bp:DateText(o.OrderDate)}` and get
  `1996-07-04` - text, the same on every machine and every database. Comparing a date needs the same
  full form on both sides, or a comparison against a bare date will miss the last day of the range.
- **Customer names contain accented letters** - `Berglunds snabbköp`, `Antonio Moreno Taquería`,
  `Königlich Essen`. That is deliberate: it shows that text measurement and font handling are
  working, which a report full of plain ASCII would not.

### The same data on a real server

[`NorthwindDB/`](../NorthwindDB/) also holds the same thirteen tables and the same rows as a SQL
script for each database BluePrint supports - SQL Server, PostgreSQL, MySQL, Oracle and Firebird, as
well as SQLite. Load one into a server you already have if you would rather work against that than a
file. Each script was run against a real server of its product before being committed.

## The queries

Every report carries its own SQL, which you can read and change in **Design > Data Source**. They
are written to be readable rather than clever, and they use only ordinary SQL.

### One query, six databases - all thirteen reports

**Every report here runs unchanged on all six databases.** Nothing in the SQL belongs to one
product: the parts that differ from one database to the next are written as **portable functions**,
which BluePrint translates for whichever database the report is connected to - see
[Portable SQL Functions](https://github.com/bluecrafts/BluePrint/wiki/Reference-13-Portable-SQL-Functions)
in the manual.

```sql
SELECT {bp:Concat(e.FirstName, ' ', e.LastName)} AS EmployeeName,
       {bp:Year(e.HireDate)} AS HireYear, ...
FROM Employees e
LEFT JOIN Employees m ON m.EmployeeID = e.ReportsTo
```

Three of them appear again and again in these reports:

| In the query | Why |
|---|---|
| `{bp:Concat(a, ', ', b)}` | Joining text is `\|\|` on some databases, `+` on SQL Server, `CONCAT` on MySQL |
| `{bp:DateText(o.OrderDate)}` | A date printed as `1996-07-04` everywhere, rather than in the format of whatever machine prints it |
| `{bp:Name(Order Details)}` | The one table whose name has a space in it. Double quotes work everywhere except MySQL, back-ticks only on MySQL and SQLite |

Report 09 also uses `{bp:Limit(10)}` for its top ten, which becomes `TOP`, `LIMIT`, `ROWS` or
`FETCH FIRST` as needed.

`Concat` also behaves the same everywhere when a value is missing. Andrew Fuller reports to no one,
so his manager's name is null - and it stays null on Oracle too, where a plain `||` would have
turned it into an empty string and the report would print "Reports to " with nothing after it.

### Why report 14 groups on a number, not on a label

The bands in **Sales Totals by Amount** could have been written as text in the query:

```sql
CASE WHEN ... >= 10000 THEN '10,000 and over'
     WHEN ... >=  5000 THEN '5,000 to 9,999'
     ELSE                   '2,500 to 4,999' END AS AmountBand
```

That runs everywhere, but it does not print the same everywhere. **Firebird types a `CASE` of string
literals as `CHAR` of the longest branch and pads the shorter ones with spaces**, so the same group
heading comes back as `5,000 to 9,999 ` on Firebird and `5,000 to 9,999` on the others.

So the query returns `1`, `2` or `3` and the report turns the number into a heading:

```
Switch(AmountBand = 1, "10,000 and over", AmountBand = 2, "5,000 to 9,999", "2,500 to 4,999")
```

A number has no padding to disagree about. The wording now lives in the report, where you can change
it without touching SQL - which is the general rule: **keep in the query only what has to be in the
query**, and let the report do the rest. Report 08 gets away with `'Q1'`…`'Q4'` because every branch
is the same length.

### A column alias has to clear six sets of reserved words

Report 23 groups on the first letter of the company name, and that column was first called
`Initial`. Five databases were happy with it. **Oracle was not: `INITIAL` is a reserved word there**,
and the query failed with nothing more helpful than *FROM keyword not found where expected*.

It is now `InitialLetter`. When a report has to run on more than one database, an alias that reads a
little longer is cheaper than a word that one of them has already taken.

### Why every money column is cast

```sql
CAST(p.UnitPrice AS REAL) AS UnitPrice
```

**SQLite decides a value's type row by row, not column by column.** A price of exactly `18` comes
back as a whole number while `18.50` comes back as a decimal - from the same column, in the same
query. A report binds to a column of one declared type, so without the cast the type it was designed
against depends on which row happened to come first.

The cast belongs in the **query**, which is where the column list comes from. If you write your own
SQL against SQLite, do the same for anything you will format as money or use in a total. Other
databases declare their types properly and do not need it.

**When cents must match exactly on every database, send whole cents instead.** `REAL` is a 64-bit
number in SQLite, MySQL and Oracle, but only a **32-bit** one in SQL Server, PostgreSQL and Firebird -
about seven digits. Sums look the same, but an average, a 7 per cent tax or a discount that lands on
half a cent can round the other way. Reports 31, 32 and 34 therefore return money as whole numbers
and divide in the report:

```sql
ROUND(od.UnitPrice * 100, 0) AS PriceCents      -- the query
```

```
Long(PriceCents) / 100                          -- the report: an exact decimal on every database
```

---

## Two settings worth finding

### Colours from an expression - report 06

The red cells in **Products by Category** are not a fixed colour. Select the *In stock* column and
look at **Text colour** and **Fill colour** in the property panel: each has an `[fx]` button beside
it, and each holds an expression rather than a colour.

```
Text colour   Iif(Products_UnitsInStock <= Products_ReorderLevel, "#B00000", "#000000")
Fill colour   Iif(Products_UnitsInStock <= Products_ReorderLevel, "#FFE0E0", "Transparent")
```

The expression is worked out for every row, so the colour follows the data.

Most settings in the panel have that `[fx]` button. The expression has to produce a value of the
right kind - a colour here, `true` or `false` for *Visible only when...* - and if it cannot, the
setting keeps its fixed value and the problem is listed in Verify.

### The chart's category limit - report 12

A chart limits how many categories it draws, and a pie chart's limit is lower than the others.
Northwind has eight product categories, one more than a pie shows by default, so the eighth would
be merged into a single leftover slice.

Report 12 raises the limit so all eight appear. The setting is in the chart's data reduction
options.

> If a chart of yours reports *"showing N of M categories"*, this is why. Raise the limit, or accept
> the merge and name the leftover slice something meaningful.

---

## Using these from code

```csharp
using System.IO;
using BluePrint.DataSources;
using BluePrint.Render;

BpStandardDrivers.Register(sqlite: Microsoft.Data.Sqlite.SqliteFactory.Instance);

var report = new BluePrintDocument();
report.LoadBpt(File.ReadAllText(@"NorthwindBpt\nw-05-invoice.bpt"));

var profile = new ConnectionProfile
{
    ProviderType = DatabaseProviderType.SQLite,
    DataSource   = @"NorthwindDB\SQLite\northwind.db",
};

// runs the report's query and every lookup query, with the argument it asks for,
// and keeps the rows in the report
await report.RetrieveAsync(profile, new Dictionary<string, object?> { ["OrderId"] = 10250 });

report.ExportToPdf(@"out\invoice-10250.pdf");
```

Already holding an open connection (and perhaps a transaction)? Pass it in place of the profile:
`await report.RetrieveAsync(connection, args, new DbQueryOptions { Transaction = tx })`.

Your application references `Microsoft.Data.Sqlite` and `SQLitePCLRaw.bundle_e_sqlite3` as NuGet
packages - the `DataProvider` folder is only for Studio. See **Connecting to a Database** in the
BluePrint manual.
