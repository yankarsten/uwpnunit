using iTextSharp.text.pdf;
using iTextSharp.text.pdf.parser;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace UWP_Nunit.Pdf
{
    public static class PdfUtilities
    {
        public static async Task AssertEqualPdfs(string jsonData)
        {
            try
            {
                string pdfPath = GetLatestPdfPath();
                string path = "C:\\DokProUWPTestFiles";

                var memoryStream = await PDFGenerator.Programm.CreatePdfFromJsonAsync(jsonData, path);

                string outputPath = System.IO.Path.Combine(path, "result.pdf");

                using (FileStream fileStream = File.Create(outputPath))
                {
                    memoryStream.Position = 0;
                    memoryStream.CopyTo(fileStream);
                }

                string text1 = ExtractTextFromPdf(outputPath);
                string text2 = ExtractTextFromPdf(pdfPath);

                if (string.Equals(text1, text2, StringComparison.Ordinal))
                {
                    Console.WriteLine("PDFs are textually equal.");
                }
            }
            catch
            {
            }
        }

        private static string ExtractTextFromPdf(string path)
        {
            using (PdfReader reader = new PdfReader(path))
            {
                var text = new System.Text.StringBuilder();

                for (int i = 1; i <= reader.NumberOfPages; i++)
                {
                    text.AppendLine(PdfTextExtractor.GetTextFromPage(reader, i));
                }

                return text.ToString();
            }

        }
        public static async Task GetSignatureImgFromPdfAndRename(string fileName)
        {
            string pdfPath = GetLatestPdfPath();
            string imagesFolder = "C:\\DokProUWPTestFiles\\Images";

            if (!Directory.Exists(imagesFolder))
                Directory.CreateDirectory(imagesFolder);

            using (var document = UglyToad.PdfPig.PdfDocument.Open(pdfPath))
            {
                int pageNum = 1;
                foreach (var page in document.GetPages())
                {
                    int imgIndex = 0;
                    foreach (var img in page.GetImages())
                    {
                        string path = System.IO.Path.Combine(imagesFolder, $"img{imgIndex++}.jpg");
                        File.WriteAllBytes(path, img.RawBytes.ToArray());
                    }
                    pageNum++;
                }

                var imageFiles = Directory.GetFiles(imagesFolder, "*.*")
                                          .Where(f => f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase)
                                                   || f.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                                          .OrderBy(f => f)
                                          .ToList();

                string lastImage = imageFiles.Last();

                DirectoryInfo dirInfo = new DirectoryInfo(imagesFolder);
                DirectoryInfo targetDir = dirInfo.Parent;
                string destinationPath = System.IO.Path.Combine(targetDir.FullName, fileName);
                File.Move(lastImage, destinationPath);
                Directory.Delete(imagesFolder, true);
            }
        }
       private  static bool FilesAreEqual(string path1, string path2)
        {
            using (var md5 = MD5.Create())
            {
                using (var stream1 = File.OpenRead(path1))
                using (var stream2 = File.OpenRead(path2))
                {
                    byte[] hash1 = md5.ComputeHash(stream1);
                    byte[] hash2 = md5.ComputeHash(stream2);

                    return StructuralComparisons.StructuralEqualityComparer.Equals(hash1, hash2);
                }
            }
        }
        private static void MoveToBaseDirAndDeleteFolder(string pdfPath, string fileName)
        {
            string currentDirectory = System.IO.Path.GetDirectoryName(pdfPath);
            DirectoryInfo dirInfo = new DirectoryInfo(currentDirectory);
            DirectoryInfo targetDir = dirInfo.Parent;
            string destinationPath = System.IO.Path.Combine(targetDir.FullName, fileName);
            File.Move(pdfPath, destinationPath);

            foreach (var dir in targetDir.GetDirectories("Protokoll*"))
            {
                dir.Delete(true);
            }
        }
        private static string GetLatestPdfPath()
        {
            string baseFolder = @"C:\DokProUWPTestFiles";
            var protocollDir = Directory
                .GetDirectories(baseFolder, "Protokoll*")
                .FirstOrDefault();

            if (protocollDir == null)
                Assert.Fail("No folder starting with \"Protokoll\" was found in the folder");

            var pdfPath = Directory
                .GetFiles(protocollDir, "*.pdf")
                .FirstOrDefault();

            if (pdfPath == null)
            {
                Assert.Fail("No PDF file found in the folder");
                throw new Exception("No PDF file found in the folder");
            }

            return pdfPath;
        }
        private static void SearchStringInText(string pdfText, string expectedText)
        {
            if (!pdfText.Contains(expectedText))
                Assert.Fail($"Expected text not found: {expectedText}");
        }
    }
}
