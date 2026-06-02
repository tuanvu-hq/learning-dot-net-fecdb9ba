using ContractsManager.IntegrationTest.Factory;
using Fizzler.Systems.HtmlAgilityPack;
using FluentAssertions;
using HtmlAgilityPack;
using Xunit.Abstractions;

namespace ContractsManager.IntegrationTest;

public class PersonControllerIntegrationTest(CustomWebApplicationFactory factory, ITestOutputHelper output) : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    #region Index

    [Fact]
    public async Task Index_Ok()
    {
        HttpResponseMessage response = await _client.GetAsync("/Person/Index");
        HtmlDocument html = new();
        string body = await response.Content.ReadAsStringAsync();

        html.LoadHtml(body);

        var document = html.DocumentNode;
        output.WriteLine(body);

        var table = document.QuerySelector("table");

        table.Should().NotBeNull();

        var headers = document
            .QuerySelectorAll("thead th")
            .Select(th => th.InnerText.Trim())
            .ToList();

        headers.Should().Contain(["Name", "Email", "Date of Birth", "Age", "Gender", "Country", "Address", "Newsletter", "Actions"]);

        var tbody = document.QuerySelector("tbody");

        tbody.Should().NotBeNull();
    }

    #endregion
}