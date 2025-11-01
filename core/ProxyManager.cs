using System.Text.Json;
using Titanium.Web.Proxy;
using Titanium.Web.Proxy.EventArguments;
using Titanium.Web.Proxy.Models;

namespace VarChanger.Core;

public class ProxyManager
{
    private readonly ProxyServer server;
    private readonly Dictionary<string, string> gamedatafiles;
    private ExplicitProxyEndPoint? endpoint;
    private string? trackedexternalvarsurl;

    public int port { get; private set; } = 8888;
    public bool isunity { get; set; }

    public ProxyManager(Dictionary<string, string> gamedatafiles)
    {
        this.gamedatafiles = gamedatafiles;
        server = new ProxyServer();
        server.CertificateManager.EnsureRootCertificate();
        server.CertificateManager.TrustRootCertificate(true);
        server.CertificateManager.ClearRootCertificate();
    }

    public bool start()
    {
        try
        {
            endpoint = new ExplicitProxyEndPoint(System.Net.IPAddress.Any, port, true);
            server.AddEndPoint(endpoint);

            server.BeforeRequest += onrequest;
            server.BeforeResponse += onresponse;

            server.Start();

            if (endpoint != null && endpoint.Port > 0)
            {
                port = endpoint.Port;
                server.SetAsSystemHttpProxy(endpoint);
                server.SetAsSystemHttpsProxy(endpoint);
                return true;
            }

            return false;
        }
        catch
        {
            return false;
        }
    }

    public void stop()
    {
        try
        {
            server.BeforeRequest -= onrequest;
            server.BeforeResponse -= onresponse;
            server.Stop();
            server.DisableSystemHttpProxy();
            server.DisableSystemHttpsProxy();
        }
        catch
        {
        }
    }

    private async Task onrequest(object sender, SessionEventArgs e)
    {
        try
        {
            var uri = e.HttpClient.Request.RequestUri.AbsoluteUri;
            var path = e.HttpClient.Request.RequestUri.AbsolutePath;

            if (path.Contains("/gamedata/external_variables") ||
                (trackedexternalvarsurl != null && uri.Contains(extracthash(trackedexternalvarsurl))))
            {
                if (gamedatafiles.ContainsKey("external_variables"))
                {
                    var content = await File.ReadAllTextAsync(gamedatafiles["external_variables"]);
                    e.Ok(content, new Dictionary<string, HttpHeader>
                    {
                        { "Content-Type", new HttpHeader("Content-Type", "text/plain; charset=UTF-8") },
                        { "Cache-Control", new HttpHeader("Cache-Control", "no-store, no-cache, must-revalidate, max-age=0") }
                    });
                    return;
                }
            }

            if (path.Contains("/gamedata/furnidata") && gamedatafiles.ContainsKey("furnidata"))
            {
                var content = await File.ReadAllTextAsync(gamedatafiles["furnidata"]);
                e.Ok(content, new Dictionary<string, HttpHeader>
                {
                    { "Content-Type", new HttpHeader("Content-Type", "text/plain; charset=UTF-8") },
                    { "Cache-Control", new HttpHeader("Cache-Control", "no-store, no-cache, must-revalidate, max-age=0") }
                });
                return;
            }

            if (path.Contains("/gamedata/productdata") && gamedatafiles.ContainsKey("productdata"))
            {
                var content = await File.ReadAllTextAsync(gamedatafiles["productdata"]);
                e.Ok(content, new Dictionary<string, HttpHeader>
                {
                    { "Content-Type", new HttpHeader("Content-Type", "text/plain; charset=UTF-8") },
                    { "Cache-Control", new HttpHeader("Cache-Control", "no-store, no-cache, must-revalidate, max-age=0") }
                });
                return;
            }

            if ((path.Contains("/gamedata/external_flash_texts") || path.Contains("/gamedata/external_texts")) && gamedatafiles.ContainsKey("external_texts"))
            {
                var content = await File.ReadAllTextAsync(gamedatafiles["external_texts"]);
                e.Ok(content, new Dictionary<string, HttpHeader>
                {
                    { "Content-Type", new HttpHeader("Content-Type", "text/plain; charset=UTF-8") },
                    { "Cache-Control", new HttpHeader("Cache-Control", "no-store, no-cache, must-revalidate, max-age=0") }
                });
                return;
            }

            if ((path.Contains("/gamedata/figuredata") || path.Contains("/gamedata/figurepartlist")) && gamedatafiles.ContainsKey("figurepartlist"))
            {
                var content = await File.ReadAllTextAsync(gamedatafiles["figurepartlist"]);
                e.Ok(content, new Dictionary<string, HttpHeader>
                {
                    { "Content-Type", new HttpHeader("Content-Type", "text/plain; charset=UTF-8") },
                    { "Cache-Control", new HttpHeader("Cache-Control", "no-store, no-cache, must-revalidate, max-age=0") }
                });
                return;
            }
        }
        catch
        {
        }
    }

    private async Task onresponse(object sender, SessionEventArgs e)
    {
        try
        {
            var path = e.HttpClient.Request.RequestUri.AbsolutePath;

            if (e.HttpClient.Response.StatusCode != 200)
                return;

            if (path.Contains("/gamedata/hashes"))
            {
                var body = await e.GetResponseBodyAsString();
                extractexternalvarsurl(body);
            }
        }
        catch
        {
        }
    }

    private void extractexternalvarsurl(string content)
    {
        try
        {
            using var doc = JsonDocument.Parse(content);
            var hashes = doc.RootElement.GetProperty("hashes");

            foreach (var hash in hashes.EnumerateArray())
            {
                var name = hash.GetProperty("name").GetString();
                if (name == "external_variables")
                {
                    var url = hash.GetProperty("url").GetString();
                    var hashvalue = hash.GetProperty("hash").GetString();
                    trackedexternalvarsurl = $"{url}/{hashvalue}";
                    break;
                }
            }
        }
        catch
        {
        }
    }

    private string extracthash(string url)
    {
        try
        {
            var parts = url.Split('/');
            return parts[parts.Length - 1];
        }
        catch
        {
            return url;
        }
    }
}
