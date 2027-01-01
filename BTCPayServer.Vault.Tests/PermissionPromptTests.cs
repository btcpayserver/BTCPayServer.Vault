using System.Threading.Tasks;
using Xunit;

namespace BTCPayServer.Vault.Tests
{
    public class PermissionPromptTests
    {
        [Theory]
        [InlineData("https://other.example", "hwi")]
        [InlineData("https://wallet.example", "nfc")]
        public async Task CompetingRequestLeavesDisplayedPromptPending(string origin, string reason)
        {
            var model = new MainWindowViewModel();
            var displayed = new OriginReason("https://wallet.example", "hwi");
            var first = model.Authorize(displayed);
            var second = model.Authorize(new OriginReason(origin, reason));

            Assert.True(second.IsCompleted);
            Assert.False(await second);
            Assert.False(first.IsCompleted);
            Assert.Equal(displayed, model.OriginReason);
            model.Accept.Execute(null);
            Assert.True(await first);
            Assert.Equal(displayed, Assert.Single(model.AuthorizedOrigins));
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task MatchingRequestsShareOneDecision(bool accept)
        {
            var model = new MainWindowViewModel();
            var first = model.Authorize(new OriginReason("https://wallet.example", "hwi"));
            var second = model.Authorize(new OriginReason("https://wallet.example", "hwi"));
            (accept ? model.Accept : model.Reject).Execute(null);

            Assert.True(first.IsCompleted && second.IsCompleted);
            Assert.Equal(accept, await first);
            Assert.Equal(accept, await second);
            Assert.False(model.IsVisible);
        }
    }
}
