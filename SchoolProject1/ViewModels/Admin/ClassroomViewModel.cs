namespace SchoolProject1.ViewModels.Admin
{
    public class ClassroomViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Building { get; set; }

        public int Capacity { get; set; }

        public string Location { get; set; }

        public int TotalSections { get; set; }
        public string DisplayName => $"{Name} | {Building}";
    }
}
