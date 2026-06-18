public class Personservice
{
    public List<Person> Persons = [];
    public void AddPerson(Person person)
    {
        Persons.Add(person);
    }
    public List<Person> GetAllPersons()
    {
        return Persons;
    }
        public void DeletePerson(int id)
    {
        var person  = new Person();
        foreach(var s in Persons)
        {
            if(s.Id == id) person = s;
        }
        Persons.Remove(person);
    }
}