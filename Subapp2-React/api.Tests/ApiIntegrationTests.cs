using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace QuizCraft.Api.Tests;

[Collection(ApiCollection.Name)]
public sealed class ApiIntegrationTests
{
    private readonly TestApiFactory _factory;
    private readonly HttpClient _client;

    public ApiIntegrationTests(TestApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Admin_can_create_read_update_and_delete_each_content_resource()
    {
        var adminToken = await LoginAsync(_factory.AdminUserName, _factory.AdminPassword);
        var tagResponse = await SendJsonAsync(HttpMethod.Post, "/api/tags",
            new { name = $"tag-{Guid.NewGuid().ToString("N")[..12]}" }, adminToken);
        Assert.Equal(HttpStatusCode.Created, tagResponse.StatusCode);
        using var tagBody = await JsonDocument.ParseAsync(await tagResponse.Content.ReadAsStreamAsync());
        var tagId = tagBody.RootElement.GetProperty("id").GetInt32();
        var tagRead = await SendAsync(HttpMethod.Get, $"/api/tags/{tagId}", adminToken);
        Assert.Equal(HttpStatusCode.OK, tagRead.StatusCode);
        tagRead.Dispose();

        var resources = new (string Route, object Create, object Update, string DisplayField, string UpdatedValue)[]
        {
            ("flashcards",
                new { module = 1, question = "What verifies a flashcard CRUD operation?", answer = "An API request" },
                new { module = 2, question = "Updated flashcard CRUD question?", answer = "Updated API response" },
                "question", "Updated flashcard CRUD question?"),
            ("fillinblanks",
                new { module = 1, question = "A CRUD test sends a ____ request.", answer = "valid", alternative1 = "wrong", alternative2 = "unused", alternative3 = "other" },
                new { module = 2, question = "A CRUD test checks the ____ response.", answer = "updated", alternative1 = "wrong", alternative2 = "unused", alternative3 = "other" },
                "question", "A CRUD test checks the ____ response."),
            ("sortmatches",
                new { module = 1, term = "CRUD integration", definition = "Verify create, read, update, and delete." },
                new { module = 2, term = "Updated integration", definition = "Updated API resource definition." },
                "term", "Updated integration"),
            ("materials",
                new { module = 12, order = 71, title = "API CRUD material", type = "Reading", url = "https://example.test/api-crud", description = "Created by integration test." },
                new { module = 13, order = 72, title = "Updated API CRUD material", type = "Demo", url = "https://example.test/api-crud-updated", description = "Updated by integration test." },
                "title", "Updated API CRUD material"),
            ("quizzes",
                new { module = 1, question = "Which operation checks API CRUD?", answer = "Read", alternative1 = "Build", alternative2 = "Lint", alternative3 = "Deploy", tagIds = new[] { tagId } },
                new { module = 2, question = "Which operation checks updated CRUD?", answer = "Update", alternative1 = "Build", alternative2 = "Lint", alternative3 = "Deploy", tagIds = new[] { tagId } },
                "question", "Which operation checks updated CRUD?")
        };

        foreach (var resource in resources)
        {
            var createResponse = await SendJsonAsync(HttpMethod.Post, $"/api/{resource.Route}", resource.Create, adminToken);
            Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
            using var createdBody = await JsonDocument.ParseAsync(await createResponse.Content.ReadAsStreamAsync());
            var id = createdBody.RootElement.GetProperty("id").GetInt32();

            var listResponse = await SendAsync(HttpMethod.Get, $"/api/{resource.Route}", adminToken);
            Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);
            using var listBody = await JsonDocument.ParseAsync(await listResponse.Content.ReadAsStreamAsync());
            Assert.Contains(listBody.RootElement.EnumerateArray(),
                item => item.GetProperty("id").GetInt32() == id);

            var updateResponse = await SendJsonAsync(HttpMethod.Put, $"/api/{resource.Route}/{id}", resource.Update, adminToken);
            Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);

            var readResponse = await SendAsync(HttpMethod.Get, $"/api/{resource.Route}/{id}", adminToken);
            Assert.Equal(HttpStatusCode.OK, readResponse.StatusCode);
            using var readBody = await JsonDocument.ParseAsync(await readResponse.Content.ReadAsStreamAsync());
            Assert.Equal(resource.UpdatedValue, readBody.RootElement.GetProperty(resource.DisplayField).GetString());

            var deleteResponse = await SendAsync(HttpMethod.Delete, $"/api/{resource.Route}/{id}", adminToken);
            Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
            var missingResponse = await SendAsync(HttpMethod.Get, $"/api/{resource.Route}/{id}", adminToken);
            Assert.Equal(HttpStatusCode.NotFound, missingResponse.StatusCode);
        }

        var tagUpdate = await SendJsonAsync(HttpMethod.Put, $"/api/tags/{tagId}",
            new { name = $"updated-{Guid.NewGuid().ToString("N")[..12]}" }, adminToken);
        Assert.Equal(HttpStatusCode.NoContent, tagUpdate.StatusCode);
        var tagDelete = await SendAsync(HttpMethod.Delete, $"/api/tags/{tagId}", adminToken);
        Assert.Equal(HttpStatusCode.NoContent, tagDelete.StatusCode);
        var missingTag = await SendAsync(HttpMethod.Get, $"/api/tags/{tagId}", adminToken);
        Assert.Equal(HttpStatusCode.NotFound, missingTag.StatusCode);
    }

    [Fact]
    public async Task Materials_search_combines_module_text_and_type()
    {
        var adminToken = await LoginAsync(_factory.AdminUserName, _factory.AdminPassword);
        var marker = $"Filter{Guid.NewGuid():N}";
        var materials = new[]
        {
            new { module = 12, order = 73, title = $"{marker} Alpha", type = "Reading", url = "https://example.test/filter-a", description = "filter test" },
            new { module = 12, order = 74, title = "Reading resource", type = "Reading", url = "https://example.test/filter-b", description = $"{marker} in description" },
            new { module = 12, order = 75, title = $"{marker} Beta", type = "Demo", url = "https://example.test/filter-c", description = "filter test" },
            new { module = 13, order = 76, title = $"{marker} Gamma", type = "Reading", url = "https://example.test/filter-d", description = "filter test" }
        };

        foreach (var material in materials)
        {
            var response = await SendJsonAsync(HttpMethod.Post, "/api/materials", material, adminToken);
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        var combined = await GetJsonAsync(
            $"/api/materials?module=12&search={Uri.EscapeDataString(marker)}&type=Reading");
        Assert.Equal(2, combined.RootElement.GetArrayLength());
        Assert.All(combined.RootElement.EnumerateArray(), item =>
        {
            Assert.Equal(12, item.GetProperty("module").GetInt32());
            Assert.Equal("Reading", item.GetProperty("type").GetString());
        });
        combined.Dispose();

        using var wrongType = await GetJsonAsync(
            $"/api/materials?module=12&search={Uri.EscapeDataString(marker)}&type=Demo");
        Assert.Single(wrongType.RootElement.EnumerateArray());

        using var wrongModule = await GetJsonAsync(
            $"/api/materials?module=13&search={Uri.EscapeDataString(marker)}&type=Demo");
        Assert.Empty(wrongModule.RootElement.EnumerateArray());

        using var textInDescription = await GetJsonAsync(
            $"/api/materials?module=12&search={Uri.EscapeDataString(marker)}&type=Reading");
        Assert.Contains(textInDescription.RootElement.EnumerateArray(),
            item => item.GetProperty("title").GetString() == "Reading resource");
    }

    [Fact]
    public async Task Registration_login_roles_and_admin_access_are_enforced()
    {
        var guestDenied = await SendJsonAsync(HttpMethod.Post, "/api/materials",
            new { }, token: null);
        Assert.Equal(HttpStatusCode.Unauthorized, guestDenied.StatusCode);

        var userName = $"player-{Guid.NewGuid().ToString("N")[..12]}";
        var email = $"{Guid.NewGuid():N}@example.test";
        var password = $"Player{Guid.NewGuid():N}a1";
        var registration = await SendJsonAsync(HttpMethod.Post, "/api/auth/register",
            new { userName, email, password, confirmPassword = password }, token: null);
        Assert.Equal(HttpStatusCode.OK, registration.StatusCode);
        using var registrationBody = await JsonDocument.ParseAsync(await registration.Content.ReadAsStreamAsync());
        var registrationUser = registrationBody.RootElement.GetProperty("user");
        Assert.Contains("User", registrationUser.GetProperty("roles").EnumerateArray().Select(role => role.GetString()));
        Assert.DoesNotContain("Admin", registrationUser.GetProperty("roles").EnumerateArray().Select(role => role.GetString()));

        var userToken = await LoginAsync(email, password);
        var meResponse = await SendAsync(HttpMethod.Get, "/api/auth/me", userToken);
        Assert.Equal(HttpStatusCode.OK, meResponse.StatusCode);

        foreach (var resource in new[] { "quizzes", "flashcards", "fillinblanks", "sortmatches", "materials", "tags" })
        {
            foreach (var (method, path) in new[]
            {
                (HttpMethod.Post, $"/api/{resource}"),
                (HttpMethod.Put, $"/api/{resource}/1"),
                (HttpMethod.Delete, $"/api/{resource}/1")
            })
            {
                var guestWrite = method == HttpMethod.Delete
                    ? await SendAsync(method, path)
                    : await SendJsonAsync(method, path, new { }, token: null);
                Assert.Equal(HttpStatusCode.Unauthorized, guestWrite.StatusCode);
                guestWrite.Dispose();

                var userWrite = method == HttpMethod.Delete
                    ? await SendAsync(method, path, userToken)
                    : await SendJsonAsync(method, path, new { }, userToken);
                Assert.Equal(HttpStatusCode.Forbidden, userWrite.StatusCode);
                userWrite.Dispose();
            }
        }

        var userAdminRead = await SendAsync(HttpMethod.Get, "/api/quizzes", userToken);
        Assert.Equal(HttpStatusCode.Forbidden, userAdminRead.StatusCode);

        var adminToken = await LoginAsync(_factory.AdminUserName, _factory.AdminPassword);
        var adminRead = await SendAsync(HttpMethod.Get, "/api/quizzes", adminToken);
        Assert.Equal(HttpStatusCode.OK, adminRead.StatusCode);
    }

    [Fact]
    public async Task Game_rounds_allow_guests_all_modules_but_enforce_unlocks_for_signed_in_users()
    {
        var userName = $"player-{Guid.NewGuid().ToString("N")[..12]}";
        var email = $"{Guid.NewGuid():N}@example.test";
        var password = $"Player{Guid.NewGuid():N}a1";
        var registration = await SendJsonAsync(HttpMethod.Post, "/api/auth/register",
            new { userName, email, password, confirmPassword = password }, token: null);
        Assert.Equal(HttpStatusCode.OK, registration.StatusCode);
        var userToken = await LoginAsync(email, password);

        var playRoutes = new[]
        {
            "/api/quizzes/play",
            "/api/flashcards/play",
            "/api/fillinblanks/play",
            "/api/sortmatches/play",
        };

        foreach (var route in playRoutes)
        {
            using var guestModuleOne = await SendAsync(HttpMethod.Get, $"{route}?module=1");
            Assert.Equal(HttpStatusCode.OK, guestModuleOne.StatusCode);

            using var guestModuleTwo = await SendAsync(HttpMethod.Get, $"{route}?module=2");
            Assert.Equal(HttpStatusCode.OK, guestModuleTwo.StatusCode);

            using var userModuleOne = await SendAsync(HttpMethod.Get, $"{route}?module=1", userToken);
            Assert.Equal(HttpStatusCode.OK, userModuleOne.StatusCode);

            using var userLockedModule = await SendAsync(HttpMethod.Get, $"{route}?module=2", userToken);
            Assert.Equal(HttpStatusCode.Forbidden, userLockedModule.StatusCode);
        }

        using var moduleOneRound = await SendAsync(HttpMethod.Get, "/api/quizzes/play?module=1");
        using var moduleOneRoundBody = await JsonDocument.ParseAsync(await moduleOneRound.Content.ReadAsStreamAsync());
        var questionId = moduleOneRoundBody.RootElement.GetProperty("questions")[0].GetProperty("id").GetInt32();

        using var moduleTwoRound = await SendAsync(HttpMethod.Get, "/api/quizzes/play?module=2");
        using var moduleTwoRoundBody = await JsonDocument.ParseAsync(await moduleTwoRound.Content.ReadAsStreamAsync());
        var moduleTwoQuestionId = moduleTwoRoundBody.RootElement.GetProperty("questions")[0].GetProperty("id").GetInt32();

        using var guestModuleTwoSubmission = await SendJsonAsync(HttpMethod.Post, "/api/quizzes/submit",
            new { module = 2, answers = new[] { new { questionId = moduleTwoQuestionId, answer = "not the answer" } } }, token: null);
        Assert.Equal(HttpStatusCode.OK, guestModuleTwoSubmission.StatusCode);
        using var guestModuleTwoResult = await JsonDocument.ParseAsync(await guestModuleTwoSubmission.Content.ReadAsStreamAsync());
        Assert.False(guestModuleTwoResult.RootElement.GetProperty("saved").GetBoolean());

        using var userLockedSubmission = await SendJsonAsync(HttpMethod.Post, "/api/quizzes/submit",
            new { module = 2, answers = new[] { new { questionId = moduleTwoQuestionId, answer = "answer" } } }, userToken);
        Assert.Equal(HttpStatusCode.Forbidden, userLockedSubmission.StatusCode);

        using var guestModuleOneSubmission = await SendJsonAsync(HttpMethod.Post, "/api/quizzes/submit",
            new { module = 1, answers = new[] { new { questionId, answer = "not the answer" } } }, token: null);
        Assert.Equal(HttpStatusCode.OK, guestModuleOneSubmission.StatusCode);
        using var guestResult = await JsonDocument.ParseAsync(await guestModuleOneSubmission.Content.ReadAsStreamAsync());
        Assert.False(guestResult.RootElement.GetProperty("saved").GetBoolean());
    }

    [Fact]
    public async Task Concurrent_first_passing_attempts_award_points_only_once()
    {
        var adminToken = await LoginAsync(_factory.AdminUserName, _factory.AdminPassword);
        using var quizResponse = await SendAsync(HttpMethod.Get, "/api/quizzes?module=1", adminToken);
        Assert.Equal(HttpStatusCode.OK, quizResponse.StatusCode);
        using var quizzes = await JsonDocument.ParseAsync(await quizResponse.Content.ReadAsStreamAsync());
        var question = quizzes.RootElement.EnumerateArray().First();
        var questionId = question.GetProperty("id").GetInt32();
        var answer = question.GetProperty("answer").GetString()
            ?? throw new InvalidOperationException("The seeded quiz did not have an answer.");

        var userName = $"player-{Guid.NewGuid().ToString("N")[..12]}";
        var email = $"{Guid.NewGuid():N}@example.test";
        var password = $"Player{Guid.NewGuid():N}a1";
        var registration = await SendJsonAsync(HttpMethod.Post, "/api/auth/register",
            new { userName, email, password, confirmPassword = password }, token: null);
        Assert.Equal(HttpStatusCode.OK, registration.StatusCode);
        var userToken = await LoginAsync(email, password);

        async Task<int> SubmitPassingAttemptAsync()
        {
            using var response = await SendJsonAsync(HttpMethod.Post, "/api/quizzes/submit",
                new { module = 1, answers = new[] { new { questionId, answer } } }, userToken);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            using var body = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
            return body.RootElement.GetProperty("pointsAwarded").GetInt32();
        }

        var pointsAwarded = await Task.WhenAll(
            Enumerable.Range(0, 8).Select(_ => SubmitPassingAttemptAsync()));

        Assert.Single(pointsAwarded, points => points > 0);
    }

    [Fact]
    public async Task API_rejects_invalid_material_and_fill_in_blank_data()
    {
        var adminToken = await LoginAsync(_factory.AdminUserName, _factory.AdminPassword);
        var invalidMaterial = await SendJsonAsync(HttpMethod.Post, "/api/materials",
            new { module = 14, order = 1, title = "Invalid module", type = "Reading", url = "https://example.test/invalid" },
            adminToken);
        Assert.Equal(HttpStatusCode.BadRequest, invalidMaterial.StatusCode);

        var invalidMaterialUpdate = await SendJsonAsync(HttpMethod.Put, "/api/materials/1",
            new { module = 1, order = 1, title = "Invalid URL", type = "Reading", url = "not-a-url" },
            adminToken);
        Assert.Equal(HttpStatusCode.BadRequest, invalidMaterialUpdate.StatusCode);

        var invalidBlank = await SendJsonAsync(HttpMethod.Post, "/api/fillinblanks",
            new { module = 1, question = "Two ____ blanks ____.", answer = "one", alternative1 = "two", alternative2 = "three", alternative3 = "four" },
            adminToken);
        Assert.Equal(HttpStatusCode.BadRequest, invalidBlank.StatusCode);
    }

    [Fact]
    public async Task API_validates_registration_login_and_material_search_parameters()
    {
        var invalidRegistration = await SendJsonAsync(HttpMethod.Post, "/api/auth/register",
            new
            {
                userName = "ab",
                email = "not-an-email",
                password = "short",
                confirmPassword = "different"
            },
            token: null);
        Assert.Equal(HttpStatusCode.BadRequest, invalidRegistration.StatusCode);
        using (var body = await JsonDocument.ParseAsync(await invalidRegistration.Content.ReadAsStreamAsync()))
        {
            var errors = body.RootElement.GetProperty("errors");
            Assert.Contains(errors.EnumerateObject(), error =>
                string.Equals(error.Name, "userName", StringComparison.OrdinalIgnoreCase));
            Assert.Contains(errors.EnumerateObject(), error =>
                string.Equals(error.Name, "email", StringComparison.OrdinalIgnoreCase));
            Assert.Contains(errors.EnumerateObject(), error =>
                string.Equals(error.Name, "password", StringComparison.OrdinalIgnoreCase));
            Assert.Contains(errors.EnumerateObject(), error =>
                string.Equals(error.Name, "confirmPassword", StringComparison.OrdinalIgnoreCase));
        }

        var userName = $"duplicate-{Guid.NewGuid().ToString("N")[..12]}";
        var email = $"{Guid.NewGuid():N}@example.test";
        var password = $"Valid{Guid.NewGuid():N}a1";
        var registration = await SendJsonAsync(HttpMethod.Post, "/api/auth/register",
            new { userName, email, password, confirmPassword = password }, token: null);
        Assert.Equal(HttpStatusCode.OK, registration.StatusCode);

        var duplicateRegistration = await SendJsonAsync(HttpMethod.Post, "/api/auth/register",
            new { userName, email, password, confirmPassword = password }, token: null);
        Assert.Equal(HttpStatusCode.BadRequest, duplicateRegistration.StatusCode);

        var invalidLogin = await SendJsonAsync(HttpMethod.Post, "/api/auth/login",
            new { userName, password = "incorrect-password" }, token: null);
        Assert.Equal(HttpStatusCode.Unauthorized, invalidLogin.StatusCode);
        var missingLoginFields = await SendJsonAsync(HttpMethod.Post, "/api/auth/login",
            new { userName = "", password = "" }, token: null);
        Assert.Equal(HttpStatusCode.BadRequest, missingLoginFields.StatusCode);

        using var invalidModule = await _client.GetAsync("/api/materials?module=14");
        Assert.Equal(HttpStatusCode.BadRequest, invalidModule.StatusCode);
        using var invalidType = await _client.GetAsync("/api/materials?type=Unknown");
        Assert.Equal(HttpStatusCode.BadRequest, invalidType.StatusCode);
    }

    private async Task<string> LoginAsync(string userName, string password)
    {
        var response = await SendJsonAsync(HttpMethod.Post, "/api/auth/login",
            new { userName, password }, token: null);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var body = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        return body.RootElement.GetProperty("token").GetString()
            ?? throw new InvalidOperationException("The login response did not contain a token.");
    }

    private async Task<JsonDocument> GetJsonAsync(string path)
    {
        var response = await SendAsync(HttpMethod.Get, path);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
    }

    private Task<HttpResponseMessage> SendJsonAsync(
        HttpMethod method,
        string path,
        object body,
        string? token) =>
        SendRequestAsync(method, path, body, token);

    private Task<HttpResponseMessage> SendAsync(
        HttpMethod method,
        string path,
        string? token = null) =>
        SendRequestAsync(method, path, body: null, token: token);

    private async Task<HttpResponseMessage> SendRequestAsync(
        HttpMethod method,
        string path,
        object? body = null,
        string? token = null)
    {
        using var request = new HttpRequestMessage(method, path);
        if (body != null)
        {
            request.Content = JsonContent.Create(body);
        }
        if (token != null)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
        return await _client.SendAsync(request);
    }
}
