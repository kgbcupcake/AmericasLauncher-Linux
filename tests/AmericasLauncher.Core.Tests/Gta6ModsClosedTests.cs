// SPDX-License-Identifier: GPL-2.0-only
using System.Net;
using System.Net.Http;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>
/// GTA6 Mods closed its catalog to apps (401 "Accès réservé"): the launcher says so instead of "did not respond", and
/// does not ask again and again for what it is refused.
/// </summary>
public sealed class Gta6ModsClosedTests
{
    private sealed class Refusing(HttpStatusCode status) : HttpMessageHandler
    {
        public int Requests;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        {
            Interlocked.Increment(ref Requests);
            return Task.FromResult(new HttpResponseMessage(status)
            {
                Content = new StringContent("""{"code":"rest_forbidden","message":"Accès réservé.","data":{"status":401}}"""),
            });
        }
    }

    [Theory]
    [InlineData(HttpStatusCode.Unauthorized)]
    [InlineData(HttpStatusCode.Forbidden)]
    public async Task A_refused_catalog_is_reported_as_closed_after_one_request(HttpStatusCode status)
    {
        var site = new Refusing(status);
        var catalog = new Gta6ModsCatalog(new HttpClient(site));
        await Assert.ThrowsAsync<Gta6ModsClosedException>(() => catalog.FetchSnapshotAsync(null, CancellationToken.None));
        Assert.Equal(1, site.Requests);
    }

    [Fact]
    public async Task A_site_that_is_down_is_still_tried_again()
    {
        var site = new Refusing(HttpStatusCode.BadGateway);
        var catalog = new Gta6ModsCatalog(new HttpClient(site));
        var error = await Assert.ThrowsAnyAsync<HttpRequestException>(() => catalog.FetchSnapshotAsync(null, CancellationToken.None));
        Assert.IsNotType<Gta6ModsClosedException>(error);
        Assert.Equal(3, site.Requests);
    }
}
