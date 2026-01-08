using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for Models
/// </summary>
namespace thawani
{
    public class Product
    {
        public string name { get; set; }
        public int quantity { get; set; }
        public int unit_amount { get; set; }
    }

    public class Metadata
    {
        [JsonProperty("Customer name")]
        public string Customer_name { get; set; }

        [JsonProperty("order id")]
        public int order_id { get; set; }
    }

    public class PaymentRequest
    {
        [JsonProperty("client_reference_id")]
        public string client_reference_id { get; set; }

        [JsonProperty("mode")]
        public string mode { get; set; }

        [JsonProperty("products")]
        public List<Product> products { get; set; }

        [JsonProperty("success_url")]
        public string success_url { get; set; }

        [JsonProperty("cancel_url")]
        public string cancel_url { get; set; }

        [JsonProperty("metadata")]
        public Metadata metadata { get; set; }
    }
}