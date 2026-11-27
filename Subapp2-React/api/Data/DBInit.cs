using Microsoft.EntityFrameworkCore;

namespace QuizCraft.Api.Models;

// Runs at startup: applies migrations and fills the game database with starter content.
// Every block checks first, so running it again never creates duplicates.
public static class DBInit
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var serviceScope = services.CreateScope();
        var context = serviceScope.ServiceProvider.GetRequiredService<SpillDbContext>();
        var logger = serviceScope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DBInit");

        await context.Database.MigrateAsync();

        if (!await context.Spill.AnyAsync(f => f.Module == 1))
        {
            context.Spill.AddRange(
                new FlashCard { Question = "What is the purpose of the wwwroot folder in an ASP.NET Core MVC project?", Answer = "It is the public folder used to store and serve static assets directly to the browser.", Module = 1 },
                new FlashCard { Question = "What is the default ASP.NET Core MVC routing pattern defined in Program.cs?", Answer = "{controller=Home}/{action=Index}/{id?} where id is an optional parameter.", Module = 1 },
                new FlashCard { Question = "What is the role of _Layout.cshtml in the Views/Shared folder?", Answer = "It acts as a global master layout template for .cshtml views, defining shared structures like the header, navigation bar, and footer", Module = 1 },
                new FlashCard { Question = "What is the purpose of _ViewStart.cshtml?", Answer = "It sets default layout configurations (such as Layout = \"_Layout\";) for views before individual .cshtml files are executed.", Module = 1 },
                new FlashCard { Question = "What function does Dependency Injection (DI) serve during the application building phase in Program.cs?", Answer = "It provides a way to inject dependencies into classes, making the code more modular and easier to test.", Module = 1 }
            );
            await context.SaveChangesAsync();
        }

        if (!await context.Spill.AnyAsync(f => f.Module == 2))
        {
            context.Spill.AddRange(
                new FlashCard { Question = "What is a dynamic web application?", Answer = "A web application where content can change based on data or user interaction.", Module = 2 },
                new FlashCard { Question = "What pattern separates an application into Model, View, and Controller?", Answer = "MVC (Model-View-Controller).", Module = 2 },
                new FlashCard { Question = "What is the role of the View in MVC", Answer = "The View is responsible for displaying the user interface.", Module = 2 },
                new FlashCard { Question = "What is ViewModel used for?", Answer = "A ViewModel is used to pass specifically prepared data from a controller to a view.", Module = 2 },
                new FlashCard { Question = "What is a partial view?", Answer = "A partial view is a reusable section of a view.", Module = 2 }
            );
            await context.SaveChangesAsync();
        }

        if (!await context.Quiz.AnyAsync(q => q.Module == 1))
        {
            context.Quiz.AddRange(
                new Quiz
                {
                    Question = "What is the main purpose of the wwwroot folder in an ASP.NET Core MVC project?",
                    Answer = "To store static assets that can be served directly to the browser.",
                    Alternative1 = "To store database migration files.",
                    Alternative2 = "To define controller routes.",
                    Alternative3 = "To hold Razor view models.",
                    Module = 1
                },
                new Quiz
                {
                    Question = "What does builder.Services.AddControllersWithViews() do?",
                    Answer = "Registers the services needed for MVC controllers and views in the dependency injection container.",
                    Alternative1 = "Starts listening for incoming HTTP requests.",
                    Alternative2 = "Creates the application's database tables.",
                    Alternative3 = "Redirects all HTTP requests to HTTPS.",
                    Module = 1
                },
                new Quiz
                {
                    Question = "In the default MVC route, what does {id?} indicate?",
                    Answer = "The id route parameter is optional.",
                    Alternative1 = "The id must always be a number.",
                    Alternative2 = "The id is the default controller name.",
                    Alternative3 = "The id is required only for the Home controller.",
                    Module = 1
                },
                new Quiz
                {
                    Question = "How do middleware components process an HTTP request?",
                    Answer = "The request passes through middleware in the order they are declared, and the response travels back in reverse order.",
                    Alternative1 = "The request passes through middleware in reverse declaration order, and the response follows the same order.",
                    Alternative2 = "All middleware run at the same time, independently.",
                    Alternative3 = "Only endpoint middleware runs; other middleware are skipped.",
                    Module = 1
                },
                new Quiz
                {
                    Question = "What is the role of _Layout.cshtml in an MVC project?",
                    Answer = "It provides a shared template for views, such as common navigation and footer content.",
                    Alternative1 = "It defines the database schema for the application.",
                    Alternative2 = "It handles incoming requests before routing.",
                    Alternative3 = "It stores client-side JavaScript logic.",
                    Module = 1
                }
            );
            await context.SaveChangesAsync();
        }

        if (!await context.Quiz.AnyAsync(q => q.Module == 2))
        {
            context.Quiz.AddRange(
                new Quiz
                {
                    Question = "What is a dynamic web application?",
                    Answer = "A web application where content can change based on data or user interaction.",
                    Alternative1 = "A web application that always displays the same content.",
                    Alternative2 = "A website that only contains CSS files.",
                    Alternative3 = "A website that cannot communicate with a database.",
                    Module = 2
                },
                new Quiz
                {
                    Question = "What does MVC stand for?",
                    Answer = "Model-View-Controller.",
                    Alternative1 = "Module-View-Component.",
                    Alternative2 = "Model-Variable-Controller.",
                    Alternative3 = "Module-Variable-Component.",
                    Module = 2
                },
                new Quiz
                {
                    Question = "What is the role of the View in MVC?",
                    Answer = "To display the user interface.",
                    Alternative1 = "To manage and store application data.",
                    Alternative2 = "To handle requests and control application flow.",
                    Alternative3 = "To configure the application's database.",
                    Module = 2
                },
                new Quiz
                {
                    Question = "What is a ViewModel used for?",
                    Answer = "To pass specifically prepared data from a controller to a view.",
                    Alternative1 = "To store static files such as CSS and JavaScript.",
                    Alternative2 = "To define the application's database connection.",
                    Alternative3 = "To configure routing between controllers.",
                    Module = 2
                },
                new Quiz
                {
                    Question = "What is a partial view?",
                    Answer = "A reusable section of a view.",
                    Alternative1 = "A controller that only handles part of a request.",
                    Alternative2 = "A database model containing optional properties.",
                    Alternative3 = "A CSS file used by only one page.",
                    Module = 2
                }
            );
            await context.SaveChangesAsync();
        }

        if (!await context.FillInBlanks.AnyAsync(f => f.Module == 1))
        {
            context.FillInBlanks.AddRange(
                new FillInBlank { Question = "The ____ folder in an ASP.NET Core MVC project is used to store and serve static asset directly to the browser.", Answer = "wwwroot", Alternative1 = "Views", Alternative2 = "Controllers", Alternative3 = "Models", Module = 1 },
                new FillInBlank { Question = "The ____ file in the Views/Shared folder acts as a global master layout template for views.", Answer = "_Layout.cshtml", Alternative1 = "_ViewStart.cshtml", Alternative2 = "_ViewImports.cshtml", Alternative3 = "Program.cs", Module = 1 },
                new FillInBlank { Question = "The ____ file sets the default layout configuration for views.", Answer = "_ViewStart.cshtml", Alternative1 = "_Layout.cshtml", Alternative2 = "_ViewImports.cshtml", Alternative3 = "Program.cs", Module = 1 },
                new FillInBlank { Question = "ASP.NET Core uses Dependency ____ to provide dependencies to classes.", Answer = "Injection", Alternative1 = "Routing", Alternative2 = "Configuration", Alternative3 = "Validation", Module = 1 },
                new FillInBlank { Question = "In the default MVC route, {id?} means that the id parameter is ____.", Answer = "optional", Alternative1 = "required", Alternative2 = "default", Alternative3 = "static", Module = 1 }
            );
            await context.SaveChangesAsync();
        }

        if (!await context.FillInBlanks.AnyAsync(f => f.Module == 2))
        {
            context.FillInBlanks.AddRange(
                new FillInBlank { Question = "A web application where the content can change based on data or user interaction is called a ____ web application.", Answer = "dynamic", Alternative1 = "static", Alternative2 = "local", Alternative3 = "fixed", Module = 2 },
                new FillInBlank { Question = "The ____ pattern separates an application into Model, View, and Controller.", Answer = "MVC", Alternative1 = "API", Alternative2 = "HTTP", Alternative3 = "HTML", Module = 2 },
                new FillInBlank { Question = "In MVC, the ____ is responsible for displaying the user interface.", Answer = "View", Alternative1 = "Model", Alternative2 = "Controller", Alternative3 = "Database", Module = 2 },
                new FillInBlank { Question = "A ____ is used to pass specifically prepared data from a controller to a view.", Answer = "ViewModel", Alternative1 = "Controller", Alternative2 = "Partial View", Alternative3 = "Layout", Module = 2 },
                new FillInBlank { Question = "A reusable section of a view is called a ____ view.", Answer = "partial", Alternative1 = "dynamic", Alternative2 = "layout", Alternative3 = "controller", Module = 2 }
            );
            await context.SaveChangesAsync();
        }

        if (!await context.SortMatches.AnyAsync(s => s.Module == 1))
        {
            context.SortMatches.AddRange(
                new SortMatch { Term = "HTML", Definition = "Used to structure content on web pages.", Module = 1 },
                new SortMatch { Term = "CSS", Definition = "Used to style and design web pages.", Module = 1 },
                new SortMatch { Term = "MVC", Definition = "A pattern that separates an application into Model, View and Controller.", Module = 1 }
            );
            await context.SaveChangesAsync();
        }

        // Learning materials for module 1 (links to course pages on canvas)
        if (!await context.Materials.AnyAsync(m => m.Module == 1))
        {
            context.Materials.AddRange(
                new Material { Module = 1, Order = 1, Type = MaterialType.Lecture, Title = "Introduction (Quiz)", Url = "https://oslomet.instructure.com/courses/34659/pages/lecture-introduction-quiz?module_item_id=933246" },
                new Material { Module = 1, Order = 2, Type = MaterialType.Demo, Title = "Installation of software", Url = "https://oslomet.instructure.com/courses/34659/pages/demo-installation-of-software?module_item_id=933247" },
                new Material { Module = 1, Order = 3, Type = MaterialType.Demo, Title = "Hello world, the first program", Url = "https://oslomet.instructure.com/courses/34659/pages/demo-hello-world-the-first-program?module_item_id=933248" },
                new Material { Module = 1, Order = 4, Type = MaterialType.Demo, Title = "Your first MVC application", Url = "https://oslomet.instructure.com/courses/34659/pages/demo-your-first-mvc-application?module_item_id=933249" },
                new Material { Module = 1, Order = 5, Type = MaterialType.Reading, Title = "First MVC Application Explained", Url = "https://oslomet.instructure.com/courses/34659/pages/reading-first-mvc-application-explained?module_item_id=933250" },
                new Material { Module = 1, Order = 6, Type = MaterialType.Reading, Title = "Hello World project explained", Url = "https://oslomet.instructure.com/courses/34659/pages/reading-hello-world-project-explained?module_item_id=933251" },
                new Material { Module = 1, Order = 7, Type = MaterialType.Reading, Title = "Introduction to GitHub (for collaboration and version control)", Url = "https://oslomet.instructure.com/courses/34659/pages/reading-introduction-to-github-for-collaboration-and-version-control?module_item_id=933252" },
                new Material { Module = 1, Order = 8, Type = MaterialType.Info, Title = "How to learn the course", Url = "https://oslomet.instructure.com/courses/34659/pages/info-how-to-learn-the-course?module_item_id=933253" }
            );
            await context.SaveChangesAsync();
        }




// Learning materials for module 2: Model-View-Controller (MVC)
if (!await context.Materials.AnyAsync(m => m.Module == 2))
{
    context.Materials.AddRange(
        new Material
        {
            Module = 2,
            Order = 1,
            Type = MaterialType.Lecture,
            Title = "Overview of MVC",
            Url = "https://oslomet.instructure.com/courses/34659/modules/items/933254"
        },
        new Material
        {
            Module = 2,
            Order = 2,
            Type = MaterialType.Demo,
            Title = "Shop MVC",
            Url = "https://oslomet.instructure.com/courses/34659/modules/items/933255"
        },
        new Material
        {
            Module = 2,
            Order = 3,
            Type = MaterialType.Demo,
            Title = "Debugging",
            Url = "https://oslomet.instructure.com/courses/34659/modules/items/933257"
        },
        new Material
        {
            Module = 2,
            Order = 4,
            Type = MaterialType.Demo,
            Title = "HomeView, Navigation and Routing",
            Url = "https://oslomet.instructure.com/courses/34659/modules/items/933256"
        }
    );

    await context.SaveChangesAsync();
        }

        // Learning materials for module 3: Model-View-Controller continued
        if (!await context.Materials.AnyAsync(m => m.Module == 3))
        {
            context.Materials.AddRange(
                new Material
                {
                    Module = 3,
                    Order = 1,
                    Type = MaterialType.Demo,
                    Title = "Dynamic Content, Client-Side Files",
                    Url = "https://oslomet.instructure.com/courses/34659/modules/items/933258"
                },
                new Material
                {
                    Module = 3,
                    Order = 2,
                    Type = MaterialType.Demo,
                    Title = "Dynamic Views, View Model, Partial View",
                    Url = "https://oslomet.instructure.com/courses/34659/modules/items/933259"
                },
                new Material
                {
                    Module = 3,
                    Order = 3,
                    Type = MaterialType.Lecture,
                    Title = "Summary Lecture: MVC (Quiz)",
                    Url = "https://oslomet.instructure.com/courses/34659/modules/items/933260"
                },
                new Material
                {
                    Module = 3,
                    Order = 4,
                    Type = MaterialType.Reading,
                    Title = "Reference Answers MVC",
                    Url = "https://oslomet.instructure.com/courses/34659/modules/items/933261"
                }
            );

            await context.SaveChangesAsync();
        }




        // Tags (many-to-many with Quiz). Each starter tag is linked to the quiz questions whose text matches one of its keywords.
        if (!await context.Tags.AnyAsync())
        {
            var tagKeywords = new Dictionary<string, string[]>
            {
                ["Project structure"] = ["wwwroot", "Program.cs", "AddControllersWithViews"],
                ["Routing"] = ["route", "{id?}"],
                ["Middleware"] = ["middleware"],
                ["Views"] = ["View", "_Layout", "partial"],
                ["MVC basics"] = ["MVC", "dynamic web application", "ViewModel"],
                ["Dependency injection"] = ["dependency injection", "AddControllersWithViews"]
            };

            var quizzes = await context.Quiz.ToListAsync();
            foreach (var (name, keywords) in tagKeywords)
            {
                var tag = new Tag { Name = name };
                tag.Quizzes.AddRange(quizzes.Where(quiz =>
                    keywords.Any(keyword =>
                        quiz.Question.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                        quiz.Answer.Contains(keyword, StringComparison.OrdinalIgnoreCase))));
                context.Tags.Add(tag);
            }
            await context.SaveChangesAsync();
        }

        logger.LogInformation("Game database is migrated and seeded.");
    }
}
