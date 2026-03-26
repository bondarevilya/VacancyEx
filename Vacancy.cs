namespace VacancyEx;

public class Vacancy
{
    public int MinAge { get; set; }
    public int MaxAge { get; set; }
    public char RequiredGender  { get; set; }
    public string? RequiredSkill { get; set; }

    public Vacancy(int minAge, int maxAge, char requiredGender, string? requiredSkill)
    {
        MinAge = minAge;
        MaxAge = maxAge;
        RequiredGender = requiredGender;
        RequiredSkill = requiredSkill;
    }
}