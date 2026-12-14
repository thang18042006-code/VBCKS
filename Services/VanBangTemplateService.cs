using System;
using System.IO;
using System.IO.Compression;
using System.Text;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Borders;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.IO.Font;

namespace HeThongVanBangSo.Services
{
    public interface IVanBangTemplateService
    {
        void EnsureTemplatesExist(string webRootPath);
        byte[] GenerateDocxTemplateBytes();
        byte[] GeneratePdfTemplateBytes();
        byte[] GenerateVanBangDraftPdfBytes(
            string tenDonVi,
            string soHieu,
            string hoTen,
            DateTime ngaySinh,
            string tenVanBang,
            string xepLoai,
            int namTotNghiep,
            DateTime ngayCap);
    }

    public class VanBangTemplateService : IVanBangTemplateService
    {

        public void EnsureTemplatesExist(string webRootPath)
        {
            string wordDir = System.IO.Path.Combine(webRootPath, "Uploads", "Templates", "Word");
            string pdfDir = System.IO.Path.Combine(webRootPath, "Uploads", "Templates", "Pdf");

            if (!Directory.Exists(wordDir)) Directory.CreateDirectory(wordDir);
            if (!Directory.Exists(pdfDir)) Directory.CreateDirectory(pdfDir);

            string docxPath = System.IO.Path.Combine(wordDir, "Mau_Van_Bang_Chuan.docx");
            string pdfPath = System.IO.Path.Combine(pdfDir, "Mau_Van_Bang_Chuan.pdf");

            // Tạo file DOCX chuẩn
            byte[] docxBytes = GenerateDocxTemplateBytes();
            File.WriteAllBytes(docxPath, docxBytes);

            // Tạo file PDF chuẩn
            byte[] pdfBytes = GeneratePdfTemplateBytes();
            File.WriteAllBytes(pdfPath, pdfBytes);
        }

        public byte[] GenerateDocxTemplateBytes()
        {
            using var memoryStream = new MemoryStream();
            using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
            {
                // [Content_Types].xml
                var contentTypesEntry = archive.CreateEntry("[Content_Types].xml");
                using (var writer = new StreamWriter(contentTypesEntry.Open(), Encoding.UTF8))
                {
                    writer.Write(@"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
<Types xmlns=""http://schemas.openxmlformats.org/package/2006/content-types"">
    <Default Extension=""rels"" ContentType=""application/vnd.openxmlformats-package.relationships+xml""/>
    <Default Extension=""xml"" ContentType=""application/xml""/>
    <Override PartName=""/word/document.xml"" ContentType=""application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml""/>
</Types>");
                }

                // _rels/.rels
                var relsEntry = archive.CreateEntry("_rels/.rels");
                using (var writer = new StreamWriter(relsEntry.Open(), Encoding.UTF8))
                {
                    writer.Write(@"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
<Relationships xmlns=""http://schemas.openxmlformats.org/package/2006/relationships"">
    <Relationship Id=""rId1"" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument"" Target=""word/document.xml""/>
</Relationships>");
                }

                // word/document.xml
                var docEntry = archive.CreateEntry("word/document.xml");
                using (var writer = new StreamWriter(docEntry.Open(), Encoding.UTF8))
                {
                    writer.Write(@"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
<w:document xmlns:w=""http://schemas.openxmlformats.org/wordprocessingml/2006/main"">
    <w:body>
        <!-- QUỐC HIỆU TIÊU NGỮ -->
        <w:p>
            <w:pPr><w:jc w:val=""center""/></w:pPr>
            <w:r><w:rPr><w:rFonts w:ascii=""Times New Roman"" w:hAnsi=""Times New Roman""/><w:b/><w:sz w:val=""26""/></w:rPr><w:t>CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM</w:t></w:r>
        </w:p>
        <w:p>
            <w:pPr><w:jc w:val=""center""/><w:spacing w:after=""240""/></w:pPr>
            <w:r><w:rPr><w:rFonts w:ascii=""Times New Roman"" w:hAnsi=""Times New Roman""/><w:b/><w:sz w:val=""26""/><w:u w:val=""single""/></w:rPr><w:t>Độc lập - Tự do - Hạnh phúc</w:t></w:r>
        </w:p>
        
        <!-- TIÊU ĐỀ BẢN TRÌNH KÝ -->
        <w:p>
            <w:pPr><w:jc w:val=""center""/><w:spacing w:before=""240"" w:after=""360""/></w:pPr>
            <w:r><w:rPr><w:rFonts w:ascii=""Times New Roman"" w:hAnsi=""Times New Roman""/><w:b/><w:color w:val=""1D4ED8""/><w:sz w:val=""34""/></w:rPr><w:t>MẪU VĂN BẰNG / CHỨNG CHỈ (BẢN TRÌNH KÝ)</w:t></w:r>
        </w:p>

        <!-- NỘI DUNG VĂN BẰNG -->
        <w:p>
            <w:pPr><w:spacing w:after=""120""/></w:pPr>
            <w:r><w:rPr><w:rFonts w:ascii=""Times New Roman"" w:hAnsi=""Times New Roman""/><w:b/><w:sz w:val=""26""/></w:rPr><w:t>Đơn vị quản lý / cấp phát: </w:t></w:r>
            <w:r><w:rPr><w:rFonts w:ascii=""Times New Roman"" w:hAnsi=""Times New Roman""/><w:sz w:val=""26""/></w:rPr><w:t>[TÊN ĐƠN VỊ CẤP PHÁT]</w:t></w:r>
        </w:p>
        <w:p>
            <w:pPr><w:spacing w:after=""200""/></w:pPr>
            <w:r><w:rPr><w:rFonts w:ascii=""Times New Roman"" w:hAnsi=""Times New Roman""/><w:b/><w:sz w:val=""26""/></w:rPr><w:t>Số hiệu văn bằng: </w:t></w:r>
            <w:r><w:rPr><w:rFonts w:ascii=""Times New Roman"" w:hAnsi=""Times New Roman""/><w:color w:val=""DC2626""/><w:b/><w:sz w:val=""26""/></w:rPr><w:t>[SỐ HIỆU/SỐ VÀO SỔ]</w:t></w:r>
        </w:p>

        <w:p>
            <w:pPr><w:spacing w:after=""120""/></w:pPr>
            <w:r><w:rPr><w:rFonts w:ascii=""Times New Roman"" w:hAnsi=""Times New Roman""/><w:b/><w:sz w:val=""26""/></w:rPr><w:t>Chứng nhận Ông/Bà: </w:t></w:r>
            <w:r><w:rPr><w:rFonts w:ascii=""Times New Roman"" w:hAnsi=""Times New Roman""/><w:b/><w:sz w:val=""28""/></w:rPr><w:t>[HỌ VÀ TÊN NGƯỜI NHẬN]</w:t></w:r>
        </w:p>
        <w:p>
            <w:pPr><w:spacing w:after=""120""/></w:pPr>
            <w:r><w:rPr><w:rFonts w:ascii=""Times New Roman"" w:hAnsi=""Times New Roman""/><w:b/><w:sz w:val=""26""/></w:rPr><w:t>Ngày sinh: </w:t></w:r>
            <w:r><w:rPr><w:rFonts w:ascii=""Times New Roman"" w:hAnsi=""Times New Roman""/><w:sz w:val=""26""/></w:rPr><w:t>[NGÀY/THÁNG/NĂM SINH]</w:t></w:r>
        </w:p>

        <w:p>
            <w:pPr><w:spacing w:after=""120""/></w:pPr>
            <w:r><w:rPr><w:rFonts w:ascii=""Times New Roman"" w:hAnsi=""Times New Roman""/><w:b/><w:sz w:val=""26""/></w:rPr><w:t>Đã hoàn thành chương trình / khóa học: </w:t></w:r>
            <w:r><w:rPr><w:rFonts w:ascii=""Times New Roman"" w:hAnsi=""Times New Roman""/><w:b/><w:color w:val=""2563EB""/><w:sz w:val=""26""/></w:rPr><w:t>[TÊN CHỨNG CHỈ / KHÓA HỌC]</w:t></w:r>
        </w:p>
        <w:p>
            <w:pPr><w:spacing w:after=""120""/></w:pPr>
            <w:r><w:rPr><w:rFonts w:ascii=""Times New Roman"" w:hAnsi=""Times New Roman""/><w:b/><w:sz w:val=""26""/></w:rPr><w:t>Xếp loại / Hạng tốt nghiệp: </w:t></w:r>
            <w:r><w:rPr><w:rFonts w:ascii=""Times New Roman"" w:hAnsi=""Times New Roman""/><w:sz w:val=""26""/></w:rPr><w:t>[XẾP LOẠI]</w:t></w:r>
        </w:p>
        <w:p>
            <w:pPr><w:spacing w:after=""360""/></w:pPr>
            <w:r><w:rPr><w:rFonts w:ascii=""Times New Roman"" w:hAnsi=""Times New Roman""/><w:b/><w:sz w:val=""26""/></w:rPr><w:t>Năm tốt nghiệp/cấp: </w:t></w:r>
            <w:r><w:rPr><w:rFonts w:ascii=""Times New Roman"" w:hAnsi=""Times New Roman""/><w:sz w:val=""26""/></w:rPr><w:t>[NĂM]</w:t></w:r>
        </w:p>

        <!-- BẢNG 2 CỘT CHỮ KÝ -->
        <w:tbl>
            <w:tblPr>
                <w:tblW w:w=""0"" w:type=""auto""/>
                <w:tblBorders>
                    <w:top w:val=""none""/><w:left w:val=""none""/><w:bottom w:val=""none""/><w:right w:val=""none""/>
                    <w:insideH w:val=""none""/><w:insideV w:val=""none""/>
                </w:tblBorders>
            </w:tblPr>
            <w:tr>
                <w:tc>
                    <w:tcPr><w:tcW w:w=""4500"" w:type=""dxa""/></w:tcPr>
                    <w:p>
                        <w:pPr><w:jc w:val=""center""/></w:pPr>
                        <w:r><w:rPr><w:rFonts w:ascii=""Times New Roman"" w:hAnsi=""Times New Roman""/><w:b/><w:sz w:val=""26""/></w:rPr><w:t>NGƯỜI KIỂM TRA / ĐỀ XUẤT</w:t></w:r>
                    </w:p>
                    <w:p>
                        <w:pPr><w:jc w:val=""center""/><w:spacing w:after=""480""/></w:pPr>
                        <w:r><w:rPr><w:rFonts w:ascii=""Times New Roman"" w:hAnsi=""Times New Roman""/><w:i/><w:sz w:val=""22""/></w:rPr><w:t>(Xác nhận thông tin hợp lệ)</w:t></w:r>
                    </w:p>
                </w:tc>
                <w:tc>
                    <w:tcPr><w:tcW w:w=""5000"" w:type=""dxa""/></w:tcPr>
                    <w:p>
                        <w:pPr><w:jc w:val=""center""/></w:pPr>
                        <w:r><w:rPr><w:rFonts w:ascii=""Times New Roman"" w:hAnsi=""Times New Roman""/><w:i/><w:sz w:val=""24""/></w:rPr><w:t>[Tỉnh/TP], ngày [DD] tháng [MM] năm [YYYY]</w:t></w:r>
                    </w:p>
                    <w:p>
                        <w:pPr><w:jc w:val=""center""/></w:pPr>
                        <w:r><w:rPr><w:rFonts w:ascii=""Times New Roman"" w:hAnsi=""Times New Roman""/><w:b/><w:sz w:val=""26""/></w:rPr><w:t>THỦ TRƯỞNG ĐƠN VỊ</w:t></w:r>
                    </w:p>
                    <w:p>
                        <w:pPr><w:jc w:val=""center""/><w:spacing w:after=""240""/></w:pPr>
                        <w:r><w:rPr><w:rFonts w:ascii=""Times New Roman"" w:hAnsi=""Times New Roman""/><w:i/><w:sz w:val=""22""/></w:rPr><w:t>(Dành cho Lãnh đạo Ký số / Ký và Đóng dấu)</w:t></w:r>
                    </w:p>

                </w:tc>
            </w:tr>
        </w:tbl>
        <w:sectPr><w:pgSz w:w=""11906"" w:h=""16838""/></w:sectPr>
    </w:body>
</w:document>");
                }
            }
            return memoryStream.ToArray();
        }

        public byte[] GeneratePdfTemplateBytes()
        {
            return GenerateVanBangDraftPdfBytes(
                tenDonVi: "[TÊN ĐƠN VỊ CẤP PHÁT]",
                soHieu: "[SỐ HIỆU/SỐ VÀO SỔ]",
                hoTen: "[HỌ VÀ TÊN NGƯỜI NHẬN]",
                ngaySinh: new DateTime(2000, 1, 1),
                tenVanBang: "[TÊN CHỨNG CHỈ / KHÓA HỌC]",
                xepLoai: "[XẾP LOẠI]",
                namTotNghiep: 2026,
                ngayCap: DateTime.Now
            );
        }

        public byte[] GenerateVanBangDraftPdfBytes(
            string tenDonVi,
            string soHieu,
            string hoTen,
            DateTime ngaySinh,
            string tenVanBang,
            string xepLoai,
            int namTotNghiep,
            DateTime ngayCap)
        {
            string fontPath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "times.ttf");
            string fontBoldPath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "timesbd.ttf");
            string fontItalicPath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "timesi.ttf");

            PdfFont timesFont;
            PdfFont timesBold;
            PdfFont timesItalic;

            if (File.Exists(fontPath))
            {
                timesFont = PdfFontFactory.CreateFont(fontPath, PdfEncodings.IDENTITY_H);
                timesBold = File.Exists(fontBoldPath) ? PdfFontFactory.CreateFont(fontBoldPath, PdfEncodings.IDENTITY_H) : timesFont;
                timesItalic = File.Exists(fontItalicPath) ? PdfFontFactory.CreateFont(fontItalicPath, PdfEncodings.IDENTITY_H) : timesFont;
            }
            else
            {
                timesFont = PdfFontFactory.CreateFont(iText.IO.Font.Constants.StandardFonts.HELVETICA);
                timesBold = PdfFontFactory.CreateFont(iText.IO.Font.Constants.StandardFonts.HELVETICA_BOLD);
                timesItalic = PdfFontFactory.CreateFont(iText.IO.Font.Constants.StandardFonts.HELVETICA_OBLIQUE);
            }

            using var ms = new MemoryStream();
            var writer = new PdfWriter(ms);
            var pdfDoc = new PdfDocument(writer);
            var doc = new Document(pdfDoc, PageSize.A4);
            doc.SetMargins(36, 40, 36, 40);

            // BẢNG KHUNG HOA VĂN BAO QUANH VĂN BẰNG
            var containerTable = new Table(1).UseAllAvailableWidth();
            containerTable.SetBorder(new SolidBorder(new DeviceRgb(29, 78, 216), 2));
            containerTable.SetPadding(20);

            var cell = new Cell().SetBorder(Border.NO_BORDER).SetPadding(15);

            // QUỐC HIỆU TIÊU NGỮ
            var pQuocHieu = new Paragraph("CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM")
                .SetFont(timesBold)
                .SetFontSize(13)
                .SetTextAlignment(TextAlignment.CENTER)
                .SetMarginBottom(2);
            cell.Add(pQuocHieu);

            var pTieuNgu = new Paragraph("Độc lập - Tự do - Hạnh phúc")
                .SetFont(timesBold)
                .SetFontSize(13)
                .SetTextAlignment(TextAlignment.CENTER)
                .SetUnderline(1, -2)
                .SetMarginBottom(25);
            cell.Add(pTieuNgu);

            // TIÊU ĐỀ VĂN BẰNG
            var pTitle = new Paragraph("MẪU VĂN BẰNG / CHỨNG CHỈ (BẢN TRÌNH KÝ)")
                .SetFont(timesBold)
                .SetFontSize(16)
                .SetFontColor(new DeviceRgb(29, 78, 216))
                .SetTextAlignment(TextAlignment.CENTER)
                .SetMarginBottom(20);
            cell.Add(pTitle);

            // THÔNG TIN VĂN BẰNG
            void AddRow(string label, string val, bool isBoldVal = false, DeviceRgb? colorVal = null)
            {
                var p = new Paragraph().SetMarginBottom(6);
                p.Add(new Text(label).SetFont(timesBold).SetFontSize(12));
                var tVal = new Text(val).SetFont(isBoldVal ? timesBold : timesFont).SetFontSize(12);
                if (colorVal != null) tVal.SetFontColor(colorVal);
                p.Add(tVal);
                cell.Add(p);
            }

            AddRow("Đơn vị quản lý / cấp phát: ", tenDonVi);
            AddRow("Số hiệu văn bằng: ", soHieu, true, new DeviceRgb(220, 38, 38));
            AddRow("Chứng nhận Ông/Bà: ", hoTen, true);
            AddRow("Ngày sinh: ", ngaySinh.ToString("dd/MM/yyyy"));
            AddRow("Đã hoàn thành chương trình / khóa học: ", tenVanBang, true, new DeviceRgb(37, 99, 235));
            AddRow("Xếp loại / Hạng tốt nghiệp: ", xepLoai);
            AddRow("Năm tốt nghiệp/cấp: ", namTotNghiep.ToString());

            // KHOẢNG TRỐNG
            cell.Add(new Paragraph("").SetMarginBottom(15));

            // BẢNG CHỮ KÝ 2 CỘT
            var sigTable = new Table(UnitValue.CreatePercentArray(new float[] { 50, 50 })).UseAllAvailableWidth();
            sigTable.SetBorder(Border.NO_BORDER);

            // Cột Trái: Người kiểm tra
            var leftCell = new Cell().SetBorder(Border.NO_BORDER).SetTextAlignment(TextAlignment.CENTER);
            leftCell.Add(new Paragraph("NGƯỜI KIỂM TRA / ĐỀ XUẤT")
                .SetFont(timesBold)
                .SetFontSize(11));
            leftCell.Add(new Paragraph("(Xác nhận thông tin hợp lệ)")
                .SetFont(timesItalic)
                .SetFontSize(10)
                .SetMarginBottom(50));
            leftCell.Add(new Paragraph("[ Đã ký xác nhận ]")
                .SetFont(timesItalic)
                .SetFontSize(10)
                .SetFontColor(ColorConstants.GRAY));
            sigTable.AddCell(leftCell);

            // Cột Phải: Thủ trưởng đơn vị
            var rightCell = new Cell().SetBorder(Border.NO_BORDER).SetTextAlignment(TextAlignment.CENTER);
            rightCell.Add(new Paragraph($"Hà Nội, ngày {ngayCap:dd} tháng {ngayCap:MM} năm {ngayCap:yyyy}")
                .SetFont(timesItalic)
                .SetFontSize(11));
            rightCell.Add(new Paragraph("THỦ TRƯỞNG ĐƠN VỊ")
                .SetFont(timesBold)
                .SetFontSize(11));
            rightCell.Add(new Paragraph("(Dành cho Lãnh đạo Ký số / Ký và Đóng dấu)")
                .SetFont(timesItalic)
                .SetFontSize(10)
                .SetMarginBottom(70)); // Chừa khoảng trống sạch sẽ để nhúng con dấu chữ ký số điện tử chính thức

            sigTable.AddCell(rightCell);

            cell.Add(sigTable);
            containerTable.AddCell(cell);
            doc.Add(containerTable);

            doc.Close();
            return ms.ToArray();
        }
    }
}
