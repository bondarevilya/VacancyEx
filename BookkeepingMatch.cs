using VacancyEx.Services;

namespace VacancyEx;

public class BookkeepingMatch : ICandidateMatche
{
    public bool IsMatch(Candidate candidate, Vacancy vacancy)
    {
        if (candidate.Age < vacancy.MinAge || candidate.Age > vacancy.MaxAge)
        {
            return false;
        }
        else if (candidate.Gender != vacancy.RequiredGender)
        {
            return false;
        }
        else if (!candidate.Skills.Contains(vacancy.RequiredSkill))
        {
            return false;
        }
        return true;
    }
}