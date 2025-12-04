
namespace School.Class
{
    internal class Students
    {
        public string Name { get; set; }
        public int Registration { get; set; }
        public DateTime BirthTime { get; set; }
        public LevelEducation EducationLevel { get; set; }

        public int Age
        {
            get
            {
                int age = DateTime.Now.Year - BirthTime.Year;
                if (DateTime.Now.Date < BirthTime.AddYears(age)) age--;
                return age;
            }
        }

        public Students(string name, int registration, DateTime birthTime, LevelEducation educationLevel)
        {
            Name = name;
            Registration = registration;
            BirthTime = birthTime;
            EducationLevel = educationLevel;
        }

        public override string ToString()
        {
            return
                "===== Enrollment Summary =====\n" +
                $"Name: {Name}\n" +
                $"Registration: {Registration}\n" +
                $"Birth: {BirthTime:dd/MM/yyyy}\n" +
                $"Age: {Age}\n" +
                $"Education Level: {EducationLevel}\n";
        }
    }
}
