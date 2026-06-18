var service = new Personservice();
while (true)
{
    System.Console.WriteLine(@" Choose any operations
    1 - Add Person. 
    2 - Show All person 
    3 - Delete Person by Id
    0 - Exit
    -->");
    var input = Console.ReadLine();
    switch (input)
    {
        case "1":
        Console.Write("Enter name: ");
        var name = Console.ReadLine();
        System.Console.Write("Enter age: ");
        var age = Convert.ToInt32(Console.ReadLine());
        var id = 0;
        if(service.Persons.Count == 0)
            {
                id = 1;
            }
            else
            {
                id = service.Persons.Max( x => x.Id)+1;
            }
        var person = new Person() { Id = id, Name = name, Age = age};
        service.AddPerson(person);
        break;  

        case "2":
        var persons = service.GetAllPersons();
        foreach( var s in persons)
        {
            System.Console.WriteLine(s.Id + " " + s.Name + " " + s.Age); 
        }  
        break;
        case "3":
        Console.Write("Enter Id to delete: ");
        var personId = Convert.ToInt32(Console.ReadLine());
        service.DeletePerson(personId);
        break;

        case "0":
        return;
    }
}