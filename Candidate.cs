namespace VacancyEx;

public class Candidate
{
    public string Name { get; set; }
    public int Age { get; set; }
    public char Gender { get; set; }
    public List<string> Skills { get; set; }

    public Candidate(string name, int age, char gender, List<string> skills)
    {
        Name = name;
        Age = age;
        Gender = gender;
        Skills = skills;
    }

    public override string ToString()
    {
        string gender = (Gender == 'm') ? "Male" : "Female";
        return $"Name: {Name}, Age: {Age}, Gender: {gender}, Skills: {string.Join(", ", Skills)}";
    }
}