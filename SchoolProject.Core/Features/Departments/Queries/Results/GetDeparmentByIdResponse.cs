namespace SchoolProject.Core.Features.Departments.Queries.Results
{
    public class GetDeparmentByIdResponse
    {
        public int Id { get; set; }
        public string DName { get; set; }
        public string MangerName { get; set; }

        public List<StudentResponse>? StudentList { get; set; }
        public List<SubjectResponse>? SubjectList { get; set; }
        public List<InstuctorResponse>? InstuctorList { get; set; }


    }

    public class StudentResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
    public class SubjectResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
    public class InstuctorResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
