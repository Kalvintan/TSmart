using System.Diagnostics;
using System.Text;
using Zebra.Sdk.Comm;
using Zebra.Sdk.Printer;

namespace TSmart.Controllers
{
    public static class PrintLabels
    {
        public record PrintLabelParameters
        {
            public string? Barcode { get; init; }
            public int NumberOfCopies { get; init; }
            public int PrintSpeed { get; init; }
            public int PrintDarkness { get; init; }
            public int? PackingDate { get; init; }
            public int? PurchaseDate { get; init; }
            public int? ExpiredDate { get; init; }
            public string? Name { get; init; }
            public string? Weight { get; init; }
            public string? Price { get; init; }
            public string? Location { get; init; }
        }

        public record Print25_00x25_00LabelParameters
        {
            public string? Barcode { get; init; }
            public int NumberOfCopies { get; init; }
            public int PrintSpeed { get; init; }
            public int PrintDarkness { get; init; }
            public string? Code { get; init; }
            public string? UUID { get; init; }
        }

        public static void Print50_80x31_75Label(PrintLabelParameters parameters)
        {
            TcpConnection? connection = null;

            string printerIpAddress = "192.168.4.175";
            int printerPort = 9100;

            try
            {
                connection = new TcpConnection(printerIpAddress, printerPort);
                connection.Open();

                ZebraPrinter printer = ZebraPrinterFactory.GetInstance(connection);
                var printerStatus = printer.GetCurrentStatus();

                // loop while printing until print is complete or there is an error
                while ((printerStatus.numberOfFormatsInReceiveBuffer > 0) && (printerStatus.isReadyToPrint))
                {
                    printerStatus = printer.GetCurrentStatus();
                }
                if (printerStatus.isReadyToPrint)
                {
                    Debug.WriteLine("Ready To Print");

                    string zplCommand = $"""
                    ^XA
                    ~TA000
                    ~JSN
                    ^LT8
                    ^MTD
                    ^PON
                    ^PMN
                    ^LH0,0
                    ^JMA
                    ^PR{parameters.PrintSpeed},{parameters.PrintDarkness}
                    ~SD12
                    ^JUS
                    ^LRN
                    ^CI27
                    ^PA0,1,1,0
                    ^XZ

                    ^XA
                    ^MMT
                    ^PW384
                    ^LS0
                    ^FO0,196^GFA,41,2640,48,:Z64:eJztwTEBAAAAwqD+qWcHb6AAAOA3m5lGRw==:2761
                    ^FPH,1^FT384,66^A0I,36,35^FH\^CI28^FDPUR^FS^CI27
                    ^FPH,3^FT384,25^A0I,36,35^FH\^CI28^FDPAC^FS^CI27
                    ^FPH,3^FT384,108^A0I,36,35^FH\^CI28^FDEXP^FS^CI27
                    ^FT132,16^BOI,4,N,204,N,0,
                    ^FH\^FD{parameters.Barcode}^FS
                    ^FT321,65^A0I,37,43^FH\^CI28^FD{parameters.PurchaseDate}^FS^CI27
                    ^FT321,25^A0I,37,43^FH\^CI28^FD{parameters.PackingDate}^FS^CI27
                    ^FT321,107^A0I,37,43^FH\^CI28^FD{parameters.ExpiredDate}^FS^CI27
                    ^FT384,155^A0I,37,38^FB377,1,9,R^FH\^CI28^FD{parameters.Price}^FS^CI27
                    ^FT384,155^A0I,37,41^FB231,1,9,R^FH\^CI28^FD{parameters.Weight}^FS^CI27
                    ^FT384,158^A0I,34,35^FH\^CI28^FD{parameters.Location}^FS^CI27
                    ^FO113,197^GB171,53,51^FS
                    ^LRY^FT384,208^A0I,42,48^FB373,1,11,C^FH\^CI28^FD{parameters.Name}^FS^CI27^LRN
                    ^PQ{parameters.NumberOfCopies},,,Y
                    ^XZ
                    """;

                    connection.Write(Encoding.UTF8.GetBytes(zplCommand));
                }
                else if (printerStatus.isPaused)
                {
                    Debug.WriteLine("Cannot Print because the printer is paused.");
                }
                else if (printerStatus.isHeadOpen)
                {
                    Debug.WriteLine("Cannot Print because the printer head is open.");
                }
                else if (printerStatus.isPaperOut)
                {
                    Debug.WriteLine("Cannot Print because the paper is out.");
                }
                else
                {
                    Debug.WriteLine("Cannot Print.");
                }
            }
            catch (ConnectionException e)
            {
                Console.WriteLine(e.ToString());
            }
            finally
            {
                connection?.Close();
            }
        }

        public static void Print25_00x25_00Label(Print25_00x25_00LabelParameters parameters)
        {
            TcpConnection? connection = null;

            string printerIpAddress = "192.168.4.67";
            int printerPort = 9100;
            var labelMarginX = -8; //Positive to the left, negative to the right
            var labelMarginY = -4; //Positive to the top, negative to the bottom
            string labelLastUpdated = "13.05.2024";

            try
            {
                connection = new TcpConnection(printerIpAddress, printerPort);
                connection.Open();

                ZebraPrinter printer = ZebraPrinterFactory.GetInstance(PrinterLanguage.ZPL, connection);
                var printerStatus = printer.GetCurrentStatus();

                // loop while printing until print is complete or there is an error
                while ((printerStatus.numberOfFormatsInReceiveBuffer > 0) && (printerStatus.isReadyToPrint))
                {
                    printerStatus = printer.GetCurrentStatus();
                }
                if (printerStatus.isReadyToPrint)
                {
                    Debug.WriteLine("Ready To Print");

                    string zplCommand = $$"""
                    ^XA
                    ~TA000
                    ~JSN
                    ^LT45
                    ^MNW
                    ^MTD
                    ^PON
                    ^PMN
                    ^LH0,0
                    ^JMA
                    ^PR{{parameters.PrintSpeed}},{{parameters.PrintDarkness}}
                    ^JMA
                    ^PR5,5
                    ~SD20
                    ^JUS
                    ^LRN
                    ^CI27
                    ^PA0,1,1,0
                    ^XZ

                    ^XA
                    ^MMT
                    ^PW380
                    ^LS-16
                    ^FT{{23 + labelMarginX}},{{52 + labelMarginY}}^A0R,11,13^FH\^CI28^FDPRINTED^FS^CI27
                    ^FT{{13 + labelMarginX}},{{52 + labelMarginY}}^A0R,11,13^FH\^CI28^FDUPDATED^FS^CI27
                    ^FO0,{{180 + labelMarginY}}^GFA,157,230,5,:Z64:eJylziEOwkAQheF/QgK4WlyvgZtr4bo3YwgCyRHYI1SuaPqYZIuoRrzP/ckDD/gXS85WPC6d8Lha9bjZ7NGs+WNj8Wez1V/N5O/k/vkhdUhmJql2XApGqTBIcNK6cdAClgFkAFPdvRpLMuQ4whd7ZVej:F197
                    ^FT{{185 + labelMarginX}},{{90 + labelMarginY}}^BOI,6,N,0,N,1,
                    ^FH\^FD{{parameters.UUID}}^FS
                    ^FT{{228 + labelMarginX}},{{52 + labelMarginY}}^A0I,41,53^FB228,1,10,C^FH\^CI28^FD{{parameters.Code}}\5C&^FS^CI27
                    ^SL0,1
                    ^FT{{23 + labelMarginX}},{{104 + labelMarginY}}^A0R,11,13
                    ^FC%,{,#
                    ^FH\^CI28^FD%d.%m.%Y^FS^CI27
                    ^FT{{13 + labelMarginX}},{{104 + labelMarginY}}^A0R,11,13^FH\^CI28^FD{{labelLastUpdated}}^FS^CI27
                    ^PQ{{parameters.NumberOfCopies}},0,1,Y
                    ^XZ
                    """;

                    connection.Write(Encoding.UTF8.GetBytes(zplCommand));
                }
                else if (printerStatus.isPaused)
                {
                    Debug.WriteLine("Cannot Print because the printer is paused.");
                }
                else if (printerStatus.isHeadOpen)
                {
                    Debug.WriteLine("Cannot Print because the printer head is open.");
                }
                else if (printerStatus.isPaperOut)
                {
                    Debug.WriteLine("Cannot Print because the paper is out.");
                }
                else
                {
                    Debug.WriteLine("Cannot Print.");
                }                
            }
            catch (Exception)
            {
            }
            finally
            {
                connection?.Close();
            }
        }
    }
}
