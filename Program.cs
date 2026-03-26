namespace VacancyEx;

class Program
{
    static void Main(string[] args)
    {
        Vacancy vacancy = new Vacancy(30,35,'m', "Bookkeeping");
        
        BookkeepingMatch match = new BookkeepingMatch();
        
        List<Candidate> candidates = new List<Candidate>()
        {
            new Candidate("Ilya", 19, 'm', ["Trained", "Fast", "Developing"]),
            new Candidate("Klod", 30, 'm', ["Bookkeeping", "Developing"]),
            new Candidate("Nazim", 20, 'm', ["Trained"]),
            new Candidate("Niki", 21, 'm', ["Pretty", "Developing"])
        };

        List<Candidate> suitableCandidates = new List<Candidate>();

        foreach (Candidate can in candidates)
        {
            if (match.IsMatch(can, vacancy))
            {
                suitableCandidates.Add(can);
                Console.WriteLine($"The {can.Name} on {can.Age} years old is suitable and added to list.");
            }
        }

        Console.WriteLine(suitableCandidates.Count);
        Console.WriteLine(string.Join( ",", suitableCandidates.ToArray() ));
        Console.WriteLine("End");
    }
}