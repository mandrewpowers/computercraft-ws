using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ComputerCraft_WS {
    public partial class NgrokClient {
        public async Task<Protocol.Tunnel[]> GetTunnels() {
            if (!this.IsReady) throw new InvalidOperationException("Ngrok agent is not running!");

            try {
                var raw = await this.httpClient.GetStringAsync("tunnels");
                var data = JObject.Parse(raw);
                var tunnels = data.GetValue("tunnels").ToObject<Protocol.Tunnel[]>();
                return tunnels;
            } catch (Exception e) {
                throw new ApplicationException("Unable to request tunnels from ngrok agent!", e);
            }
        }

        public async Task<Protocol.Tunnel> GetTunnel(string name) {
            if (!this.IsReady) throw new InvalidOperationException("Ngrok agent is not running!");

            try {
                var rawData = await this.httpClient.GetStringAsync($"tunnels/{name}");
                var data = JObject.Parse(rawData);
                var tunnel = data.ToObject<Protocol.Tunnel>();
                return tunnel;
            } catch (Exception e) {
                throw new ApplicationException("Unable to request tunnels from ngrok agent!", e);
            }
        }

        public async Task<Protocol.Tunnel> StartTunnel(Protocol.BaseCreateTunnelConfig config) {
            if (!this.IsReady) throw new InvalidOperationException("Ngrok agent is not running!");

            if (config.Name == null || config.Name.Length == 0) {
                throw new ArgumentException("Tunnel config must have a valid name!");
            }

            if (config.Proto == null || config.Proto.Length == 0) {
                throw new ArgumentException("Tunnel config must have a valid protocol!");
            }

            if (config.Addr == null || config.Addr.Length == 0) {
                throw new ArgumentException("Tunnel config must have a valid address!");
            }

            HttpResponseMessage response = null;
            try {
                var rawRequest= JsonConvert.SerializeObject(config);
                var request = new StringContent(rawRequest, Encoding.UTF8, "application/json");

                response = await this.httpClient.PostAsync("tunnels", request);
                response.EnsureSuccessStatusCode(); // TODO: Fix error handling to show failure reason if available

                var rawData = await response.Content.ReadAsStringAsync();
                var data = JObject.Parse(rawData);
                var tunnel = data.ToObject<Protocol.Tunnel>();

                return tunnel;
            } catch (Exception e) {
                throw new ApplicationException("Unable to start tunnel through ngrok agent!", e);
            }
        }

        public async Task StopTunnel(string name) {
            if (!this.IsReady) throw new InvalidOperationException("Ngrok agent is not running!");

            try {
                var response = await this.httpClient.DeleteAsync($"tunnels/{name}");
                response.EnsureSuccessStatusCode();
            } catch (Exception e) {
                throw new ApplicationException("Unable to start tunnel through ngrok agent!", e);
            }
        }

        public static class Protocol {
            [JsonObject(NamingStrategyType=typeof(SnakeCaseNamingStrategy))]
            public class Tunnel {
                public string Name { get; set; }
                [JsonProperty(NamingStrategyType=typeof(DefaultNamingStrategy))]
                public string ID { get; set; }
                public string Uri { get; set; }
                public string PublicUrl { get; set; }
                public string Proto { get; set; }
                public TunnelConfig Config { get; set; }
                public Dictionary<string, Dictionary<string, int>> Metrics { get; set; }
            }

            [JsonObject(NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
            public class TunnelConfig {
                public string Addr { get; set; }
                public bool Inspect { get; set; }
            }

            [JsonObject(NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
            public abstract class BaseCreateTunnelConfig {
                public string Name { get; set; }
                public abstract string Proto { get; }
                public string Addr { get; set; }

                [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
                public string Metadata { get; set; }
            }

            public class HttpTunnelConfig : BaseCreateTunnelConfig {
                public override string Proto { get => "http"; }
                public bool Inspect { get; set; }
                public string HostHeader { get; set; }
            }
        }
    }
}
