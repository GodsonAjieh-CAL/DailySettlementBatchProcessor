using System.ComponentModel.DataAnnotations;

namespace DailySettlementBatchProcessor
{

    internal class Program
    {

        static void Main(string[] args)
        {
            int validCounter = 0;
            int quarantinedCounter = 0;
            int totalCounter = 0;

            string settlement_batch = "settlement_batch";
            Directory.CreateDirectory(settlement_batch);

            var inst1 = "GA7000|GAM|10|GBP";
            var inst2 = "GA7000|Newton|100|GBP";
            var inst3 = "GA7000|Apex|1000|GBP";
            var inst4 = "GA7000|GBP";
            var inst5 = "GA7000|100000";

            File.WriteAllText(Path.Combine(settlement_batch, "inst1.txt"), inst1);
            File.WriteAllText(Path.Combine(settlement_batch, "inst2.txt"), inst2);
            File.WriteAllText(Path.Combine(settlement_batch, "inst3.txt"), inst3);
            File.WriteAllText(Path.Combine(settlement_batch, "inst4.txt"), inst4);
            File.WriteAllText(Path.Combine(settlement_batch, "inst5.txt"), inst5);

            string[] allFiles = Directory.GetFiles(settlement_batch);

            foreach (string settle in allFiles)
            {
                string dataLine;
                using (var reader = new StreamReader(settle))
                {
                    dataLine = reader.ReadLine();
                }

                var data = dataLine.Split("|");
                //decimal.Parse(data[2]); this requires exception handling, tryparse used below instead

                bool isValid = data.Length == 4 && decimal.TryParse(data[2], out decimal amount);

                if (!isValid)
                {
                    //Console.WriteLine("File cannot be processed");
                    string quarantine = "quarantine";
                    Directory.CreateDirectory(quarantine);

                    string destination = Path.Combine(quarantine, Path.GetFileName(settle));
                    File.Move(settle, destination);
                    string filePath = Path.GetFileName(settle);
                    Console.WriteLine($"{filePath} quarantined - malformed data");
                    quarantinedCounter++;
                }
                else
                {
                    //Console.WriteLine("Valid file");
                    string valid = "valid";
                    Directory.CreateDirectory(valid);

                    string destination = Path.Combine(valid, Path.GetFileName(settle));
                    File.Move(settle, destination);
                    string filePath = Path.GetFileName(settle);
                    Console.WriteLine($"{filePath} valid - {settle}");
                    validCounter++;


                    /*
                    using (var writer = new StreamWriter(valid))
                    {
                        writer.WriteLine($"{filePath} valid - {data}");
                    } read challenge wrong thought i had to write to file */
                }

            }

            string audit = "batch_summary.log";
            //Directory.CreateDirectory(audit); not needed since Streamwriter creates the file itself and I need to create file not directory

            try
            {
                using (var writer = new StreamWriter(audit))
                {
                    writer.WriteLine($"[{DateTime.Now}] Batch complete - {validCounter} valid, {quarantinedCounter} quarantined");

                }
                Console.WriteLine($"[{DateTime.Now}] Batch complete - {validCounter} valid, {quarantinedCounter} qurantined");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Something went wrong {ex}");
            }

            totalCounter = validCounter + quarantinedCounter;
            Console.WriteLine($"Total Processed | {totalCounter} | valid settlements {validCounter} | Qurantined settlements {quarantinedCounter}");

        }
    }
}
