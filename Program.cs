using System.Globalization;

namespace _17._4_ExeFixação
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string path = @"c:\temp\ex\source\file.csv";
                string targetPath = @"c:\temp\ex\source\out\summary.csv";

                Directory.CreateDirectory(Path.GetDirectoryName(targetPath));
                File.Create(targetPath).Close();

                string[] file = File.ReadAllLines(path);
                string[] split;

                foreach (string line in file)
                {
                    split = line.Split(';');
                    double subTotal = 
                        double.Parse(split[1], CultureInfo.InvariantCulture) * 
                        double.Parse(split[2], CultureInfo.InvariantCulture);
                    using(StreamWriter sw = File.AppendText(targetPath))
                    {
                        sw.WriteLine(split[0]+"; "+ subTotal.ToString("n2", CultureInfo.InvariantCulture));
                    }
                }
;

            }
            catch (IOException ex)
            {
                Console.WriteLine("Erro: " + ex.Message);
            }

        }
    }
}