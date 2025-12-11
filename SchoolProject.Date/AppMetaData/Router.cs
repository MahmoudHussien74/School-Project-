namespace SchoolProject.Date.AppMetaData
{
    public static class Router
    {
        public const string root = "Api";
        public const string varsion = "V1";
        public const string Rule = root + "/" + varsion + "/";

        public static class StudentRoute
        {
            public const string prefix = Rule + "student" + "/";
            public const string List = prefix + "List";
            public const string GetById = prefix + "{id}";
            public const string Create = prefix + "Create";
            public const string Update = prefix + "Update";
        }
    }
}
