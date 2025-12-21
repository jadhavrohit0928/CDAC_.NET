using System;
using System.Collections.Generic;
using System.Linq;
using static LINQ_Assignment_50Quries.Program;
namespace LINQ_Assignment_50Quries
{
    internal class Program
    {
        public class Student
        {
            public int Id { get; set; }
            public string? Name { get; set; }
            public int Age { get; set; }
            public string? Gender { get; set; }
            public int Marks { get; set; }
            public string? City { get; set; }

            
        }
        public static void Main()
        {

            List<Student> students = new List<Student>
            {
                new Student { Id = 1, Name = "Amit", Age = 20, Gender = "Male", Marks = 85, City = "Mumbai" },
                new Student { Id = 2, Name = "Priya", Age = 22, Gender = "Female", Marks = 92, City = "Pune" },
                new Student { Id = 3, Name = "Rohan", Age = 19, Gender = "Male", Marks = 76, City = "Delhi" },
                new Student { Id = 4, Name = "Sneha", Age = 21, Gender = "Female", Marks = 81, City = "Mumbai" },
                new Student { Id = 5, Name = "Vikram", Age = 23, Gender = "Male", Marks = 89, City = "Chennai" },
                new Student { Id = 6, Name = "Neha", Age = 20, Gender = "Female", Marks = 95, City = "Pune" },
                new Student { Id = 7, Name = "Karan", Age = 22, Gender = "Male", Marks = 72, City = "Kolkata" },
                new Student { Id = 8, Name = "Divya", Age = 19, Gender = "Female", Marks = 68, City = "Delhi" },
                new Student { Id = 9, Name = "Rahul", Age = 24, Gender = "Male", Marks = 90, City = "Bangalore" },
                new Student { Id = 10, Name = "Pooja", Age = 21, Gender = "Female", Marks = 88, City = "Mumbai" } };

            Console.WriteLine("1. Display all student names \n");
            var q1 = students.Select(s => s.Name);
            foreach (var Name in q1)
            {
                Console.WriteLine(Name);
            }

            Console.WriteLine("2. Display all students from Mumbai \n");
            var q2 = students.Where(s => s.City == "Mumbai");

            foreach (var item in q2)
            {
                Console.WriteLine(item.City);
            }

            //Console.WriteLine("3. Display names and marks of students who scored more than 80 \n");
            //var q3 = students.Where(s => s.Marks > 80).Select(s => new { s.Name, s.Marks });


            Console.WriteLine("4. Find all female students \n");
            var q4 = students.Where(s => s.Gender == "Female");
            foreach (var item in q4)
            {
                Console.WriteLine(item);
            }

            //Console.WriteLine("5. Find all male students with marks above 85 \n");
            //var q5 = students.Where(s => s.Gender == "Male" && s.Marks > 85);


            //Console.WriteLine(" 6. Find the student with Id = 5 \n");
            //var q6 = students.FirstOrDefault(s => s.Id == 5);


            //Console.WriteLine(" 7. Display students sorted by name \n");
            //var q7 = students.OrderBy(s => s.Name);


            //Console.WriteLine("8. Display students sorted by marks descending \n");
            //var q8 = students.OrderByDescending(s => s.Marks);


            //Console.WriteLine("9. Display names of students between age 20 and 22 \n");
            //var q9 = students.Where(s => s.Age >= 20 && s.Age <= 22).Select(s => s.Name);


            //Console.WriteLine("10. Display distinct city names \n");
            //var q10 = students.Select(s => s.City).Distinct();


            //Console.WriteLine("11. Count total number of students \n");
            //var q11 = students.Count();


            //Console.WriteLine("12. Count number of male students \n");
            //var q12 = students.Count(s => s.Gender == "Male");


            //Console.WriteLine("13. Find the average marks of all students \n");
            //var q13 = students.Average(s => s.Marks);


            //Console.WriteLine("14. Find maximum marks scored \n");
            //var q14 = students.Max(s => s.Marks);


            //Console.WriteLine("15. Find minimum marks scored \n");
            //var q15 = students.Min(s => s.Marks);


            //Console.WriteLine("16. Find the top 3 students by marks \n");
            //var q16 = students.OrderByDescending(s => s.Marks).Take(3);


            //Console.WriteLine("17. Find all students whose name starts with “P” \n");
            //var q17 = students.Where(s => s.Name.StartsWith("P"));


            //Console.WriteLine("18. Find all students from Pune or Mumbai \n");
            //var q18 = students.Where(s => s.City == "Pune" || s.City == "Mumbai");


            //Console.WriteLine("19. Display names in uppercase \n");
            //var q19 = students.Select(s => s.Name.ToUpper());


            //Console.WriteLine("20. Check if any student scored 100 \n");
            //var q20 = students.Any(s => s.Marks == 100);


            //Console.WriteLine("21. Group students by city \n");
            //var q21 = students.GroupBy(s => s.City);


            //Console.WriteLine("22. Count how many students are there in each city \n");
            //var q22 = students.GroupBy(s => s.City)
            //                  .Select(g => new { City = g.Key, Count = g.Count() });


            //Console.WriteLine("23. Find average marks per city \n");
            //var q23 = students.GroupBy(s => s.City)
            //                  .Select(g => new { City = g.Key, AvgMarks = g.Average(s => s.Marks) });


            //Console.WriteLine("24. Find highest marks per city \n");
            //var q24 = students.GroupBy(s => s.City)
            //                  .Select(g => new { City = g.Key, MaxMarks = g.Max(s => s.Marks) });


            //Console.WriteLine("25. Find the city with the most students \n");
            //var q25 = students.GroupBy(s => s.City)
            //                  .OrderByDescending(g => g.Count())
            //                  .First().Key;


            //Console.WriteLine("26. Display cities having at least 2 students \n");
            //var q26 = students.GroupBy(s => s.City)
            //                  .Where(g => g.Count() >= 2)
            //                  .Select(g => g.Key);


            //Console.WriteLine(" 27. Group students by gender and find average marks for each \n");
            //var q27 = students.GroupBy(s => s.Gender)
            //                  .Select(g => new { Gender = g.Key, AvgMarks = g.Average(s => s.Marks) });


            //Console.WriteLine("28. Group students by age and list names under each age \n");
            //var q28 = students.GroupBy(s => s.Age)
            //                  .Select(g => new { Age = g.Key, Names = g.Select(s => s.Name) });


            //Console.WriteLine(" 29. Find all students living in cities that start with ‘D’ \n");
            //var q29 = students.Where(s => s.City.StartsWith("D"));


            //Console.WriteLine(" 30. Find total marks of all students combined \n");
            //var q30 = students.Sum(s => s.Marks);


            //Console.WriteLine("31. Display names and marks ordered first by city, then marks descending \n");
            //var q31 = students.OrderBy(s => s.City)
            //                  .ThenByDescending(s => s.Marks)
            //                  .Select(s => new { s.Name, s.Marks, s.City });


            //Console.WriteLine("32. Select only Name and City into an anonymous object \n");
            //var q32 = students.Select(s => new { s.Name, s.City });


            //Console.WriteLine("33. Find students whose names contain “a” \n");
            //var q33 = students.Where(s => s.Name.Contains("a", StringComparison.OrdinalIgnoreCase));


            //Console.WriteLine("34. Find students with even Ids \n");
            //var q34 = students.Where(s => s.Id % 2 == 0);


            //Console.WriteLine("35. Skip first 3 students and display the rest \n");
            //var q35 = students.Skip(3);


            //Console.WriteLine("36. Take first 5 students only \n");
            //var q36 = students.Take(5);


            //Console.WriteLine("37. Find second highest marks \n");
            //var q37 = students.OrderByDescending(s => s.Marks)
            //                  .Skip(1)
            //                  .First().Marks;


            //Console.WriteLine("38. Find students who have marks between 70 and 90 \n");
            //var q38 = students.Where(s => s.Marks >= 70 && s.Marks <= 90);


            //Console.WriteLine("39. Find students whose age is not 21 \n");
            //var q39 = students.Where(s => s.Age != 21);


            //Console.WriteLine("40. Display all names separated by commas as a single string \n");
            //var q40 = string.Join(", ", students.Select(s => s.Name));


            //Console.WriteLine("41. Check if all students are above 18 years of age \n");
            //var q41 = students.All(s => s.Age > 18);


            //Console.WriteLine("42. Find students grouped by gender and city together \n");
            //var q42 = students.GroupBy(s => new { s.Gender, s.City });


            //Console.WriteLine("43. Create a new list of only names of female students \n");
            //var q43 = students.Where(s => s.Gender == "Female")
            //                  .Select(s => s.Name)
            //                  .ToList();


            //Console.WriteLine("44. Check if there is any student from Hyderabad \n");
            //var q44 = students.Any(s => s.City == "Hyderabad");


            //Console.WriteLine("45. Find average marks of male students only \n");
            //var q45 = students.Where(s => s.Gender == "Male").Average(s => s.Marks);


            //Console.WriteLine("46. Find the youngest student \n");
            //var q46 = students.OrderBy(s => s.Age).First();


            //Console.WriteLine("47. Find the oldest student \n");
            //var q47 = students.OrderByDescending(s => s.Age).First();


            //Console.WriteLine("48. Order students by marks descending and select top 1 \n");
            //var q48 = students.OrderByDescending(s => s.Marks).First();


            //Console.WriteLine("49. Display students in alphabetical order of city, then name \n");
            //var q49 = students.OrderBy(s => s.City).ThenBy(s => s.Name);


            //Console.WriteLine("50. Find the total marks of all female students \n");
            //var q50 = students.Where(s => s.Gender == "Female").Sum(s => s.Marks);
        }

    }
} 
