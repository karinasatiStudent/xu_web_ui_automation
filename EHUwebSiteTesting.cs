using Xunit;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System.ComponentModel;

[assembly: CollectionBehavior(CollectionBehavior.CollectionPerClass, MaxParallelThreads = 4)]
public class EHUwebSiteTesting : IDisposable
{
    private IWebDriver driver;
    private string baseUrl = "https://en.ehuniversity.lt/";

    public EHUwebSiteTesting()
    {
        var options = new ChromeOptions();
        options.AddArgument("--start-maximized");
        driver = new ChromeDriver(options);
    }

    public void Dispose()
    {
        driver.Quit();
    }

    [Fact, Category("Navigation")]
    public void Navigation()
    {
        driver.Navigate().GoToUrl(baseUrl);
        IWebElement aboutLink = driver.FindElement(By.LinkText("About"));
        aboutLink.Click();

        Assert.Equal("https://en.ehuniversity.lt/about/", driver.Url);
        Assert.Equal("About", driver.Title);
        Assert.Equal("Home", driver.FindElement(By.XPath("//*[@class='subheader__breadcrumbs']/li/a")).Text);

        driver.Quit();
    }

    [Theory]
    [InlineData("study programs", "/?s=study+programs", "Search Results study programs")]
    public void Search(string key, string urlParams, string pageTitle)
    {
        driver.Navigate().GoToUrl(baseUrl);
        IWebElement searchMagnifier = driver.FindElement(By.CssSelector(".header-search"));
        searchMagnifier.Click();

        IWebElement searchBox = driver.FindElement(By.Name("s"));
        searchBox.SendKeys(key);
        searchBox.Submit();

        Assert.Contains(urlParams, driver.Url);
        Assert.Equal(pageTitle, driver.Title);

        string searchResultsText = driver.FindElement(By.XPath("//*[@class='content search-results']")).Text;
        Assert.Matches(@"([Ss]tudy|[Pp]rograms*)", searchResultsText);
        driver.Quit();
    }

    [Fact, Category("Language")]
    public void LanguageChange()
    {
        driver.Navigate().GoToUrl(baseUrl);
        IWebElement langSwitch = driver.FindElement(By.XPath("//*[@class='language-switcher']/li/a"));
        langSwitch.Click();

        IWebElement ltLang = driver.FindElement(By.XPath("//a[text()='lt']"));
        ltLang.Click();

        Assert.Equal("https://lt.ehuniversity.lt/", driver.Url);

        string? language = driver.FindElement(By.TagName("html")).GetAttribute("lang");
        Assert.Equal("lt-LT", language);
    }

    [Fact, Category("Contact Form")]
    public void ContactUs()
    {
        driver.Navigate().GoToUrl("https://en.ehuniversity.lt/research/projects/contact-us/");
        IWebElement email = driver.FindElement(By.XPath("//strong[text()='E-mail']/following-sibling::a"));
        IWebElement ltPhone = driver.FindElement(By.XPath("//li[strong[text()='Phone']]"));
        IWebElement byPhone = driver.FindElement(By.XPath("//li[strong[text()='Phone (BY']]"));
        IWebElement socialFacebook = driver.FindElement(By.CssSelector("[href*='https://www.facebook.com/groups/434978221124539/']"));
        IWebElement socialTg = driver.FindElement(By.CssSelector("[href*='https://t.me/skaryna_cultural_route']"));
        IWebElement socialVK = driver.FindElement(By.CssSelector("[href*='https://vk.com/public203605228']"));

        Assert.Equal("franciskscarynacr@gmail.com", email.Text);
        Assert.Contains(ltPhone.Text, "+370 68 771365");
        Assert.Contains(byPhone.Text, "+375 29 5781488");
        Assert.Equal("Facebook", socialFacebook.Text);
        Assert.Equal("Telegram", socialTg.Text);
        Assert.Equal("VK", socialVK.Text);
    }
}


