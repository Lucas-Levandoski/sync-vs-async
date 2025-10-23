using System.Xml.Serialization;

namespace LS_MI_Service.Models
{
    public class Ratings
    {
        public int RUid { get; set; }
        public int RApplUid { get; set; }
        public string RProvider { get; set; }
        public string RPersonalClientId { get; set; }
        public string RRiskBenefitId { get; set; }
        public string RType { get; set; }
        public string RRiskEvent { get; set; }
        public int RTotalRating { get; set; }
    }


    [XmlRoot("RatingsRequest")]
    public class RatingsRequest
    {
        public int ApplicationId { get; set; }
        public string Provider { get; set; }
        public string RatingClientId { get; set; }
        public string RatingRiskId { get; set; }
        public string Type { get; set; }
        public string RatingRiskEvent { get; set; }
        public int RatingValue { get; set; }
    }
}
