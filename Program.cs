namespace COMP003A.LectureActivity6
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Student student1 = new Student("Zach", 30);
            Student student2 = new Student("Jordan", 29);

            student1.DisplayInfo();
            student2.DisplayInfo();

            student2.Age = 30;

// PART F - Each Student object has it's own data because it is all encapsulated within it's object. When lines 8 and 9 are called, they create their own objects that have their own state and manager their own data.
// Main doesnt need to know how DisplayInfo works because it is all part of the object that gets referenced on Student.cs. That handles what DisplayInfo is/does.
// This activity helps show what encapsulation is because it shows how to handle data in small parts at a time, but to always have whatever is being managed to only be managed within it's own scope. 

            student1.DisplayInfo();
            student2.DisplayInfo();

        }
    }
}
