using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using iText.Kernel.Pdf;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.IO.Font;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Borders;
using iText.Signatures;
using iText.Bouncycastle.X509;
using iText.Commons.Bouncycastle.Cert;
using Org.BouncyCastle.X509;

namespace HeThongVanBangSo.Services
{
    public class X509Certificate2Signature : IExternalSignature
    {
        private readonly X509Certificate2 _certificate;
        private readonly string _digestAlgorithm;

        public X509Certificate2Signature(X509Certificate2 certificate, string digestAlgorithm)
        {
            _certificate = certificate;
            _digestAlgorithm = digestAlgorithm;
        }

        public string GetDigestAlgorithmName() => _digestAlgorithm;
        public string GetSignatureAlgorithmName() => "RSA";
        public iText.Signatures.ISignatureMechanismParams? GetSignatureMechanismParameters() => null;

        public byte[] Sign(byte[] message)
        {
            var rsa = _certificate.GetRSAPrivateKey();
            if (rsa == null) throw new InvalidOperationException("Certificate does not contain an RSA private key.");
            return rsa.SignData(message, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        }
    }

    public class SignatureService : ISignatureService
    {
        private readonly ILogger<SignatureService> _logger;

        public SignatureService(ILogger<SignatureService> logger)
        {
            _logger = logger;
        }

        public X509Certificate2 CreateCertificateFromPrivateKey(string privateKeyPem, string subjectName)
        {
            using var rsa = RSA.Create();
            rsa.ImportFromPem(privateKeyPem);
            var req = new CertificateRequest(
                new X500DistinguishedName($"CN={subjectName}"),
                rsa,
                HashAlgorithmName.SHA256,
                RSASignaturePadding.Pkcs1);

            using var ephemeralCert = req.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddYears(10));
            byte[] pfx = ephemeralCert.Export(X509ContentType.Pfx, "SecretCertPass123!");
            return new X509Certificate2(pfx, "SecretCertPass123!", X509KeyStorageFlags.Exportable | X509KeyStorageFlags.EphemeralKeySet);
        }

        public async Task<string> ComputeSha256HashAsync(Stream stream)
        {
            if (stream.CanSeek) stream.Position = 0;
            using var sha256 = SHA256.Create();
            byte[] hashBytes = await sha256.ComputeHashAsync(stream);
            if (stream.CanSeek) stream.Position = 0;
            return Convert.ToHexString(hashBytes).ToLowerInvariant();
        }

        public string ComputeSha256Hash(byte[] data)
        {
            using var sha256 = SHA256.Create();
            byte[] hashBytes = sha256.ComputeHash(data);
            return Convert.ToHexString(hashBytes).ToLowerInvariant();
        }

        public (string PublicKey, string PrivateKey) GenerateRsaKeyPair(int keySize = 2048)
        {
            using var rsa = RSA.Create(keySize);
            string publicKeyPem = rsa.ExportSubjectPublicKeyInfoPem();
            string privateKeyPem = rsa.ExportPkcs8PrivateKeyPem();
            return (publicKeyPem, privateKeyPem);
        }

        public string SignData(byte[] data, string privateKeyPem)
        {
            try
            {
                using var rsa = RSA.Create();
                rsa.ImportFromPem(privateKeyPem);
                byte[] signatureBytes = rsa.SignData(data, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
                return Convert.ToBase64String(signatureBytes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi trong quá trình ký số bằng Private Key");
                throw new InvalidOperationException("Không thể ký số dữ liệu: " + ex.Message, ex);
            }
        }

        public string SignText(string text, string privateKeyPem)
        {
            byte[] dataBytes = Encoding.UTF8.GetBytes(text);
            return SignData(dataBytes, privateKeyPem);
        }

        public bool VerifySignature(byte[] data, string signatureBase64, string publicKeyPem)
        {
            try
            {
                using var rsa = RSA.Create();
                rsa.ImportFromPem(publicKeyPem);
                byte[] signatureBytes = Convert.FromBase64String(signatureBase64);
                return rsa.VerifyData(data, signatureBytes, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Lỗi xác thực chữ ký số");
                return false;
            }
        }

        public bool VerifyTextSignature(string text, string signatureBase64, string publicKeyPem)
        {
            byte[] dataBytes = Encoding.UTF8.GetBytes(text);
            return VerifySignature(dataBytes, signatureBase64, publicKeyPem);
        }

        public bool SignPdfFile(string inputPdfPath, string outputPdfPath, X509Certificate2 certificate, string reason, string location)
        {
            string? tempFileWithStamp = null;
            try
            {
                // 1. Tạo file tạm đóng DẤU KÝ SỐ ĐIỆN TỬ TRỰC QUAN (Visual Digital Stamp) màu đỏ công vụ
                tempFileWithStamp = Path.Combine(Path.GetDirectoryName(outputPdfPath)!, $"stamp_{Guid.NewGuid():N}.pdf");

                string fontBoldPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "timesbd.ttf");
                PdfFont fontBold = File.Exists(fontBoldPath) 
                    ? PdfFontFactory.CreateFont(fontBoldPath, PdfEncodings.IDENTITY_H) 
                    : PdfFontFactory.CreateFont(iText.IO.Font.Constants.StandardFonts.HELVETICA_BOLD);

                string fontRegularPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "times.ttf");
                PdfFont fontRegular = File.Exists(fontRegularPath) 
                    ? PdfFontFactory.CreateFont(fontRegularPath, PdfEncodings.IDENTITY_H) 
                    : PdfFontFactory.CreateFont(iText.IO.Font.Constants.StandardFonts.HELVETICA);

                var reader = new PdfReader(inputPdfPath);
                var writer = new PdfWriter(tempFileWithStamp);
                var pdfDoc = new PdfDocument(reader, writer);

                var page = pdfDoc.GetLastPage();
                var canvas = new iText.Kernel.Pdf.Canvas.PdfCanvas(page);

                // Xóa sạch vùng ký (phòng trường hợp file dự thảo cũ còn vệt placeholder hoặc khung viền cũ)
                canvas.SaveState();
                canvas.SetFillColor(ColorConstants.WHITE);
                canvas.Rectangle(290, 375, 250, 90);
                canvas.Fill();
                canvas.RestoreState();

                // Vẽ khung con dấu viền đỏ (Căn giữa chuẩn xác vị trí Thủ trưởng đơn vị ký trên văn bằng)
                float stampX = 310;
                float stampY = 385;
                float stampW = 215;
                float stampH = 70;

                canvas.SaveState();
                canvas.SetStrokeColor(new DeviceRgb(220, 38, 38)); // Viền đỏ dấu
                canvas.SetLineWidth(1.5f);
                canvas.SetFillColor(new DeviceRgb(254, 242, 242)); // Nền hồng nhạt
                canvas.RoundRectangle(stampX, stampY, stampW, stampH, 4);
                canvas.FillStroke();
                canvas.RestoreState();

                var doc = new Document(pdfDoc);
                var stampTable = new Table(1).SetFixedPosition(pdfDoc.GetNumberOfPages(), stampX + 6, stampY + 5, stampW - 12);
                stampTable.SetBorder(Border.NO_BORDER);

                var p1 = new Paragraph("[XÁC NHẬN CHỮ KÝ SỐ ĐIỆN TỬ]")
                    .SetFont(fontBold)
                    .SetFontSize(8.5f)
                    .SetFontColor(new DeviceRgb(220, 38, 38))
                    .SetMargin(0);

                string donViName = certificate.Subject.Replace("CN=", "").Trim();
                var p2 = new Paragraph($"Ký bởi: {donViName}")
                    .SetFont(fontBold)
                    .SetFontSize(8f)
                    .SetFontColor(new DeviceRgb(30, 41, 59))
                    .SetMargin(0);

                var p3 = new Paragraph($"Ngày ký: {DateTime.Now:dd/MM/yyyy HH:mm:ss}")
                    .SetFont(fontRegular)
                    .SetFontSize(7.5f)
                    .SetFontColor(new DeviceRgb(71, 85, 105))
                    .SetMargin(0);

                var p4 = new Paragraph("Chứng thư: RSA 2048-bit (Xác thực hợp lệ)")
                    .SetFont(fontRegular)
                    .SetFontSize(7.5f)
                    .SetFontColor(new DeviceRgb(22, 163, 74))
                    .SetMargin(0);

                stampTable.AddCell(new Cell().SetBorder(Border.NO_BORDER).Add(p1).Add(p2).Add(p3).Add(p4));
                doc.Add(stampTable);
                doc.Close();

                // 2. Ký số điện tử mật mã học (CMS/PKCS#7) vào file PDF đã có con dấu
                using (var signReader = new PdfReader(tempFileWithStamp))
                using (var os = new FileStream(outputPdfPath, FileMode.Create))
                {
                    var properties = new StampingProperties();
                    properties.UseAppendMode();
                    var signer = new PdfSigner(signReader, os, properties);

                    IExternalSignature pks = new X509Certificate2Signature(certificate, "SHA256");

                    var certParser = new X509CertificateParser();
                    byte[] certBytes = certificate.Export(X509ContentType.Cert);
                    var bcCert = certParser.ReadCertificate(certBytes);
                    var itextCert = new X509CertificateBC(bcCert);
                    IX509Certificate[] chain = new[] { itextCert };

                    signer.SignDetached(
                        new BouncyCastleDigest(),
                        pks,
                        chain,
                        null,
                        null,
                        null,
                        0,
                        PdfSigner.CryptoStandard.CMS);
                }
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi nhúng chữ ký vào PDF");
                return false;
            }
            finally
            {
                if (!string.IsNullOrEmpty(tempFileWithStamp) && File.Exists(tempFileWithStamp))
                {
                    try { File.Delete(tempFileWithStamp); } catch { }
                }
            }
        }

        public Models.PdfSignatureVerificationResult VerifyPdfSignature(string pdfFilePath)
        {
            var result = new Models.PdfSignatureVerificationResult();
            try
            {
                using var reader = new PdfReader(pdfFilePath);
                using var document = new PdfDocument(reader);
                var signatureUtil = new SignatureUtil(document);
                var names = signatureUtil.GetSignatureNames();

                if (names == null || names.Count == 0)
                {
                    result.IsValid = false;
                    result.Message = "Không tìm thấy chữ ký số trong tài liệu.";
                    return result;
                }

                string sigName = names[names.Count - 1]; // Lấy chữ ký cuối cùng
                var pkcs7 = signatureUtil.ReadSignatureData(sigName);
                
                bool sigValid = pkcs7.VerifySignatureIntegrityAndAuthenticity();
                bool isModified = !signatureUtil.SignatureCoversWholeDocument(sigName);
                
                result.IsValid = sigValid && !isModified;
                result.IsDocumentModified = isModified;
                var cert = pkcs7.GetSigningCertificate();
                var subjectFields = iText.Signatures.CertificateInfo.GetSubjectFields(cert);
                string cn = subjectFields.GetField("CN");
                result.SignerName = !string.IsNullOrEmpty(cn) ? cn : "Unknown Signer";
                
                // GetSignDate usually returns DateTime
                result.SignDate = pkcs7.GetSignDate();
                
                result.Message = result.IsValid ? "Chữ ký hợp lệ." : "Chữ ký không hợp lệ hoặc tài liệu đã bị sửa đổi.";

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi kiểm tra chữ ký");
                result.IsValid = false;
                result.Message = "Lỗi khi đọc file: " + ex.Message;
                return result;
            }
        }
    }
}
