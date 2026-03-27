using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FindTheDomain
{
    public partial class MainFrame : Form
    {
        private CancellationTokenSource _cts;
        private bool _isRunning = false;

        private static readonly string[] Wordlist = {
            "www", "mail", "ftp", "localhost", "webmail", "smtp", "pop", "ns1", "ns2",
            "cpanel", "whm", "autodiscover", "autoconfig", "m", "mobile", "imap",
            "api", "dev", "staging", "test", "blog", "shop", "forum", "admin",
            "portal", "dashboard", "app", "apps", "secure", "login", "auth",
            "vpn", "remote", "gateway", "proxy", "cdn", "static", "assets",
            "media", "img", "images", "video", "upload", "uploads", "files",
            "download", "downloads", "backup", "old", "new", "beta", "alpha",
            "demo", "sandbox", "qa", "uat", "prod", "production", "internal",
            "intranet", "extranet", "corp", "corporate", "office", "support",
            "help", "helpdesk", "ticket", "tickets", "status", "monitor",
            "monitoring", "metrics", "stats", "analytics", "track", "tracking",
            "git", "gitlab", "github", "svn", "jenkins", "ci", "jira", "wiki",
            "confluence", "bitbucket", "docker", "k8s", "kubernetes", "rancher",
            "smtp", "mx", "pop3", "imap4", "webdav", "caldav", "carddav",
            "api2", "api3", "v1", "v2", "v3", "graphql", "rest", "soap",
            "s3", "storage", "bucket", "cloud", "aws", "azure", "gcp",
            "db", "database", "mysql", "postgres", "mongo", "redis", "elastic",
            "search", "solr", "kibana", "grafana", "prometheus", "influx",
            "exchange", "owa", "outlook", "lync", "skype", "teams", "zoom",
            "crm", "erp", "sap", "oracle", "salesforce", "hubspot",
            "pay", "payment", "payments", "billing", "invoice", "checkout",
            "cart", "store", "ecom", "ecommerce", "marketplace",
            "news", "blog2", "press", "media2", "podcast", "stream",
            "live", "streaming", "chat", "chatbot", "bot", "ai",
            "iot", "mqtt", "telemetry", "edge", "api-gateway", "microservice",
            "health", "ping", "probe", "waf", "firewall", "ids", "ips",
            "scan", "vuln", "pentest", "sec", "security", "soc",
            "mail2", "smtp2", "relay", "bounce", "spam", "filter",
            "ns3", "ns4", "dns", "dns2", "rdns", "ntp", "time",
            "ldap", "ad", "dc", "dc1", "dc2", "radius", "tacacs",
            "fw", "fw1", "fw2", "router", "switch", "ap", "wifi",
            "vpn2", "ras", "dial", "tunnel", "tor", "proxy2",
            "test2", "dev2", "staging2", "demo2", "lab", "labs",
            "research", "r&d", "innovation", "incubator", "startup",
            "partner", "partners", "affiliate", "affiliates", "reseller",
            "client", "clients", "customer", "customers", "account", "accounts",
            "user", "users", "member", "members", "community", "social",
            "facebook", "twitter", "instagram", "linkedin", "youtube",
            "feeds", "rss", "atom", "sitemap", "robots", "ads", "adserver"
        };

        public MainFrame()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            maxRequest1.Minimum = 1;
            maxRequest1.Maximum = 500;
            maxRequest1.Value = 50;

            FindButton.Click += FindButton_Click;

            UseLessLinkLabel1.LinkClicked += (s, e) =>
                Process.Start("https://github.com/Riverside1114/FindTheDomain");

            var tt = new ToolTip();
            tt.SetToolTip(maxRequest1, "Parallele DNS-Anfragen pro Sekunde (1-500)");
            tt.SetToolTip(DomainChoose, "z.B. example.com");
        }

        private void UseLessLabel1_Click(object sender, EventArgs e) { }
        private void Subdomains_SelectedIndexChanged(object sender, EventArgs e) { }
        private void progressBar1_Click(object sender, EventArgs e) { }

        private async void FindButton_Click(object sender, EventArgs e)
        {
            if (_isRunning)
            {
                _cts?.Cancel();
                return;
            }

            string domain = DomainChoose.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(domain))
            {
                MessageBox.Show("Bitte eine Domain eingeben.", "Fehler",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            domain = domain.Replace("https://", "").Replace("http://", "").TrimEnd('/');

            Subdomains.Items.Clear();
            howmuchBar1.Value = 0;
            howmuchBar1.Maximum = Wordlist.Length;
            FindButton.Text = "Stop";
            _isRunning = true;
            _cts = new CancellationTokenSource();

            int parallelism = (int)maxRequest1.Value;
            int scanned = 0;
            int found = 0;

            try
            {
                await Task.Run(async () =>
                {
                    var semaphore = new SemaphoreSlim(parallelism);
                    var tasks = new List<Task>();

                    foreach (string word in Wordlist)
                    {
                        if (_cts.Token.IsCancellationRequested) break;

                        await semaphore.WaitAsync(_cts.Token);

                        string capturedWord = word;
                        tasks.Add(Task.Run(async () =>
                        {
                            try
                            {
                                string sub = $"{capturedWord}.{domain}";
                                bool resolved = await TryResolve(sub);

                                if (resolved)
                                {
                                    string entry = $"{domain} > {sub}";
                                    Interlocked.Increment(ref found);

                                    this.Invoke((Action)(() =>
                                    {
                                        Subdomains.Items.Add(entry);
                                    }));
                                }
                            }
                            finally
                            {
                                semaphore.Release();
                                int done = Interlocked.Increment(ref scanned);
                                this.Invoke((Action)(() =>
                                {
                                    if (done <= howmuchBar1.Maximum)
                                        howmuchBar1.Value = done;
                                }));
                            }
                        }, _cts.Token));
                    }

                    await Task.WhenAll(tasks);
                });

                if (!_cts.Token.IsCancellationRequested)
                {
                    howmuchBar1.Value = howmuchBar1.Maximum;
                    Subdomains.Items.Add("─────────────────────────────────────");
                    Subdomains.Items.Add(found == 0
                        ? "Keine Subdomains gefunden."
                        : $"Fertig — {found} Subdomain(s) gefunden.");
                }
                else
                {
                    Subdomains.Items.Add("─────────────────────────────────────");
                    Subdomains.Items.Add($"Abgebrochen — {found} Subdomain(s) gefunden.");
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler: {ex.Message}", "Fehler",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                FindButton.Text = "Find!";
                _isRunning = false;
            }
        }

        private async Task<bool> TryResolve(string hostname)
        {
            try
            {
                var result = await Dns.GetHostEntryAsync(hostname);
                return result != null && result.AddressList.Length > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}