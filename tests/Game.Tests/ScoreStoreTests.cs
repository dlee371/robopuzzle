using Game.Web.Session;
using Microsoft.JSInterop;

namespace Game.Tests;

public class ScoreStoreTests
{
    /// <summary>Stands in for the browser's storage.</summary>
    private sealed class FakeBrowser(string? saved = null, bool blocked = false) : IJSRuntime
    {
        public string? Saved { get; private set; } = saved;

        public ValueTask<T> InvokeAsync<T>(string identifier, object?[]? args)
        {
            if (blocked) throw new JSException("Storage is blocked.");
            if (identifier == "localStorage.setItem") Saved = (string)args![1]!;
            return ValueTask.FromResult(identifier == "localStorage.getItem" ? (T)(object)Saved! : default!);
        }

        public ValueTask<T> InvokeAsync<T>(string identifier, CancellationToken token, object?[]? args) =>
            InvokeAsync<T>(identifier, args);
    }

    [Fact]
    public async Task Only_a_faster_time_replaces_the_best()
    {
        var scores = new ScoreStore(new BrowserStorage(new FakeBrowser()));
        Assert.True(await scores.RecordAsync(1, 20));
        Assert.False(await scores.RecordAsync(1, 20));
        Assert.False(await scores.RecordAsync(1, 25));
        Assert.Equal(20, scores.BestFor(1));
        Assert.True(await scores.RecordAsync(1, 17));
        Assert.Equal(17, scores.BestFor(1));
        Assert.Null(scores.BestFor(2));
    }

    [Fact]
    public async Task Scores_survive_a_new_visit()
    {
        var browser = new FakeBrowser();
        await new ScoreStore(new BrowserStorage(browser)).RecordAsync(3, 33);

        var nextVisit = new ScoreStore(new BrowserStorage(browser));
        await nextVisit.LoadAsync();
        Assert.Equal(33, nextVisit.BestFor(3));
    }

    [Fact]
    public async Task Blocked_storage_still_keeps_scores_for_this_visit()
    {
        var scores = new ScoreStore(new BrowserStorage(new FakeBrowser(blocked: true)));
        await scores.LoadAsync();
        Assert.True(await scores.RecordAsync(1, 17));
        Assert.Equal(17, scores.BestFor(1));
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("null")]
    [InlineData("""{"1":-5}""")]
    [InlineData("""{"one":"two"}""")]
    public async Task Damaged_data_is_ignored(string saved)
    {
        var scores = new ScoreStore(new BrowserStorage(new FakeBrowser(saved)));
        await scores.LoadAsync();
        Assert.Null(scores.BestFor(1));
    }
}
