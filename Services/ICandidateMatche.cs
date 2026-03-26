namespace VacancyEx.Services;

public interface ICandidateMatche
{
    bool IsMatch(Candidate candidate, Vacancy vacancy);
}