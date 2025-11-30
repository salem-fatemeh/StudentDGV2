using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentDGV
{
    internal class PersomManager
    {
        static List<Person> persons;
        public PersomManager()
        {
            if(persons == null)
                persons = new List<Person>();
        }
        internal IReadOnlyList<Person> GetPersons()
        {
            return persons;
        }
        internal void Add(Person person)
        {
            persons.Add(person);
        }
        internal void RemovePerson(Person person)
        {
            persons.Remove(person);
        }

        
    }
}
