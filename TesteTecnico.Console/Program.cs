using TesteTecnico.Console.Models;

var people = new List<Person>
{
    new Person("Ana", 22),
    new Person("Bruno", 17),
    new Person("Carlos", 30),
    new Person("Diana", 15),
    new Person("Eduardo", 45),
};

Console.WriteLine("Lista de pessoas:");
foreach (var person in people)
{
    Console.WriteLine($"- {person.Name} ({person.Age})");
}
