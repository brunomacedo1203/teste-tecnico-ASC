using TesteTecnico.Console.Models;

namespace TesteTecnico.Console.Services;

public static class PeopleProcessor
{
    public static PeopleStatistics CalculateStatistics(IReadOnlyList<Person> people)
    {
        if (people is null)
        {
            throw new ArgumentNullException(nameof(people));
        }

        if (people.Count == 0)
        {
            throw new ArgumentException("The people list cannot be empty.", nameof(people));
        }

        var ageSum = 0;
        var underageCount = 0;
        var youngest = people[0];
        var oldest = people[0];

        foreach (var person in people)
        {
            ageSum += person.Age;

            if (person.Age < 18)
            {
                underageCount++;
            }

            if (person.Age < youngest.Age)
            {
                youngest = person;
            }

            if (person.Age > oldest.Age)
            {
                oldest = person;
            }
        }

        var averageAge = (double)ageSum / people.Count;
        return new PeopleStatistics(averageAge, youngest, oldest, underageCount);
    }
}

public sealed record PeopleStatistics(double AverageAge, Person Youngest, Person Oldest, int UnderageCount);
