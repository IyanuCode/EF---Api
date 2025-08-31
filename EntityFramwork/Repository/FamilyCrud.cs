using System;
using System.Collections.Generic;
using System.Linq;

namespace BinarryAss.EntityFramwork.Repository
{
    public class FamilyCrud : IFamily
    {
        private readonly FamilyDbContext _context;

        // Inject DbContext via constructor
        public FamilyCrud(FamilyDbContext context)
        {
            _context = context;
        }

        // Console version for local use
        public Family AddFamily()
        {
            var family = new Family();
            string? name;
            int age;

            while (true)
            {
                Console.WriteLine("Enter name:");
                name = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(name) || name.Length < 3 || !name.All(char.IsLetter))
                {
                    Console.WriteLine("Invalid name! Try again.");
                    continue;
                }
                family.Name = name;
                break;
            }

            while (true)
            {
                Console.WriteLine("Enter age:");
                if (!int.TryParse(Console.ReadLine(), out age) || age < 0 || age > 100)
                {
                    Console.WriteLine("Invalid age! Try again.");
                    continue;
                }
                family.age = age;
                break;
            }

            _context.Families.Add(family);
            _context.SaveChanges();
            Console.WriteLine(family.ToString());
            return family;
        }

        // ---------------------- API Methods ----------------------

        public Family AddFamilyFromApi(Family family)
        {
            _context.Families.Add(family);
            _context.SaveChanges();
            return family;
        }

        public Family? GetFamilyByIdFromId(int id)
        {
            return _context.Families.Find(id);
        }

        public List<Family> GetAllFamiliesFromApi()
        {
            return _context.Families.ToList();
        }

        public Family? UpdateFamilyFromApi(int id, Family updated)
        {
            var family = _context.Families.Find(id);
            if (family == null) return null;

            if (!string.IsNullOrWhiteSpace(updated.Name))
                family.Name = updated.Name;

            if (updated.age >= 0) // only update if age is valid
                family.age = updated.age;

            _context.SaveChanges();
            return family;
        }

        public string DeleteFamilyByIdFromApi(int id)
        {
            var family = _context.Families.Find(id);
            if (family == null)
                return $"Family with id:{id} does not exist.";

            _context.Families.Remove(family);
            _context.SaveChanges();
            return $"Family with id:{id} deleted successfully.";
        }

        // ---------------------- Console Methods ----------------------
        public string DeleteFamilyById() => throw new NotImplementedException();
        public Family UpdateFamily() => throw new NotImplementedException();
        public List<Family> GetAllFamilies() => throw new NotImplementedException();
        public Family GetFamilyById() => throw new NotImplementedException();
    }
}
