using Newtonsoft.Json;

namespace Universidade.Domain.Entities
{
    public class BrasilCepEntities
    {
        [JsonProperty("cep")]
        public string Cep { get; set; }
    }
}