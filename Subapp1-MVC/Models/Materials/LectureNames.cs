namespace WebApp.Models
{
    // Short names of the lectures, in the same order as on Canvas.
    // 0 is the FAQ, 1-11 are lectures, 12-13 are the extra sections.
    public static class LectureNames
    {
        public static readonly Dictionary<int, string> All = new()
        {
            [0] = "Start here (FAQ)",
            [1] = "Introduction",
            [2] = "Model-View-Controller",
            [3] = "MVC continued",
            [4] = "Database with EF",
            [5] = "Database with EF continued",
            [6] = "Accessibility & Usability",
            [7] = "How to work with AI",
            [8] = "React components",
            [9] = "React GET & TypeScript",
            [10] = "React POST, PUT, DELETE",
            [11] = "Recap & Exam Q&A",
            [12] = "HTML & JavaScript",
            [13] = "Angular (2023)"
        };
    }
}