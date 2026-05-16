using System.Globalization;
using System.Runtime.Intrinsics.X86;

namespace Fødselsdagen
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Indtast fødselsdato - følg formatet dd-MM-yyyy UDEN bindestreg, feks 01012011");
            string input = Console.ReadLine();
            DateTime birthday = DateTime.ParseExact(input, "ddMMyyyy", CultureInfo.InvariantCulture);
            TimeSpan difference = DateTime.Today - birthday;
            int years = (int)Math.Floor(difference.TotalDays / 365.2425); //Math.Floor runder ned til nærmeste heltal

            DateTime birthday2 = birthday.AddYears(years);
            TimeSpan difference2 = DateTime.Today - birthday2;
            int days = (int)Math.Floor(difference2.TotalDays);


            Console.WriteLine("Du er " + years + " år og " + days + " dage gammel");

        }
    }
}
