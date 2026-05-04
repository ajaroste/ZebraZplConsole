using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.Runtime.InteropServices;
using System.Text;
using Zebra.Sdk.Comm;
using Zebra.Sdk.Printer;

namespace ZebraZplConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string printerName = "ZDesigner ZQ320 Plus (ZPL)";

            try
            {
                Console.WriteLine("Yüklü yazıcılar:");
                foreach (string p in PrinterSettings.InstalledPrinters)
                    Console.WriteLine("- " + p);

                while (true)
                {
                    Console.WriteLine();
                    Console.WriteLine("Mod seçin:");
                    Console.WriteLine("1 - ZPL test");
                    Console.WriteLine("2 - CPCL test");
                    Console.WriteLine("3 - ESC/POS test");
                    Console.WriteLine("4 - Özel görsel fiş gönder");
                    Console.WriteLine("5 - Yazıcı dilini ZPL yap");
                    Console.WriteLine("6 - Yazıcı dilini Line/CPCL yap");
                    Console.WriteLine("7 - Yazıcı dilini ESC/POS yap");
                    Console.WriteLine("9 - SDK ile cihaz dilini oku");
                    Console.WriteLine("10 - SDK ile ZPL test bas");
                    Console.WriteLine("11 - SDK ile özel görsel fiş bas");
                    Console.WriteLine("0 - Çıkış");
                    Console.Write("Seçim: ");

                    string choice = Console.ReadLine();

                    if (choice == "0")
                        break;

                    switch (choice)
                    {
                        case "1":
                            RawPrinterHelper.SendStringToPrinter(printerName, BuildDiagnosticZpl());
                            Console.WriteLine("ZPL test etiketi yazıcıya gönderildi.");
                            break;
                        case "2":
                            RawPrinterHelper.SendStringToPrinter(printerName, BuildDiagnosticCpcl());
                            Console.WriteLine("CPCL test etiketi yazıcıya gönderildi.");
                            break;
                        case "3":
                            RawPrinterHelper.SendStringToPrinter(printerName, BuildDiagnosticEscPos());
                            Console.WriteLine("ESC/POS test çıktısı yazıcıya gönderildi.");
                            break;
                        case "4":
                            using (Bitmap image = BuildCustomReceiptImage())
                            {
                                string zpl = BitmapToZpl(image, 0, 0);
                                RawPrinterHelper.SendStringToPrinter(printerName, zpl);
                            }

                            Console.WriteLine("Özel fiş görsel olarak ZPL'e çevrilip yazıcıya gönderildi.");
                            break;
                        case "5":
                            RawPrinterHelper.SendStringToPrinter(printerName, BuildSetZplLanguageCommand());
                            Console.WriteLine("Yazıcı dili ZPL olarak ayarlanması için komut gönderildi. Yazıcıyı kapatıp açın.");
                            break;
                        case "6":
                            RawPrinterHelper.SendStringToPrinter(printerName, BuildSetLinePrintLanguageCommand());
                            Console.WriteLine("Yazıcı dili Line/CPCL olarak ayarlanması için komut gönderildi. Yazıcıyı kapatıp açın.");
                            break;
                        case "7":
                            RawPrinterHelper.SendStringToPrinter(printerName, BuildSetEscPosLanguageCommand());
                            Console.WriteLine("Yazıcı dili ESC/POS olarak ayarlanması için komut gönderildi. Yazıcıyı kapatıp açın.");
                            break;
                        case "9":
                            Console.WriteLine("device.languages: " + GetPrinterLanguageWithSdk(printerName));
                            break;
                        case "10":
                            SendToPrinterWithSdk(printerName, BuildDiagnosticZpl());
                            Console.WriteLine("SDK ile ZPL test etiketi yazıcıya gönderildi.");
                            break;
                        case "11":
                            using (Bitmap image = BuildCustomReceiptImage())
                            {
                                string zpl = BitmapToZpl(image, 0, 0);
                                SendToPrinterWithSdk(printerName, zpl);
                            }

                            Console.WriteLine("SDK ile özel görsel fiş yazıcıya gönderildi.");
                            break;
                        default:
                            Console.WriteLine("Geçersiz seçim.");
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hata:");
                Console.WriteLine(ex.ToString());
            }

            Console.ReadKey();
        }

        static string BuildSetZplLanguageCommand()
        {
            return "! U1 setvar \"device.languages\" \"zpl\"\r\n";
        }

        static string BuildSetLinePrintLanguageCommand()
        {
            return "! U1 setvar \"device.languages\" \"line_print\"\r\n";
        }

        static string BuildSetEscPosLanguageCommand()
        {
            return "! U1 setvar \"device.languages\" \"escpos\"\r\n";
        }

        static string GetPrinterLanguageWithSdk(string printerName)
        {
            Connection connection = null;

            try
            {
                connection = new DriverPrinterConnection(printerName);
                connection.Open();

                return SGD.GET("device.languages", connection).Trim();
            }
            finally
            {
                if (connection != null)
                    connection.Close();
            }
        }

        static void SendToPrinterWithSdk(string printerName, string data)
        {
            Connection connection = null;

            try
            {
                connection = new DriverPrinterConnection(printerName);
                connection.Open();

                byte[] bytes = Encoding.UTF8.GetBytes(data);
                connection.Write(bytes, 0, bytes.Length);
            }
            finally
            {
                if (connection != null)
                    connection.Close();
            }
        }

        static string BuildDiagnosticZpl()
        {
            return
@"^XA
^PW384
^LL240
^MD10
^PR2
^FO20,20^A0N,28,28^FDZQ320 ZPL TEST^FS
^FO20,60^GB320,2,2^FS
^FO20,85^GB120,80,4^FS
^FO165,85^BY2
^BCN,80,Y,N,N
^FD123456789012^FS
^FO20,190^A0N,24,24^FDKutu cizgi barkod net olmali^FS
^XZ";
        }

        static string BuildDiagnosticCpcl()
        {
            return
"! 0 200 200 240 1\r\n" +
"CENTER\r\n" +
"TEXT 4 0 0 20 ZQ320 CPCL TEST\r\n" +
"LEFT\r\n" +
"LINE 20 60 360 60 2\r\n" +
"BOX 20 85 140 165 4\r\n" +
"BARCODE 128 2 1 80 165 85 123456789012\r\n" +
"TEXT 4 0 20 190 Kutu cizgi barkod net olmali\r\n" +
"FORM\r\n" +
"PRINT\r\n";
        }

        static string BuildDiagnosticEscPos()
        {
            return
"\x1B@" +
"\x1Ba\x01" +
"ZQ320 ESC/POS TEST\r\n\r\n" +
"\x1Ba\x00" +
"Cizgi ve metin okunuyorsa ESC modu calisiyor.\r\n" +
"--------------------------------\r\n\r\n\r\n";
        }

        static Bitmap BuildCustomReceiptImage()
        {
            const int width = 384;
            const int height = 820;

            Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format24bppRgb);

            using (Graphics graphics = Graphics.FromImage(bitmap))
            using (Font titleFont = new Font("Arial", 24, FontStyle.Bold))
            using (Font headerFont = new Font("Arial", 15, FontStyle.Bold))
            using (Font normalFont = new Font("Consolas", 14, FontStyle.Regular))
            using (Font boldFont = new Font("Consolas", 16, FontStyle.Bold))
            using (Font promoFont = new Font("Arial", 18, FontStyle.Bold))
            using (Pen blackPen = new Pen(Color.Black, 2))
            using (StringFormat center = new StringFormat { Alignment = StringAlignment.Center })
            {
                graphics.Clear(Color.White);
                graphics.SmoothingMode = SmoothingMode.None;
                graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
                graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SingleBitPerPixelGridFit;

                DrawCentered(graphics, "EMIR ALTINAY", titleFont, 18, width, center);
                DrawCentered(graphics, "OZEL FIS TESTI", headerFont, 58, width, center);
                graphics.DrawLine(blackPen, 24, 92, 360, 92);

                DrawLeft(graphics, "Tarih: 04.05.2026", normalFont, 24, 112);
                DrawLeft(graphics, "Saat : 09:55", normalFont, 24, 140);
                DrawLeft(graphics, "Fis No: EA-0001", normalFont, 24, 168);
                graphics.DrawLine(blackPen, 24, 204, 360, 204);

                DrawLeft(graphics, "Urun                         Tutar", normalFont, 24, 224);
                DrawLeft(graphics, "Merhaba paketi              10.00", normalFont, 24, 252);
                DrawLeft(graphics, "Gulumseme bonusu             0.00", normalFont, 24, 280);
                DrawLeft(graphics, "Yazici test hizmeti          1.00", normalFont, 24, 308);
                DrawLeft(graphics, "Ozel hizmet                  5.00", normalFont, 24, 336);
                graphics.DrawLine(blackPen, 24, 372, 360, 372);
                DrawLeft(graphics, "TOPLAM                       16.00", boldFont, 24, 394);
                graphics.DrawLine(blackPen, 24, 434, 360, 434);

                DrawCentered(graphics, "KAMPANYA!", promoFont, 464, width, center);
                DrawCentered(graphics, "Bu fisi gosterene", headerFont, 500, width, center);
                DrawCentered(graphics, "bol bol test ciktisi bedava :)", headerFont, 528, width, center);

                graphics.DrawRectangle(blackPen, 44, 580, 296, 90);
                DrawCentered(graphics, "EA-OZEL-0001", boldFont, 612, width, center);
                DrawCentered(graphics, "|||| ||| |||| ||| ||||", normalFont, 642, width, center);

                graphics.DrawLine(blackPen, 24, 700, 360, 700);
                DrawCentered(graphics, "Emir Altinay'a tesekkurler", headerFont, 724, width, center);
                DrawCentered(graphics, "Yine bekleriz", headerFont, 752, width, center);
            }

            return bitmap;
        }

        static void DrawCentered(Graphics graphics, string text, Font font, int y, int width, StringFormat format)
        {
            graphics.DrawString(text, font, Brushes.Black, new RectangleF(0, y, width, font.Height + 8), format);
        }

        static void DrawLeft(Graphics graphics, string text, Font font, int x, int y)
        {
            graphics.DrawString(text, font, Brushes.Black, x, y);
        }

        static string BitmapToZpl(Bitmap original, int posX, int posY)
        {
            int width = original.Width;
            int height = original.Height;

            int bytesPerRow = (width + 7) / 8;
            int totalBytes = bytesPerRow * height;

            StringBuilder hexData = new StringBuilder(totalBytes * 2);

            for (int y = 0; y < height; y++)
            {
                int bit = 0;
                int currentByte = 0;

                for (int x = 0; x < width; x++)
                {
                    Color pixel = original.GetPixel(x, y);

                    int gray = (pixel.R + pixel.G + pixel.B) / 3;
                    bool isBlack = gray < 128;

                    currentByte <<= 1;

                    if (isBlack)
                        currentByte |= 1;

                    bit++;

                    if (bit == 8)
                    {
                        hexData.Append(currentByte.ToString("X2"));
                        bit = 0;
                        currentByte = 0;
                    }
                }

                if (bit > 0)
                {
                    currentByte <<= 8 - bit;
                    hexData.Append(currentByte.ToString("X2"));
                }
            }

            string zpl =
@"^XA
^PW" + width + @"
^LL" + height + @"
^FO" + posX + "," + posY + @"
^GFA," + totalBytes + "," + totalBytes + "," + bytesPerRow + "," + hexData + @"
^XZ";

            return zpl;
        }
    }

    public class RawPrinterHelper
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        public class DOCINFOA
        {
            public string pDocName;
            public string pOutputFile;
            public string pDataType;
        }

        [DllImport("winspool.Drv", EntryPoint = "OpenPrinterA", SetLastError = true)]
        public static extern bool OpenPrinter(string szPrinter, out IntPtr hPrinter, IntPtr pd);

        [DllImport("winspool.Drv", SetLastError = true)]
        public static extern bool ClosePrinter(IntPtr hPrinter);

        [DllImport("winspool.Drv", EntryPoint = "StartDocPrinterA", SetLastError = true)]
        public static extern bool StartDocPrinter(IntPtr hPrinter, int level, [In] DOCINFOA di);

        [DllImport("winspool.Drv", SetLastError = true)]
        public static extern bool EndDocPrinter(IntPtr hPrinter);

        [DllImport("winspool.Drv", SetLastError = true)]
        public static extern bool StartPagePrinter(IntPtr hPrinter);

        [DllImport("winspool.Drv", SetLastError = true)]
        public static extern bool EndPagePrinter(IntPtr hPrinter);

        [DllImport("winspool.Drv", SetLastError = true)]
        public static extern bool WritePrinter(IntPtr hPrinter, byte[] pBytes, int dwCount, out int dwWritten);

        public static void SendStringToPrinter(string printerName, string zpl)
        {
            IntPtr hPrinter;

            if (!OpenPrinter(printerName, out hPrinter, IntPtr.Zero))
                throw new Exception("Yazıcı açılamadı: " + printerName);

            try
            {
                DOCINFOA di = new DOCINFOA();
                di.pDocName = "PNG to ZPL";
                di.pDataType = "RAW";

                StartDocPrinter(hPrinter, 1, di);
                StartPagePrinter(hPrinter);

                byte[] bytes = Encoding.UTF8.GetBytes(zpl);
                int written;

                WritePrinter(hPrinter, bytes, bytes.Length, out written);

                EndPagePrinter(hPrinter);
                EndDocPrinter(hPrinter);
            }
            finally
            {
                ClosePrinter(hPrinter);
            }
        }
    }
}
